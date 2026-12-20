using UnityEngine;

public class packageCode : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            global.pickedUpPackage = true;
            Destroy(gameObject);
        }

    }
}
