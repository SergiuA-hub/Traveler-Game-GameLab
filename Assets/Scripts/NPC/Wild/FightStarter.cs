using UnityEngine;

/// <summary>
/// Starts and ends a CartoonFightCloud fight.
/// Put this on any GameObject in your scene (for example an empty "GameManager"),
/// drag your FightCloud prefab into "Fight Cloud Prefab", and call StartFight(...)
/// from your own code: a collision, an animation event, a button, etc.
/// </summary>
public class FightStarter : MonoBehaviour
{
    [Tooltip("Your FightCloud prefab (an object with the CartoonFightCloud component).")]
    public CartoonFightCloud fightCloudPrefab;

    [Tooltip("Objects to hide while the fight is going on, usually the two fighters.")]
    public GameObject[] hideDuringFight;

    [Tooltip("How long the fight lasts before it poofs away, in seconds.")]
    public float fightDuration = 3f;

    [Tooltip("Press this key in Play mode to test a fight at this object's position.")]
    public KeyCode testKey = KeyCode.F;

    CartoonFightCloud current;

    void Update()
    {
#if ENABLE_LEGACY_INPUT_MANAGER
        if (Input.GetKeyDown(testKey)) StartFight(transform.position);
#endif
    }

    /// <summary>Spawns the fight cloud at a position and hides the fighters.</summary>
    public void StartFight(Vector3 position)
    {
        if (current != null || fightCloudPrefab == null) return;

        current = Instantiate(fightCloudPrefab, position, Quaternion.identity);
        current.loop = true; // keep fighting until EndFight is called

        foreach (var go in hideDuringFight)
            if (go != null) go.SetActive(false);

        Invoke(nameof(EndFight), fightDuration);
    }

   
    public void EndFight()
    {
        CancelInvoke(nameof(EndFight));
        if (current != null) current.Poof(); // the cloud destroys itself after the poof
        current = null;

        foreach (var go in hideDuringFight)
            if (go != null) go.SetActive(true);
    }
}
