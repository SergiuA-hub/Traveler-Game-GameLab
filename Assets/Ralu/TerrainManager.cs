using UnityEngine;

public class TerrainManager : MonoBehaviour
{
    public float RoadSpeedModifier = 1;
    public float GrassSpeedModifier = 0.5f; 


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            GameServices.Instance.player.stats.terrainSpeedModifier = RoadSpeedModifier;
            GameServices.Instance.player.stats.offRoad = false;
            //player.gameObject.GetComponent<PlayerStats_M>().terrainSpeedModifier = RoadSpeedModifier;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            GameServices.Instance.player.stats.terrainSpeedModifier = GrassSpeedModifier;
            GameServices.Instance.player.stats.offRoad = true;
            //player.gameObject.GetComponent<PlayerStats_M>().terrainSpeedModifier = GrassSpeedModifier;
        }
    }
}
