
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class CarEnterTrigger : MonoBehaviour
{
    private bool playerClose = false; //variable for if player is close
    private bool inCar = false; // check if player is in car

    public float topSpd = 30f; // fastest it can travel forwards
    public float reverseSpd = -5f; // fastest reverse speed

    public float acceleration = 0.1f; // how fast it accelerates
    public float deceleration = 8f; // how fast it decelerates

    private float speed = 0f; //speed the car is moving
    private GameObject player; // reference to the player
    private CharacterController controller; 
    public cameraFollow cameraFollow;
    public float rotationSpeed = 120f; //how fast it rotates



    //check if player is close
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerClose = true;
        }
        if (inCar)
        {
            speed = 0f;
        }
    }


    //check if player is gone
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerClose = false;
        }
    }





    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player"); //find player
        controller = GetComponent<CharacterController>();
    }

    //make sure car cant move when it hits wall
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        //without this car collision doesnt work properly with walls need dot to check if the car is moving towards or away from a wall or it wont move when colliding
        if (Vector3.Dot(transform.forward * speed, hit.normal) < -0.1)
        {
            speed = 0f;
        }
    }
    void Update()
    {

        // player enters the car
        if (playerClose && Input.GetKeyDown(KeyCode.E) && inCar == false)
        {
            inCar = true;

            player.SetActive(false);

            cameraFollow.changeFollow(transform);
        }


        // player leaves the car
        else if (inCar == true && Input.GetKeyDown(KeyCode.E))
        {
            inCar = false;

            //put the plater on the right of the car
            player.transform.position = transform.position + transform.right * 2f + Vector3.up * 0.2f;

            player.SetActive(true);

            cameraFollow.changeFollow(player.transform);
        }




        // car movement
        if (inCar == true)
        {
            //set player location for arrow
            global.playerLoc = transform.position;


            // move forward and back
            float moveInput = Input.GetAxisRaw("Vertical");

            // turn left and right
            float rotateInput = Input.GetAxisRaw("Horizontal");

            // rotate
            //make sure that the car rotation depends on the speed of the car

            //get a number between 0 and 1
            float speedPercent = Mathf.Clamp01(Mathf.Abs(speed) / topSpd);


            // multiply rotation speed by speedPrecent so that the car cant rotate while not moving and rotates very little during slower speeds
            float currentRotationSpeed = rotationSpeed * speedPercent;


            int steeringDirection;

            //flip the steering if reversing
            if (speed >= 0)
            {
                steeringDirection = 1;
            }
            else
            {
                steeringDirection = -1;
            }

            // use all the variables to rotate the car
            transform.Rotate(Vector3.up,rotateInput * currentRotationSpeed * steeringDirection * Time.deltaTime);




            //acceleration code

            //if car is moving forward add acceleration to speed until it reaches top speed
            if (moveInput > 0 && speed < topSpd)
            {
                speed += acceleration * Time.deltaTime;
            }

            //car reversing so take away acceleration
            else if (moveInput < 0 && speed > reverseSpd )
            {
                speed -= acceleration * Time.deltaTime;
            }

            //no input so car slows down
            else if (moveInput == 0)
            {

                //using movetowards to make the slow down gradual 
                speed = Mathf.MoveTowards(speed, 0f, deceleration * Time.deltaTime);
            }


            // Move car
            Vector3 movement = transform.forward * speed;


            //simple movement because it only uses to axis when moving
            controller.SimpleMove(movement);
            Debug.Log(speed);
        }
    }


}
