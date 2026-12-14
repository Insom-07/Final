using UnityEngine;

public class Spikes : MonoBehaviour
{
    [SerializeField] private int damage = 100;

    private void OnCollisionEnter(Collision other)
    {
        PlayerHP player = other.gameObject.GetComponentInParent<PlayerHP>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerHP player = other.gameObject.GetComponentInParent<PlayerHP>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
