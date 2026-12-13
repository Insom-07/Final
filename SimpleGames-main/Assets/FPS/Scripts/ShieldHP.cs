using System.Collections.Generic;
using UnityEngine;

public class ShieldHP : MonoBehaviour
{
    public int HP = 12;

    public bool IsBroken { get; private set; }

    private const int MaxHP = 12;
    private const float DamageInterval = 0.5f;
    private readonly Dictionary<GameObject, float> nextDamageTime = new Dictionary<GameObject, float>();

    public void ResetShield()
    {
        IsBroken = false;
        HP = MaxHP;
        Debug.Log($"Shield reset: {HP}/{MaxHP} HP.", this);
    }

    private void OnCollisionEnter(Collision other)
    {
        GameObject hazard = other.gameObject;
        Debug.Log($"Shield collided with {hazard.name} (tag: {hazard.tag}).", this);

        if (!hazard.CompareTag("Hazard"))
        {
            Debug.Log("Collision ignored: object is not tagged Hazard.", this);
            return;
        }

        nextDamageTime[hazard] = Time.time + DamageInterval;
    }

    private void OnCollisionStay(Collision other)
    {
        GameObject hazard = other.gameObject;
        if (!hazard.CompareTag("Hazard"))
            return;

        if (!nextDamageTime.TryGetValue(hazard, out float damageTime))
        {
            nextDamageTime[hazard] = Time.time + DamageInterval;
            return;
        }

        if (Time.time >= damageTime)
        {
            TakeDamage(1);
            nextDamageTime[hazard] = Time.time + DamageInterval;
        }
    }

    private void OnCollisionExit(Collision other)
    {
        nextDamageTime.Remove(other.gameObject);
    }

    public void TakeDamage(int damage)
    {
        HP -= damage;
        Debug.Log($"Shield took {damage} damage. Health: {Mathf.Max(HP, 0)}/{MaxHP}.", this);

        if (HP <= 0)
        {
            HP = 0;
            IsBroken = true;
            Debug.Log("Shield depleted and deactivated.", this);
            gameObject.SetActive(false);
        }
    }
}
