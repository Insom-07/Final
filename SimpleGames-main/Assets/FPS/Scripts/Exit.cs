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
        if (isLoadingScene)
            return;

        FirstPersonController player = other.GetComponentInParent<FirstPersonController>();
        if (player == null)
            return;

        isLoadingScene = true;
        DataManager.SavePlayerData(player);
        SceneManager.LoadScene(sceneToLoad);
    }
}
