using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FirstPersonController : MonoBehaviour
{
    //The camera is inside the player
    public Camera Eyes;
    public GameObject cannon;
    public Rigidbody RB;
    public Projectile3DController ProjectilePrefab;
    public GameObject CardShield;

    //Character stats
    public float MouseSensitivity = 3;
    public float WalkSpeed = 7;
    public float JumpPower = 7;
    public float DashSpeed = 18;
    public float DashDuration = 0.2f;
    public float ShieldCooldownDuration = 8;

    private bool hasDash;
    private bool hasDoubleJump;
    private int jumpsUsed;
    private float dashTimer;
    private Vector3 dashDirection;
    private bool shieldCooldownActive;
    private bool shieldCooldownStarted;
    private float shieldCooldownTimer;
    private Vector3 knockbackVelocity;

    //A list of all the solid objects I'm currently touching
    public List<GameObject> Floors;

    public bool HasDash => hasDash;
    public bool HasDoubleJump => hasDoubleJump;

    void Start()
    {
        DataManager.ApplyPlayerData(this);

        if (CardShield != null)
            CardShield.SetActive(false);

        //Turn off my mouse and lock it to center screen
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    
    void Update()
    {
        //If my mouse goes left/right my body moves left/right
        Vector2 mouseOffset = Mouse.current.delta.value;
        float xRot =  mouseOffset.x * MouseSensitivity;
            transform.Rotate(0,xRot,0);
        
        //If my mouse goes up/down my aim (but not body) go up/down
        float yRot = -mouseOffset.y * MouseSensitivity;
        cannon.transform.Rotate(yRot,0,0);
        

        // Ignore a lingering floor contact while the player is moving upward.
        bool onGround = OnGround() && RB.linearVelocity.y <= 0.1f;
        if (onGround)
            jumpsUsed = 0;

        if (WalkSpeed > 0)
        {
            if (GetComponent<LadderClimbing>().IsOnLadder)
                return;

            bool jumpPressed = Keyboard.current.spaceKey.wasPressedThisFrame;
            bool dashPressed = Keyboard.current.leftShiftKey.wasPressedThisFrame;

            //My temp velocity variable
            Vector3 move = Vector3.zero;
            
            //transform.forward/right are relative to the direction my body is facing
            if (Keyboard.current.wKey.isPressed)
                move += transform.forward;
            if (Keyboard.current.sKey.isPressed)
                move -= transform.forward;
            if (Keyboard.current.aKey.isPressed)
                move -= transform.right;
            if (Keyboard.current.dKey.isPressed)
                move += transform.right;
            //I reduce my total movement to 1 and then multiply it by my speed
            move = move.normalized * WalkSpeed;

            if (hasDash && dashPressed)
            {
                dashDirection = move.sqrMagnitude > 0 ? move.normalized : transform.forward;
                dashDirection.y = 0;
                dashDirection.Normalize();
                dashTimer = DashDuration;
            }

            if (JumpPower > 0 && jumpPressed &&
                (onGround || (hasDoubleJump && jumpsUsed < 2)))
            {
                move.y = JumpPower;
                jumpsUsed++;
            }
            else
                move.y = RB.linearVelocity.y;

            if (dashTimer > 0)
            {
                dashTimer = Mathf.Max(0, dashTimer - Time.deltaTime);
                move.x = dashDirection.x * DashSpeed;
                move.z = dashDirection.z * DashSpeed;
            }

            move += knockbackVelocity;
            knockbackVelocity = Vector3.MoveTowards(knockbackVelocity, Vector3.zero, 10f * Time.deltaTime);

            //Plug my calculated velocity into the rigidbody
            RB.linearVelocity = move;
        }

        if (Keyboard.current != null && CardShield != null)
        {
            ShieldHP shieldHealth = CardShield.GetComponent<ShieldHP>();
            bool shieldKeyPressed = Keyboard.current.eKey.wasPressedThisFrame;
            bool shieldKeyHeld = Keyboard.current.eKey.isPressed;

            if (shieldHealth != null && shieldHealth.IsBroken && !shieldCooldownStarted)
            {
                shieldCooldownActive = true;
                shieldCooldownStarted = true;
                shieldCooldownTimer = ShieldCooldownDuration;
            }

            if (shieldCooldownActive)
            {
                shieldCooldownTimer -= Time.deltaTime;
                CardShield.SetActive(false);

                if (shieldCooldownTimer <= 0)
                    shieldCooldownActive = false;
            }
            else if (shieldKeyPressed)
            {
                if (shieldHealth != null)
                {
                    shieldHealth.ResetShield();
                    shieldCooldownStarted = false;
                }

                CardShield.SetActive(true);
            }
            else if (!shieldKeyHeld)
            {
                CardShield.SetActive(false);
            }
        }

        //If I click. . .
        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            //Spawn a projectile right in front of my cannon
            Instantiate(ProjectilePrefab, cannon.transform.position + cannon.transform.forward,
                cannon.transform.rotation);
        }
    }

    public void RegisterKnockback(Vector3 velocityChange)
    {
        velocityChange.y = 0f;
        knockbackVelocity += velocityChange;
    }

    public void UnlockDash()
    {
        hasDash = true;
    }

    public void UnlockDoubleJump()
    {
        hasDoubleJump = true;
    }

    //I count as being on the ground if I'm touching at least one solid object
    //This isn't a perfect way of doing this. Can you think of at least one way it might go wrong?
    public bool OnGround()
    {
        return Floors.Count > 0;
    }

    private void OnCollisionEnter(Collision other)
    {
        //If I touch something and it's not already in my list of things I'm touching. . .
        //Add it to the list unless it is an ability pickup.
        if (other.gameObject.GetComponentInParent<Dash>() == null &&
            other.gameObject.GetComponentInParent<DoubleJump>() == null &&
            !Floors.Contains(other.gameObject))
            Floors.Add(other.gameObject);
    }

    private void OnCollisionExit(Collision other)
    {
        //When I stop touching something, remove it from the list of things I'm touching
        Floors.Remove(other.gameObject);
    }
}