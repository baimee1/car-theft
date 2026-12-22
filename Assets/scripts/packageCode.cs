using UnityEngine;

public class packageCode : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (global.mission == 1)
        {


            if (other.tag == "Player")
            {
                global.pickedUpPackage = true;
                Destroy(gameObject);
            }
        }
        if (global.mission == 3)
        {


            if (other.tag == "Player")
            {
                global.pickedUpPackageTwo = true;
                Destroy(gameObject);
            }
        }

    }
}
