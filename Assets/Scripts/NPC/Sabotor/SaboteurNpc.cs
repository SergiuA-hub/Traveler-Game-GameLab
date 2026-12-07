using UnityEngine;

public class SaboteurNpc : MonoBehaviour, INpcInteraction
{
    public Npc npc;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        npc = GetComponent<Npc>();
        
        npc.animateIdle();
    }
    public void Interact()
    {
        Debug.Log("Open SaboteurUI");

        if (!npc.interested)
        {
            npc.showNotCurious();
            return;
        }

        GameServices.Instance.saboteurManager.showSaboteurIntro();
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
