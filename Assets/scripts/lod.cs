using Unity.VisualScripting;
using UnityEngine;

public class lod : MonoBehaviour
{
    public GameObject player;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player"); //find player
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {

        }

    }
}
