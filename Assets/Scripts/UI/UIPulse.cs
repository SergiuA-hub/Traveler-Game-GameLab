using UnityEngine;

public class UIPulse : MonoBehaviour
{
    [SerializeField] float speed = 2f;     
    [SerializeField] float amount = 0.1f;   

    Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        
        float t = (Mathf.Sin(Time.unscaledTime * speed * Mathf.PI * 2f) + 1f) / 2f;
        transform.localScale = baseScale * (1f + t * amount);
    }

    void OnDisable()
    {
        transform.localScale = baseScale;   
    }
}
