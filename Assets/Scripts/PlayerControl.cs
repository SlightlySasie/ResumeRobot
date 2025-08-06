using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    //Velocity variables
    public float speed = 0;
    public float maxSpeed = 700f;
    public float accelerationSpeed = 40f;
    public float decreaseSpeed = 40f;

    //Rotation variables
    public float tilt = 0;
    public float maxTilt = 1500f;
    public float accelerationTilt = 30f;
    public float decreaseTilt = 60f;

    //Rigidbodies
    public Rigidbody2D basePlatform;
    public Rigidbody2D robotSprite;

    //Movement indicators
    public bool IsMoving;
    public float moveHorizontal;
    public float direction;

    //Variables that get the final calculation
    private Vector3 Velocity;
    private float Rotation;

    //Animator
    [SerializeField] private Animator animator;

    void Start()
    {
        
    }

    void Update()
    {
        //Get arrow keys or wasd
        moveHorizontal = Input.GetAxisRaw("Horizontal");

        //If buttons are pressed
        if(moveHorizontal != 0f){

            //Tell animation to change to movement
            animator.SetBool("IsMoving", true);

            //if the speed is lower then the max, speed up
            if(speed < maxSpeed){
                speed += Time.deltaTime + accelerationSpeed;
            }
            //if the tilt is lower then the max, tilt more
            if (tilt < maxTilt)
            {
                tilt += Time.deltaTime + accelerationTilt;
            }   
        }
        //if we are not moving anymore and the speed is higher then zero, slow down
        else if(moveHorizontal == 0f && speed > 0)
        {
            //shut down movement animation
            animator.SetBool("IsMoving", false);

            //decrease speed and tilt
            speed -= Time.deltaTime + decreaseSpeed;
            tilt -= Time.deltaTime + decreaseTilt;
        }
        //if we are not moving and the speed is lower then zero, make the speed zero
        else if(moveHorizontal == 0f && speed <= 0)
        {
            speed = 0;

            animator.SetBool("IsMoving", false);

            //if we are still tilting but not moving, decrease tilt
            if (tilt > 0)
            {
                tilt -= Time.deltaTime + decreaseTilt;
            }
            //if we are not tilting, snap to 0 (not really working)
            else
            {
                tilt = 0;
            }
        }

        //which direction are we moving
        if (moveHorizontal == -1)
        {
            direction = -1f;
        }
        else if (moveHorizontal == 1)
        {
            direction = 1;
        }

        //let the animation know which direction we are going
        animator.SetFloat("direction", direction);

        //calculate velocity and rotation
        Velocity = new Vector3(speed * direction * Time.deltaTime, 0f, 0f);
        Rotation = tilt * -direction * Time.deltaTime;
    }

    private void FixedUpdate()
    {
        //increase speed when moving
        basePlatform.linearVelocity = Velocity;
        robotSprite.linearVelocity = Velocity;

        //increase tilt when moving
        basePlatform.rotation = Rotation;
    }

}



