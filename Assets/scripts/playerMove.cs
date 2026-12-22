using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    public TMP_Text textStuff;
    //vars
    public float moveSpeed = 5f; //how fast player moves
    public float rotationSpeed = 180f; // how fast the turn

    private int hp = 9;

    public GameObject bulletObj;
    public Transform firePoint;
    private CharacterController controller;

    public AudioSource Asource1;

    public float fireRate = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        global.playerLoc = transform.position;
        textStuff.text = "hp: " + hp; 
        Debug.Log(hp);

        if (global.readingText == false)
        {
            // move forward and back
            float moveInput = Input.GetAxisRaw("Vertical");

            // turn left and right
            float rotateInput = Input.GetAxisRaw("Horizontal");

            // rotate
            transform.Rotate(Vector3.up, rotateInput * rotationSpeed * Time.deltaTime);

            global.playerSpd = moveSpeed;

            // moves the way the player is facing
            Vector3 movement = transform.forward * moveInput;

            if (Input.GetMouseButtonDown(0))
            {
                Shoot();

  
            }

            //simpleMove used as it ignores velocity in the y axis
            controller.SimpleMove(movement * moveSpeed);

        }
        if(global.inMission == false)
        {
            hp = 10;
        }
    }
    public void takeDamage(int damage)
    {
        hp -= damage;
        if (hp <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

    }
    public void heal ()
    {
        hp = 10;

    }

    void Shoot()
    {
        Asource1.PlayOneShot(Asource1.clip); // this lets it play multiple shots without stopping the last one

        GameObject bullet = Instantiate(bulletObj,firePoint.position,firePoint.rotation); //create bullet and store in gameobject variable

        bullet.GetComponent<bullet>().SetOwner(transform); //set owner to self
    }

}
