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

        float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; // get the angle to point at and convert it to degrees

        arrow.rotation = Quaternion.Euler(0, 0, -angle); // make the arrow point in that direction and flip the angle by making it negative so it points the right way
    }
}
