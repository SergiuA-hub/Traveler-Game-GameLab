using System.Collections.Generic;
using System.Net.NetworkInformation;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class SignatureArrowGame : MonoBehaviour
{
    [Header("References")]
    public RectTransform background;
    public RectTransform hitBox;
    public RectTransform spawnPoint;
    public RectTransform despawnPoint;

    [Header("Arrow Prefabs")]
    public GameObject upArrowPrefab;
    public GameObject downArrowPrefab;
    public GameObject leftArrowPrefab;
    public GameObject rightArrowPrefab;

    [Header("Settings")]
    public float spawnInterval = 0.6f;
    public float arrowSpeed = 500f;

    [Header("Timing")]
    public float perfectRange = 10f;
    public float goodRange = 40f;

    [Header("Score")]
    public int perfectHits;
    public int goodHits;
    public int missedHits;

    [Header("Hit Feedback")]
    public TMP_Text hitStatus;
    private float forgeryPergentage;
    public float hitStatusDuration = 0.4f;

    [Header("Forgery Quality")]
    public TMP_Text forgeryStatus;

    //public float forgeryPercentage = 100f;
    public float missPenalty = 5f;
    public float hitPenalty = 1f;

    private float hitStatusTimer;
    private float spawnTimer;
    private float timeRemaining;
    private bool isPlaying;
    public SignatureManager signatureManager;
    private readonly List<MovingArrow> activeArrows =
        new List<MovingArrow>();

    private class MovingArrow
    {
        public RectTransform rect;
        public KeyCode key;
    }

    public void StartGame(float duration)
    {
        ClearArrows();
        hitStatusTimer = 0f;
        hitStatus.gameObject.SetActive(false);

        perfectHits = 0;
        goodHits = 0;
        missedHits = 0;
        UpdateForgeryQuality();

        timeRemaining = duration;
        spawnTimer = 0f;

        gameObject.SetActive(true);
        isPlaying = true;
    }

    public void Tick(float deltaTime)
    {
        if (!isPlaying)
            return;
        
        UpdateHitStatus(deltaTime);

        timeRemaining -= deltaTime;
        spawnTimer -= deltaTime;

        if (spawnTimer <= 0f)
        {
            float travelTime =
                Mathf.Abs(GetLocalX(spawnPoint) -
                GetLocalX(hitBox)) / arrowSpeed;

            if (timeRemaining >= travelTime +
                goodRange / arrowSpeed)
            {
                SpawnArrow();
                spawnTimer = spawnInterval;
            }
        }

        MoveArrows(deltaTime);
        CheckInput();
        CheckMissedArrows();
    }

    private void SpawnArrow()
    {
        int direction = Random.Range(0, 4);

        GameObject prefab;
        KeyCode key;

        switch (direction)
        {
            case 0:
                prefab = upArrowPrefab;
                key = KeyCode.UpArrow;
                break;

            case 1:
                prefab = downArrowPrefab;
                key = KeyCode.DownArrow;
                break;

            case 2:
                prefab = leftArrowPrefab;
                key = KeyCode.LeftArrow;
                break;

            default:
                prefab = rightArrowPrefab;
                key = KeyCode.RightArrow;
                break;
        }

        GameObject arrowObject =
            Instantiate(prefab, background);

        RectTransform rect =
            arrowObject.GetComponent<RectTransform>();

        rect.anchorMin = background.pivot;
        rect.anchorMax = background.pivot;
        rect.pivot = new Vector2(0.5f, 0.5f);

        rect.anchoredPosition =
            background.InverseTransformPoint(
                spawnPoint.position
            );

        activeArrows.Add(new MovingArrow
        {
            rect = rect,
            key = key
        });
    }

    private void MoveArrows(float deltaTime)
    {
        foreach (MovingArrow arrow in activeArrows)
        {
            arrow.rect.anchoredPosition +=
                Vector2.left * arrowSpeed * deltaTime;
        }
    }

    private void CheckInput()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        if (keyboard.upArrowKey.wasPressedThisFrame)
            EvaluateInput(KeyCode.UpArrow);

        else if (keyboard.downArrowKey.wasPressedThisFrame)
            EvaluateInput(KeyCode.DownArrow);

        else if (keyboard.leftArrowKey.wasPressedThisFrame)
            EvaluateInput(KeyCode.LeftArrow);

        else if (keyboard.rightArrowKey.wasPressedThisFrame)
            EvaluateInput(KeyCode.RightArrow);
    }

    private void EvaluateInput(KeyCode pressedKey)
    {
        // Input when no arrows are available
        if (activeArrows.Count == 0)
        {
            missedHits++;

            ShowHitStatus("MISS", Color.red);
            signatureManager.TriggerQuillShake();
            UpdateForgeryQuality();

            return;
        }

        MovingArrow arrow = activeArrows[0];

        float distance = Mathf.Abs(
            arrow.rect.anchoredPosition.x -
            GetLocalX(hitBox)
        );

        // Input outside the valid hit range
        if (distance > goodRange)
        {
            missedHits++;

            ShowHitStatus("MISS", Color.red);
            signatureManager.TriggerQuillShake();
            UpdateForgeryQuality();

            return;
        }

        // Wrong arrow
        if (arrow.key != pressedKey)
        {
            missedHits++;

            ShowHitStatus("MISS", Color.red);
            signatureManager.TriggerQuillShake();
        }
        // Perfect timing
        else if (distance <= perfectRange)
        {
            perfectHits++;

            ShowHitStatus("PERFECT",
                new Color32(56, 117, 43, 255));
        }
        // Normal hit
        else
        {
            goodHits++;

            ShowHitStatus("HIT", Color.black);
        }

        UpdateForgeryQuality();

        RemoveArrow(arrow);
    }

    private void CheckMissedArrows()
    {
        float hitBoxLeftEdge =
            GetLocalX(hitBox) - hitBox.rect.width / 2f;

        for (int i = activeArrows.Count - 1; i >= 0; i--)
        {
            MovingArrow arrow = activeArrows[i];

            if (arrow.rect.anchoredPosition.x < hitBoxLeftEdge)
            {
                missedHits++;

                ShowHitStatus("MISS", Color.red);

                signatureManager.TriggerQuillShake();

                UpdateForgeryQuality();

                RemoveArrow(arrow);
            }
        }
    }

    private void UpdateHitStatus(float deltaTime)
    {
        if (hitStatusTimer <= 0f)
            return;

        hitStatusTimer -= deltaTime;

        if (hitStatusTimer <= 0f)
            hitStatus.gameObject.SetActive(false);
    }
    private float GetLocalX(RectTransform target)
    {
        return background.InverseTransformPoint(
            target.position
        ).x;
    }
    private void ShowHitStatus(string status, Color color)
    {
        hitStatus.text = status;
        hitStatus.color = color;

        hitStatus.gameObject.SetActive(true);

        hitStatusTimer = hitStatusDuration;
    }
    private void RemoveArrow(MovingArrow arrow)
    {
        activeArrows.Remove(arrow);
        Destroy(arrow.rect.gameObject);
    }

    private void ClearArrows()
    {
        foreach (MovingArrow arrow in activeArrows)
        {
            Destroy(arrow.rect.gameObject);
        }

        activeArrows.Clear();
    }

    private void UpdateForgeryQuality()
    {
        GameServices.Instance.saboteurManager.forgedSignature.signatureAuthenticity = Mathf.Clamp(
            100f - missedHits * missPenalty
                 - goodHits * hitPenalty,
            0f,
            100f
        );
       // forgeryPercentage = Mathf.Clamp(
       //     100f - missedHits * missPenalty
       //          - goodHits * hitPenalty,
       //     0f,
       //     100f
       //);

        forgeryStatus.text =
            $"Forgery Quality: {GameServices.Instance.saboteurManager.forgedSignature.signatureAuthenticity:F0}%";
    }

    public void FinishGame()
    {
        isPlaying = false;

        hitStatusTimer = 0f;
        hitStatus.gameObject.SetActive(false);

        missedHits += activeArrows.Count;

        UpdateForgeryQuality();

        ClearArrows();

        Debug.Log(
            $"Perfect: {perfectHits} | " +
            $"Good: {goodHits} | " +
            $"Missed: {missedHits} | " +
            $"Forgery Quality: {GameServices.Instance.saboteurManager.forgedSignature.signatureAuthenticity:F0}%"
        );
    }
}