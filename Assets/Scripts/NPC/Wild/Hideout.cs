using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Hideout : MonoBehaviour
{
    [SerializeField] private string HideoutName;
    [SerializeField] private int maxActiveNPCs;
    [SerializeField] private List<Wild_NPC> currentActiveNPCs = new List<Wild_NPC>();

    //Components
    [SerializeField] private GameObject wildNpcPrefab;
    [SerializeField] private Transform[] SpawnPosition;
    [SerializeField] private Transform parent;
    [SerializeField] private Collider2D PatrolArea;
    

    private void Awake()
    {
        
    }
    private void Start()
    {
        SpawnNpc();
        SpawnNpc();
    }
    private void SpawnNpc()
    {
        int random  = Random.Range(0,SpawnPosition.Length);
        Instantiate(wildNpcPrefab, SpawnPosition[random],parent);
        Wild_NPC npc  =wildNpcPrefab.GetComponent<Wild_NPC>();
        npc.SetPatrolArea(PatrolArea);
        currentActiveNPCs.Add(npc);
    }

    public void ReturnToBase()
    {
        
    }

    
}
