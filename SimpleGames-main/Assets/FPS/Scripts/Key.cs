using UnityEngine;

public class Key : MonoBehaviour
{
    [SerializeField] private GameObject lockedDoor;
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
        if (collected || other.GetComponentInParent<FirstPersonController>() == null)
            return;

        if (lockedDoor == null)
        {
            Debug.LogError("Assign the locked door to the key in the Inspector.", this);
            return;
        }

        collected = true;
        lockedDoor.SetActive(false);
        Destroy(gameObject);
    }
}
