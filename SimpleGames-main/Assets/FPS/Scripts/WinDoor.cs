using UnityEngine;
using UnityEngine.SceneManagement;

public class WinDoor : MonoBehaviour
{
    [SerializeField] private bool requirePlayer = true;
    private bool hasWon;

    private void OnTriggerEnter(Collider other)
    {
        if (hasWon)
            return;

        if (requirePlayer && other.GetComponentInParent<FirstPersonController>() == null)
            return;

        hasWon = true;
        SceneManager.LoadScene("You Win");
    }
}
