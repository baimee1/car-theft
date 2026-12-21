using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class health : MonoBehaviour
{
    private void OnTriggerEnter(Collider collision)
    {
        PlayerMovement plHealth = collision.GetComponent<PlayerMovement>();
        if (plHealth != null)
        {
            plHealth.heal();
            Destroy(gameObject);
        }
    }
    void Update()
    {


        if (global.inMission == false)
        {
            Destroy(gameObject);
        }

    }
}
