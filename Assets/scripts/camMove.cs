using UnityEngine;

public class cameraFollow : MonoBehaviour
{

    //variables

    public Transform player; // what to follow

    private Vector3 offset = new Vector3(0f, 10f, 0f); // how high up to be
    private float followSpd = 150f; // how fast the camera should follow the player

    public float increaseHeight = 2f; // how much to increase height by [need to make dependent on speed]
    public float heightSpd = 3f; //how fast to increase height

    private Vector3 currentOffset;

    public void changeFollow(Transform target)
    {
        player = target;
    }


    void Start()
    {
        currentOffset = offset;
    }

    void LateUpdate()
    {
        if (player == null)
        {
            return;
        }

        // Check if player is moving
        CharacterController controller = player.GetComponent<CharacterController>();

        bool isMoving = false;

        if (controller != null)
        {
            if (controller.velocity.magnitude > 0.1f)
            {
                isMoving = true;
            }
        }


        float targetHeight;
        // Calculate target height
        if (isMoving)
        {
            targetHeight = (float)(0.75 * global.playerSpd);
        }
        else
        {
           targetHeight = 0f;
        }

        // Smoothly change camera height
        currentOffset.y = Mathf.Lerp(currentOffset.y,offset.y + targetHeight,heightSpd * Time.deltaTime);

        // Follow player
        Vector3 targetPosition = player.position + new Vector3(offset.x, currentOffset.y, offset.z);

        transform.position = Vector3.Lerp(transform.position,targetPosition,followSpd * Time.deltaTime);
    }
}
