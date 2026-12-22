using UnityEngine;

public class cardrop : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {

        if (other.tag == "car")
        {
            global.deliveredCar = true;
        }

    }
}
