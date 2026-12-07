using UnityEngine;

public class WelcomeScreen : MonoBehaviour
{
    private void OnEnable()
    {
        GameServices.Instance.timeManager.pause();
    }

    private void OnDisable()
    {
        GameServices.Instance.timeManager.resume();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
