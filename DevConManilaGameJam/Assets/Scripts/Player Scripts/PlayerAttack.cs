using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class PlayerAttack : ShooterScript
{
    public Transform mouseTransform;
    public PlayerMovement playerMovement;
    public Animator anim;
    public AnimationClip attackClip;
    bool isAttacking = false;

    [Header("Android Controls")]
    public Button attackButton;
    
    private bool isAttackButtonPressed = false;

    public override void Start()
    {
        base.Start();
        playerMovement = GetComponent<PlayerMovement>();
        anim = GetComponent<Animator>();
        
        // Set up attack button listener
        SetupAttackButton();
    }

    private void SetupAttackButton()
    {
        if (attackButton != null)
        {
            EventTrigger attackTrigger = attackButton.gameObject.GetComponent<EventTrigger>();
            if (attackTrigger == null)
                attackTrigger = attackButton.gameObject.AddComponent<EventTrigger>();

            EventTrigger.Entry attackPointerDown = new EventTrigger.Entry();
            attackPointerDown.eventID = EventTriggerType.PointerDown;
            attackPointerDown.callback.AddListener((data) => { isAttackButtonPressed = true; });
            attackTrigger.triggers.Add(attackPointerDown);

            EventTrigger.Entry attackPointerUp = new EventTrigger.Entry();
            attackPointerUp.eventID = EventTriggerType.PointerUp;
            attackPointerUp.callback.AddListener((data) => { isAttackButtonPressed = false; });
            attackTrigger.triggers.Add(attackPointerUp);

            EventTrigger.Entry attackPointerExit = new EventTrigger.Entry();
            attackPointerExit.eventID = EventTriggerType.PointerExit;
            attackPointerExit.callback.AddListener((data) => { isAttackButtonPressed = false; });
            attackTrigger.triggers.Add(attackPointerExit);
        }
    }

    public override void Update()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0f;
        mouseTransform.position = mousePos;

        if (!GameManager.isPaused && GameManager.canShoot && !isAttacking)
        {
            // Handle keyboard input
            if (Input.GetKey(KeyCode.Space))
            {
                ShootEnemy(damage);
            }
            // Handle mobile button input
            else if (isAttackButtonPressed)
            {
                ShootEnemy(damage);
            }
        }
    }

    public override void ShootEnemy(float damage)
    {
        StartCoroutine(Attack());
    }

    IEnumerator Attack()
    {
        isAttacking = true;
        anim.speed = attackClip.length / fireRate;
        anim.Play("Attack");
        GameManager.canMove = false;

        // Wait for animation to finish (faster speed = shorter time)
        yield return new WaitForSeconds(fireRate);

        // Fire projectile right after animation
        float finalDamage = CritCalculation(damage);
        GameObject prj = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Projectile prjScript = prj.GetComponent<Projectile>();
        prjScript.direction = playerMovement.isFacingRight ? Vector2.right : -Vector2.right;
        prjScript.damage = finalDamage;
        prjScript.Shoot();
        am.PlaySound(soundType);
        anim.speed = 1;
        GameManager.canMove = true;

        // Cooldown is already handled by fireRate wait
        isAttacking = false;
    }
}