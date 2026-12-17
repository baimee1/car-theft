
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    //vars
    public float moveSpeed = 5f; //how fast player moves
    public float rotationSpeed = 180f; // how fast the turn

    private CharacterController controller;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // move forward and back
        float moveInput = Input.GetAxisRaw("Vertical");

        // turn left and right
        float rotateInput = Input.GetAxisRaw("Horizontal");

        // rotate
        transform.Rotate(Vector3.up,rotateInput * rotationSpeed * Time.deltaTime);

        // moves the way the player is facing
        Vector3 movement = transform.forward * moveInput;


        controller.SimpleMove(movement * moveSpeed);
    }
}
