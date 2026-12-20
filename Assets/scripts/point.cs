using UnityEngine;

public class point : MonoBehaviour
{
    public RectTransform arrow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 direction = global.objective - global.playerLoc;

        float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        arrow.rotation = Quaternion.Euler(0, 0, -angle);
    }
}
