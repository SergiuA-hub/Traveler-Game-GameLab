using UnityEngine;

public class PlayerSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip roadSteps;
    public AudioClip grassSteps;
    public AudioClip snowSteps;
    
    public void walk()
    {
        if (GameServices.Instance.player.stats.offRoad)
        {
            
            if (GameServices.Instance.environmentManager.currentSeason == Season.Winter)
            {
                audioSource.pitch = 1.5f;
                audioSource.clip = snowSteps;
            }
            else
            {
                audioSource.pitch = 1.5f;
                audioSource.clip = grassSteps;
            }
        }
        else
        {
            audioSource.pitch = 1.5f;
            audioSource.clip = roadSteps;
        }

        if (!audioSource.isPlaying)
        {
            audioSource.Play();
        }
    }
    
    public void stopWalk()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

}
