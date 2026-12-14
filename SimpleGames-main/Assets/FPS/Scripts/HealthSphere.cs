using UnityEngine;

public class HealthSphere : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        Collect(other.gameObject);
    }

    private void OnCollisionEnter(Collision other)
    {
        Collect(other.gameObject);
    }

    private void Collect(GameObject other)
    {
        PlayerHP player = other.GetComponentInParent<PlayerHP>();
        if (player == null)
            return;

        player.RestoreHealth(10);
        Destroy(gameObject);
    }
}
