
using UnityEngine;
using UnityEngine.InputSystem.XR;

public class CarEnterTrigger : MonoBehaviour
{
    private bool playerClose = false; //variable for if player is close
    private bool inCar = false;

    public float topSpd = 30f;
    public float reverseSpd = -5f;

    public float acceleration = 0.1f;
    public float deceleration = 8f;

    public float castDistance = 0.2f;
    public Vector3 castSize = new Vector3(1f, 0f, 2f);

    private float speed = 0f;
    private GameObject player; // reference to the player
    private CharacterController controller;
    public cameraFollow cameraFollow;
    public float rotationSpeed = 120f;

    //check if player is close
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerClose = true;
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
        player = GameObject.FindGameObjectWithTag("Player");
        controller = GetComponent<CharacterController>();
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (Vector3.Dot(transform.forward * speed, hit.normal) < -0.1f)
        {
            speed = 0f;
        }
    }
    void Update()
    {
        // player ebters the car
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
            // move forward and back
            float moveInput = Input.GetAxisRaw("Vertical");

            // turn left and right
            float rotateInput = Input.GetAxisRaw("Horizontal");

            // rotate

            float speedPercent = Mathf.Clamp01(Mathf.Abs(speed) / topSpd);


            float currentRotationSpeed = rotationSpeed * speedPercent;


            float steeringDirection;

            if (speed >= 0)
            {
                steeringDirection = 1f;
            }
            else
            {
                steeringDirection = -1f;
            }

            // Rotate car
            transform.Rotate(Vector3.up,rotateInput * currentRotationSpeed * steeringDirection * Time.deltaTime);



            if (moveInput > 0 && speed < topSpd)
            {
                speed += acceleration * Time.deltaTime;
            }
            else if (moveInput < 0 && speed > reverseSpd )
            {
                speed -= acceleration * Time.deltaTime;
            }
            else if (moveInput == 0)
            {
                speed = Mathf.MoveTowards(speed, 0f, deceleration * Time.deltaTime);
            }


            // Move car
            Vector3 movement = transform.forward * speed;

            controller.SimpleMove(movement);
            Debug.Log(speed);
        }
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.matrix = transform.localToWorldMatrix;

        Gizmos.DrawWireCube(
            Vector3.forward * castDistance,
            castSize
        );
    }

}
