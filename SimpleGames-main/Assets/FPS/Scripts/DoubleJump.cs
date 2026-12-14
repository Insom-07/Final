using UnityEngine;

public class DoubleJump : MonoBehaviour
{
    private bool collected;

    private void Start()
    {
        gameObject.SetActive(false);
    }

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
        if (collected)
            return;

        FirstPersonController player = other.GetComponentInParent<FirstPersonController>();
        if (player == null)
            return;

        collected = true;
        player.UnlockDoubleJump();
        Destroy(gameObject);
    }
}
