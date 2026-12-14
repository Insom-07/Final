using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public GameObject Target;
    public Transform Weapon;
    public EnemyProjController ProjectilePrefab;
    public float ShootInterval = 2f;
    private float shootTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootTimer = ShootInterval;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.isKinematic = true;
            rb.constraints = RigidbodyConstraints.FreezeAll;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Target == null)
            return;

        transform.LookAt(Target.transform);

        if (Weapon == null || ProjectilePrefab == null)
            return;

        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0f)
        {
            Vector3 direction = Target.transform.position - Weapon.position;
            if (direction.sqrMagnitude > 0f)
            {
                Quaternion rotation = Quaternion.LookRotation(direction);
                Instantiate(ProjectilePrefab, Weapon.position, rotation);
            }

            shootTimer = ShootInterval;
        }
    }
}
