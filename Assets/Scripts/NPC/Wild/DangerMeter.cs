using TMPro;
using UnityEngine;

public class DangerMeter : MonoBehaviour
{
    public TextMeshProUGUI DangerText;
    public string safe = "Safe";
    public string Caution = "Caution";
    public string Danger = "Danger";
    public string Lethal = "Lethal";

    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float detectionRadius = 20f;

    public float ClosestEnemyDistance { get; private set; } = Mathf.Infinity;

    private readonly Collider[] hits = new Collider[32];

    void Update()
    {
        ClosestEnemyDistance = GetClosestEnemyDistance();

        string status;
        if (ClosestEnemyDistance > 15) status = safe;
        else if (ClosestEnemyDistance > 10) status = Caution;
        else if (ClosestEnemyDistance > 8) status = Danger;
        else status = Lethal;   // 8 or closer

        if (DangerText.text != status)
            DangerText.text = status;
    }

    public float GetClosestEnemyDistance()
    {
        Vector3 playerPos = GameServices.Instance.player.transform.position;

        int count = Physics.OverlapSphereNonAlloc(playerPos, detectionRadius, hits, enemyLayer);

        float closestSqr = Mathf.Infinity;
        for (int i = 0; i < count; i++)
        {
            float sqrDist = (hits[i].transform.position - playerPos).sqrMagnitude;
            if (sqrDist < closestSqr)
                closestSqr = sqrDist;
        }

        return count > 0 ? Mathf.Sqrt(closestSqr) : Mathf.Infinity;
    }
}