using UnityEngine;

public class deliveryCode : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            global.deliveredPackage = true;
            Destroy(gameObject);
        }

    }
}
