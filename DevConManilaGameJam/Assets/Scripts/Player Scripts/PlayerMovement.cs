using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    public float movementSpeed;
    public bool isFacingRight;
    public Animator anim;

    [Header("Android Controls")]
    public Button rightMovementButton;
    public Button leftMovementButton;

    private bool isMovingRight = false;
    private bool isMovingLeft = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Set up button listeners only once in Start()
        SetupButtonListeners();
    }

    private void SetupButtonListeners()
    {
        if (rightMovementButton != null)
        {
            // Add EventTrigger for pointer down/up events
            EventTrigger rightTrigger = rightMovementButton.gameObject.GetComponent<EventTrigger>();
            if (rightTrigger == null)
                rightTrigger = rightMovementButton.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry rightPointerDown = new EventTrigger.Entry();
            rightPointerDown.eventID = EventTriggerType.PointerDown;
            rightPointerDown.callback.AddListener((data) => { isMovingRight = true; });
            rightTrigger.triggers.Add(rightPointerDown);

            EventTrigger.Entry rightPointerUp = new EventTrigger.Entry();
            rightPointerUp.eventID = EventTriggerType.PointerUp;
            rightPointerUp.callback.AddListener((data) => { isMovingRight = false; });
            rightTrigger.triggers.Add(rightPointerUp);

            EventTrigger.Entry rightPointerExit = new EventTrigger.Entry();
            rightPointerExit.eventID = EventTriggerType.PointerExit;
            rightPointerExit.callback.AddListener((data) => { isMovingRight = false; });
            rightTrigger.triggers.Add(rightPointerExit);
        }

        if (leftMovementButton != null)
        {
            EventTrigger leftTrigger = leftMovementButton.gameObject.GetComponent<EventTrigger>();
            if (leftTrigger == null)
                leftTrigger = leftMovementButton.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry leftPointerDown = new EventTrigger.Entry();
            leftPointerDown.eventID = EventTriggerType.PointerDown;
            leftPointerDown.callback.AddListener((data) => { isMovingLeft = true; });
            leftTrigger.triggers.Add(leftPointerDown);

            EventTrigger.Entry leftPointerUp = new EventTrigger.Entry();
            leftPointerUp.eventID = EventTriggerType.PointerUp;
            leftPointerUp.callback.AddListener((data) => { isMovingLeft = false; });
            leftTrigger.triggers.Add(leftPointerUp);

            EventTrigger.Entry leftPointerExit = new EventTrigger.Entry();
            leftPointerExit.eventID = EventTriggerType.PointerExit;
            leftPointerExit.callback.AddListener((data) => { isMovingLeft = false; });
            leftTrigger.triggers.Add(leftPointerExit);
        }
    }

    private void Update()
    {
        if (GameManager.canMove)
        {
            float xInput = Input.GetAxisRaw("Horizontal");
            float moveDirection = 0f;

            // Handle keyboard input
            if (xInput != 0)
            {
                moveDirection = xInput;
            }
            // Handle mobile button input
            else if (isMovingRight)
            {
                moveDirection = 1f;
            }
            else if (isMovingLeft)
            {
                moveDirection = -1f;
            }

            // Apply movement
            rb.linearVelocity = new Vector2(moveDirection * movementSpeed, rb.linearVelocity.y);
            anim.Play("Walk");
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            isMovingRight = false;
            isMovingLeft = false;
        }

        // Update GameManager state
        if (rb.linearVelocity.x != 0)
        {
            GameManager.canPetShoot = false;
        }
        else
        {
            GameManager.canPetShoot = true;
        }

        // Handle flipping
        Flip(rb.linearVelocity);
    }

    public void Flip(Vector2 direction)
    {
        if ((isFacingRight && direction.x < 0f) || (!isFacingRight && direction.x > 0f))
        {
            isFacingRight = !isFacingRight;
            Vector3 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }
}