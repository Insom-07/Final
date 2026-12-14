using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile3DController : MonoBehaviour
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
        //If I hit something with a rigidbody. . .
        Rigidbody rb = other.gameObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            //I push them in the direction I'm flying with a power equal to my Knockback stat
            rb.AddForce(RB.linearVelocity.normalized * Knockback,ForceMode.Impulse);
        }
        
        if (other.gameObject.CompareTag("Hazard"))
        {
            // 2. Only get the component if the tag matches
            ENEHealth_2 targetHealth = other.gameObject.GetComponent<ENEHealth_2>();
            NPCHealth OthertargetHealth = other.gameObject.GetComponent<NPCHealth>();

            // 3. Safety check: make sure the script is actually attached
            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damageAmount);
            }
            if (OthertargetHealth != null)
            {
                OthertargetHealth.TakeDamage(damageAmount);
            }
        }

        //If I hit anything, I despawn
        Destroy(gameObject);
    }
}
