using UnityEngine;

public class bullet : MonoBehaviour
{
    public float speed = 35f; // bullet speed

    private Rigidbody rigBod; // reference to physics
    private Transform owner; // who shot the bullet

    void Start()
    {
        rigBod = GetComponent<Rigidbody>(); 

        rigBod.linearVelocity = transform.forward * speed; // make the object move

    }

    public void SetOwner(Transform shooter)
    {
        owner = shooter; //set who owns it
    }

    private void OnCollisionEnter(Collision collision)

    {
        enemyScript health = collision.gameObject.GetComponent<enemyScript>();
        dudeScript Dhealth = collision.gameObject.GetComponent<dudeScript>();
        PlayerMovement plHealth = collision.gameObject.GetComponent<PlayerMovement>();

        if (collision.transform != owner && health != null)
        {
            health.takeDamage(1);
            Destroy(gameObject);
        }
        else if (collision.transform != owner && plHealth != null)
        {
            plHealth.takeDamage(1);
            Destroy(gameObject);
        }
        else if (collision.transform != owner && Dhealth != null)
        {
            Dhealth.takeDamage(1);
            Destroy(gameObject);
        }
        else if (collision.transform != owner)
        {
            Destroy(gameObject); // if it collides with anything destroy (no need for the bullet to self destruct after amount of time as map is walled in so it will always hit something)
        }
    }
}
