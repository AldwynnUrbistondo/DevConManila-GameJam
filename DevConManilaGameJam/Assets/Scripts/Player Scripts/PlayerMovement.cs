using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody2D rb;
    public float movementSpeed;
    public bool isFacingRight;
    public Animator anim;

    [Header("Dash Settings")]
    public float dashForce = 15f;     // how strong the dash is
    public float dashDuration = 0.2f; // how long the dash lasts
    public float dashCooldown = 1f;   // time before another dash is allowed

    private bool isDashing = false;
    private float dashTimeLeft;
    private float lastDashTime;

    private Collider2D playerCollider;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        playerCollider = GetComponent<Collider2D>(); // get all colliders
    }

    private void Update()
    {
        if (isDashing)
        {
            // Stop dash when time runs out
            if (Time.time >= dashTimeLeft)
            {
                EndDash();
            }
            return; // Skip normal movement while dashing
        }

        if (GameManager.canMove)
        {
            float xInput = Input.GetAxisRaw("Horizontal");
            rb.linearVelocity = new Vector2(xInput * movementSpeed, 0);
            anim.Play("Walk");
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (rb.linearVelocity != Vector2.zero)
        {
            GameManager.canPetShoot = false;
        }
        else
        {
            GameManager.canPetShoot = true;
        }

        Flip(rb.linearVelocity);

        // Dash input (Shift key)
        if (GameManager.canMove && Input.GetKeyDown(KeyCode.LeftShift))
        {
            TryDash();
        }
    }

    #region Dash Methods
   private void TryDash()
{
    if (Time.time >= lastDashTime + dashCooldown && !BoundaryInRange())
    {
        GameManager.canMove = false;
        isDashing = true;
        dashTimeLeft = Time.time + dashDuration;
        lastDashTime = Time.time;

        float dashDirection = isFacingRight ? 1f : -1f;

        // --- Raycast ahead to check for entities ---
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            new Vector2(dashDirection, 0f),
            dashForce * dashDuration,                     // max dash distance
            LayerMask.GetMask("Entity")                   // only check entity layer
        );

        if (hit.collider != null)
        {
            // stop before entering collider
            float safeDistance = hit.distance - 0.1f; // leave small gap
            Vector2 targetPos = (Vector2)transform.position + new Vector2(dashDirection * safeDistance, 0f);
            StartCoroutine(DashToPosition(targetPos));
        }
        else
        {
            // no obstacle, dash full distance
            Vector2 targetPos = (Vector2)transform.position + new Vector2(dashDirection * dashForce * dashDuration, 0f);
            StartCoroutine(DashToPosition(targetPos));
        }

        // Disable collider so player ignores collisions while moving
        playerCollider.enabled = false;
    }
}

    private System.Collections.IEnumerator DashToPosition(Vector2 targetPos)
    {
    float elapsed = 0f;
    Vector2 start = transform.position;

    while (elapsed < dashDuration)
    {
        transform.position = Vector2.Lerp(start, targetPos, elapsed / dashDuration);
        elapsed += Time.deltaTime;
        yield return null;
    }

    transform.position = targetPos; // snap to final
    EndDash();
}


    private void EndDash()
    {
        GameManager.canMove = true;
        isDashing = false;
        rb.linearVelocity = Vector2.zero;

        // Re-enable colliders
        playerCollider.enabled = true;
    }

    #endregion

    public void Flip(Vector2 direction)
    {
        if ((isFacingRight && direction.x < 0f || !isFacingRight && direction.x > 0f))
        {
            isFacingRight = !isFacingRight;
            Vector2 localScale = transform.localScale;
            localScale.x *= -1f;
            transform.localScale = localScale;
        }
    }

    public bool BoundaryInRange()
    {
        RaycastHit2D targetRay;
        if (isFacingRight)
        {
            targetRay = Physics2D.Raycast(transform.position, transform.right, 5, LayerMask.GetMask("Boundary"));
        }
        else
        {
            targetRay = Physics2D.Raycast(transform.position, -transform.right, 5, LayerMask.GetMask("Boundary"));
        }

        if (targetRay.collider != null)
        {
            return true;
        }

        return false;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (isFacingRight)
        {
            Gizmos.DrawLine(transform.position, transform.position + Vector3.right * 5);
        }
        else
        {
            Gizmos.DrawLine(transform.position, transform.position + Vector3.left * 5);
        }
    }
}
