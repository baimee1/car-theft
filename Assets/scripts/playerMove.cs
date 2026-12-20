
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //vars
    public float moveSpeed = 5f; //how fast player moves
    public float rotationSpeed = 180f; // how fast the turn

    public GameObject bulletObj;
    public Transform firePoint;
    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        global.playerLoc = transform.position;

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
    }
    void Shoot()
    {
        GameObject bullet = Instantiate(bulletObj,firePoint.position,firePoint.rotation); //create bullet and store in gameobject variable

        bullet.GetComponent<bullet>().SetOwner(transform); //set owner to self
    }

}
