using UnityEngine;

public class foxController : MonoBehaviour
{
    [SerializeField] private float speed;

    private FixedJoystick fixedJoystick;
    private Rigidbody rigidBody;
    private Animator animationController;
    private bool isWalking = false;
    private GameObject nearbyFood; // Keep track of food the fox is touching

    private void OnEnable()
    {
        fixedJoystick = FindFirstObjectByType<FixedJoystick>();
        rigidBody = gameObject.GetComponent<Rigidbody>();
        animationController = gameObject.GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        float xVal = fixedJoystick.Horizontal;
        float yval = fixedJoystick.Vertical;
        Vector3 movement = new Vector3(xVal, 0, yval);
        rigidBody.linearVelocity = movement * speed;

        if (xVal != 0 || yval != 0)
        {
            transform.eulerAngles = new Vector3(transform.eulerAngles.x, Mathf.Atan2(xVal, yval) * Mathf.Rad2Deg, transform.eulerAngles.z);
            if (!isWalking)
            {
                animationController.SetBool("walkParam", true);
                isWalking = true;
            }
        }
        else
        {
            if (isWalking)
            {
                animationController.SetBool("walkParam", false);
                isWalking = false;
            }
        }
    }

    // Add this function to your foxController script
    public void PlayJumpAnimation()
{
    if (animationController != null)
    {
        // Make sure you have a trigger named "jumpTrigger" in your Animator
        animationController.SetTrigger("jumpTrigger");
    }
}

    // THIS IS CALLED BY YOUR EAT BUTTON
    public void PlayEatAnimation()
{
    // Just handle the animation here
    if (animationController != null)
    {
        animationController.SetTrigger("eatTrigger"); 
    }
}

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Food")) 
        {
            nearbyFood = other.gameObject; // Store the food we are touching
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Food"))
        {
            nearbyFood = null; // We walked away, can't eat it anymore
        }
    }
}