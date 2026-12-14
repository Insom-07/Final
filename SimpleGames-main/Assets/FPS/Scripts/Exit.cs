using UnityEngine;
using UnityEngine.SceneManagement;

public class Exit : MonoBehaviour
{
   void Start()
    {
        gameObject.SetActive(false);
    }
    [SerializeField] private string sceneToLoad = "Level-2";
    private bool isLoadingScene;

    private void OnTriggerEnter(Collider other)
    {
        if (isLoadingScene || other.GetComponentInParent<FirstPersonController>() == null)
            return;

        isLoadingScene = true;
        SceneManager.LoadScene(sceneToLoad);
    }
}
