using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class SignatureManager : MonoBehaviour
{
    [Header("References")]
    public RectTransform quill;
    public Transform signaturePath;
    public SignatureLine signatureLine;
    public SignatureArrowGame arrowGame;

    [Header("Timer")]
    public Slider timerSlider;
    public TMP_Text timerSeconds;

    [Header("Settings")]
    public float signatureDuration = 10f;

    [Header("Quill Shake")]
    public float shakeDuration = 0.25f;
    public float shakeStrength = 3f;
    public float shakeFrequency = 15f;

    private float timeRemaining;
    private float shakeTimer;

    private Vector3 pathPosition;
    private Transform[] pathPoints;

    private int currentPoint;
    private float totalDistance;
    private float movementSpeed;
    private bool isSigning;

    public void StartSignature()
    {
        if (signaturePath.childCount < 2)
            return;
        GameServices.Instance.saboteurManager.forgedSignature = signatureLine;

        signatureLine.signatureAuthenticity = 100f;
        // Initialize timer
        timeRemaining = Mathf.Max(signatureDuration, 0.01f);

        timerSlider.minValue = 0f;
        timerSlider.maxValue = timeRemaining;
        timerSlider.value = timeRemaining;
        timerSeconds.text = $"{timeRemaining:F1}";

        timerSlider.gameObject.SetActive(true);

        // Reset quill shake
        shakeTimer = 0f;

        // Initialize path
        pathPoints = new Transform[signaturePath.childCount];
        totalDistance = 0f;

        for (int i = 0; i < pathPoints.Length; i++)
        {
            pathPoints[i] = signaturePath.GetChild(i);

            if (i > 0)
            {
                totalDistance += Vector3.Distance(
                    pathPoints[i - 1].position,
                    pathPoints[i].position
                );
            }
        }

        // Calculate movement speed
        movementSpeed = totalDistance / timeRemaining;

        // Initialize quill position
        pathPosition = pathPoints[0].position;

        quill.position = pathPosition;
        quill.gameObject.SetActive(true);

        // Initialize signature line
        signatureLine.gameObject.SetActive(true);
        signatureLine.ClearLine();
        signatureLine.AddPoint(quill.position);

        // Start minigame
        currentPoint = 1;
        isSigning = true;

        arrowGame.StartGame(timeRemaining);
    }

    private void Update()
    {
        if (!isSigning)
            return;

        float deltaTime = Mathf.Min(
            Time.deltaTime,
            timeRemaining
        );

        // Update existing shake
        shakeTimer = Mathf.Max(
            0f,
            shakeTimer - deltaTime
        );

        // Update arrow minigame
        arrowGame.Tick(deltaTime);

        // Update timer
        timeRemaining = Mathf.Max(
            0f,
            timeRemaining - deltaTime
        );

        timerSlider.value = timeRemaining;
        timerSeconds.text = $"{timeRemaining:F1}";

        // Calculate movement
        float remainingDistance = movementSpeed * deltaTime;

        Vector3 shakeOffset = GetShakeOffset();

        // Move quill along the original path
        while (currentPoint < pathPoints.Length)
        {
            Vector3 targetPosition =
                pathPoints[currentPoint].position;

            float distance = Vector3.Distance(
                pathPosition,
                targetPosition
            );

            if (remainingDistance >= distance)
            {
                pathPosition = targetPosition;

                remainingDistance -= distance;
                currentPoint++;

                // Apply shake and draw
                quill.position = pathPosition + shakeOffset;
                signatureLine.AddPoint(quill.position);
            }
            else
            {
                pathPosition = Vector3.MoveTowards(
                    pathPosition,
                    targetPosition,
                    remainingDistance
                );

                // Apply shake and draw
                quill.position = pathPosition + shakeOffset;
                signatureLine.AddPoint(quill.position);

                break;
            }
        }

        // Finish signature
        if (timeRemaining <= 0f)
        {
            quill.position = pathPoints[pathPoints.Length - 1].position;
            signatureLine.AddPoint(quill.position);

            FinishSignature();
        }
    }

    public void TriggerQuillShake()
    {
        if (!isSigning)
            return;

        shakeTimer = shakeDuration;
    }

    private Vector3 GetShakeOffset()
    {
        if (shakeTimer <= 0f || shakeDuration <= 0f)
            return Vector3.zero;

        float intensity = shakeTimer / shakeDuration;
        float elapsed = shakeDuration - shakeTimer;

        float offset = Mathf.Sin(
            elapsed * shakeFrequency * Mathf.PI * 2f
        ) * shakeStrength * intensity;

        return quill.parent.TransformVector(
            Vector3.up * offset
        );
    }

    private void FinishSignature()
    {
        isSigning = false;

        shakeTimer = 0f;
        timeRemaining = 0f;

        timerSlider.value = 0f;
        timerSeconds.text = "0.0";

        quill.gameObject.SetActive(false);

        arrowGame.FinishGame();

        Debug.Log("Signature completed");

        GameServices.Instance.saboteurManager.showFinalContract(signatureLine);
    }
}