
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.UI;
public class car : MonoBehaviour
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
    private cameraFollow cameraFollow;
    public float rotationSpeed = 120f; //how fast it rotates


    private float timer = 3f;
    private bool timerCheck = false;

    //radio
    private int radioIndex; // the index to select which station
    private RawImage radioIcon;

    public Texture popRadio;

    public Texture rockRadio;

    public Texture Ifm;

    //station 1 indie rock/melencholic
    public AudioClip radio1;
    public AudioSource Asource1;


    //station 2 rock mostly 90s and before
    public AudioClip radio2;
    public AudioSource Asource2;


    //station 3 pop
    public AudioClip radio3;
    public AudioSource Asource3;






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

    private bool fals = false;



    void Start()
    {
        
        
        player = GameObject.FindGameObjectWithTag("Player"); //find player
        controller = GetComponent<CharacterController>();
        cameraFollow = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<cameraFollow>();
        radioIcon = GameObject.FindGameObjectWithTag("Icon").GetComponent<RawImage>(); 
        radioIcon.gameObject.SetActive(false);
        radioIcon.texture = rockRadio;


            //set radio index to a random station
            radioIndex = Random.Range(1, 4);


            //first station set up (causes five second delay in loading up the game)
            Asource1.clip = radio1; // set which audio file
            Asource1.time = Random.Range(0f, Asource1.clip.length); //set the station to be playing a random part of the audio file for variety
            Asource1.volume = 0f; // mute
            Asource1.Play();

            //second
            Asource2.clip = radio2;
            Asource2.time = Random.Range(0f, Asource2.clip.length);
            Asource2.volume = 0f;
            Asource2.Play();


            //third
            Asource3.clip = radio3;
            Asource3.time = Random.Range(0f, Asource3.clip.length);
            Asource3.volume = 0f;
            Asource3.Play();

        

        
        


    }

    //function to play the radio
    public void playradio(int index)
    {

        // if index is 0 radio is turned off other wise play only the station assigned to the index
        if (index == 0)
        {
            Asource1.volume = 0f;
            Asource2.volume = 0f;
            Asource3.volume = 0f;

        }
        if (index == 1)
        {
            Asource1.volume = 0.5f;
            Asource2.volume = 0f;
            Asource3.volume = 0f;

        }
        if (index == 2)
        {
            Asource1.volume = 0f;
            Asource2.volume = 0.5f;
            Asource3.volume = 0f;

        }
        if (index == 3)
        {
            Asource1.volume = 0f;
            Asource2.volume = 0f;
            Asource3.volume = 0.5f;

        }

    }

    //mute all when exiting a car
    public void endradio()
    {
        Asource1.volume = 0f;
        Asource2.volume = 0f;
        Asource3.volume = 0f;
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
        if (gameObject.tag != "car")
        {
            if (global.pickedUpCar == true)
            {
                transform.position = new Vector3(349.53f, 0.25f, 140.64f);
                transform.rotation = Quaternion.identity; // reset to original position
            }
        }
        Debug.Log(inCar);
        // player enters the car
        if (playerClose && Input.GetKeyDown(KeyCode.E) && inCar == false)
        {
            inCar = true;
            playradio(radioIndex); //play radio radioIndex means that the station youre listening to when you exit a car will be the same as when you reenter

            player.SetActive(false);

            cameraFollow.changeFollow(transform);
        }


        // player leaves the car
        else if (inCar == true && Input.GetKeyDown(KeyCode.E))
        {
            inCar = false;
            endradio();
            //put the plater on the right of the car
            player.transform.position = transform.position + transform.right * 2f + Vector3.up * 0.2f;

            player.SetActive(true);

            cameraFollow.changeFollow(player.transform);
        }




        // car movement
        if (inCar == true)
        {
            if (gameObject.tag == "car")
            {
                global.pickedUpCar = true;
                if (global.deliveredCar == true)
                {
                    //put the plater on the right of the car
                    player.transform.position = transform.position + transform.right * 2f + Vector3.up * 0.2f;

                    player.SetActive(true);

                    cameraFollow.changeFollow(player.transform);
                    Destroy(gameObject);
                }
            }
            
                //set player location for arrow
                global.playerLoc = transform.position;

            float scroll = Input.GetAxis("Mouse ScrollWheel"); //get scroll wheel movement

            if (scroll > 0f) // if its going forward add 1 to index
            {
                radioIndex += 1;
                if (radioIndex > 3) // if it goes over then reset
                {
                    radioIndex = 0;
                }
                playradio(radioIndex);
                if (radioIndex == 0)
                {
                    radioIcon.gameObject.SetActive(false);
                }
                if (radioIndex == 1)
                {
                    radioIcon.gameObject.SetActive(true);
                    radioIcon.texture = Ifm;
                }
                if (radioIndex == 2)
                {
                    radioIcon.gameObject.SetActive(true);
                    radioIcon.texture = rockRadio;
                }
                if (radioIndex == 3)
                {
                    radioIcon.gameObject.SetActive(true);
                    radioIcon.texture = popRadio;
                }


                
                timerCheck = true;
                timer = 3f;

            }


            if (scroll < 0f) // going backwards so subtract one
            {
                radioIndex -= 1;
                if (radioIndex < 0)
                {
                    radioIndex = 3;
                }
                playradio(radioIndex);
                if (radioIndex == 0)
                {
                    radioIcon.gameObject.SetActive(false);
                }
                if (radioIndex == 1)
                {
                    radioIcon.gameObject.SetActive(true);
                    radioIcon.texture = Ifm;
                }
                if (radioIndex == 2)
                {
                    radioIcon.gameObject.SetActive(true);
                    radioIcon.texture = rockRadio;
                }
                if (radioIndex == 3)
                {
                    radioIcon.gameObject.SetActive(true);
                    radioIcon.texture = popRadio;
                }



                timerCheck = true;
                timer = 3f;
            }

            if (timerCheck == true)
            {
                timer -= 1f * Time.deltaTime;

                if (timer <= 0f)
                {
                    radioIcon.gameObject.SetActive(false);
                    timerCheck = false;
                }
            }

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
        else if (inCar == false)
        {
            speed = 0f;
        }
    }


}
