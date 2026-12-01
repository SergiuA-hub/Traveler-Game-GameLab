
using UnityEngine;
using UnityEngine.UIElements;


public class DangerMeter : MonoBehaviour
{
    public Transform target;        // the enemy
    public RectTransform arrow;     // UI Image on a Screen Space - Overlay canvas
    public float padding = 40f; // distance from the screen border

  

    void Update()
    {
        Vector3 pos = Camera.main.WorldToScreenPoint(target.position);

        pos.x = Mathf.Clamp(pos.x, padding, Screen.width - padding);
        pos.y = Mathf.Clamp(pos.y, padding, Screen.height - padding);

        arrow.position = pos;


        //Rotation ? Cant find out 
        Vector2 dir = Camera.main.WorldToScreenPoint(target.position)
                  - Camera.main.WorldToScreenPoint(GameServices.Instance.player.gameObject.transform.position);

        //float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        //float test = Vector2.Angle(Camera.main.WorldToScreenPoint(target.position), -Camera.main.WorldToScreenPoint(GameServices.Instance.player.gameObject.transform.position));
        //transform.rotation = Quaternion.Euler(0, 0, test);

    }

    public void ShowArrow()
    {
        arrow.gameObject.SetActive(true);
    }
}
