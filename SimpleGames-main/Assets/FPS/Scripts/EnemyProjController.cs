using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjController : MonoBehaviour
{
    //My components
    public Rigidbody RB;

    //How fast do I fly?
    public float Speed = 30;
    //How hard do I knockback things I hit?
    public float Knockback = 3;

    public int damageAmount = 1;

    void Start()
    {
        //When I spawn, I fly straight forwards at my Speed
        RB.linearVelocity = transform.forward * Speed;
    }

    private void OnCollisionEnter(Collision other)
    {
        ShieldHP shield = other.collider.GetComponentInParent<ShieldHP>();
        if (shield != null)
        {
            shield.TakeDamage(damageAmount);
            Destroy(gameObject);
            return;
        }

        PlayerHP targetHealth = other.collider.GetComponentInParent<PlayerHP>();
        if (targetHealth != null)
        {
            Rigidbody playerRigidbody = targetHealth.GetComponentInParent<Rigidbody>();
            if (playerRigidbody != null)
            {
                Vector3 impulse = RB.linearVelocity.normalized * Knockback;
                playerRigidbody.AddForce(impulse, ForceMode.Impulse);

                FirstPersonController playerController = playerRigidbody.GetComponent<FirstPersonController>();
                if (playerController != null)
                    playerController.RegisterKnockback(impulse / playerRigidbody.mass);
            }

            targetHealth.TakeDamage(damageAmount);
        }

        //If I hit anything, I despawn
        Destroy(gameObject);
    }
}
