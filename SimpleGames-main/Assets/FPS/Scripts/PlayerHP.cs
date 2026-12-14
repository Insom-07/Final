using UnityEngine;

public class PlayerHP : MonoBehaviour
{
    public int HP = 20;

    private const int MaxHP = 20;

    private void OnCollisionEnter(Collision other)
    {
        if (!other.gameObject.CompareTag("Hazard"))
            return;

        if (other.gameObject.GetComponentInParent<Spikes>() != null)
            return;

        TakeDamage(3);
    }

    public void TakeDamage(int damage)
    {
        HP = Mathf.Max(HP - damage, 0);
        Debug.Log($"Player took {damage} damage. Health: {HP}/{MaxHP}.", this);

        if (HP <= 0)
        {
            Debug.Log("Player has died.", this);
            GameManager gameManager = FindFirstObjectByType<GameManager>();
            if (gameManager != null)
            {
                gameManager.TriggerGameOver();
            }
        }
    }

    public void RestoreHealth(int amount)
    {
        HP = Mathf.Min(HP + amount, MaxHP);
        Debug.Log($"Player restored {amount} health. Health: {HP}/{MaxHP}.", this);
    }
}
