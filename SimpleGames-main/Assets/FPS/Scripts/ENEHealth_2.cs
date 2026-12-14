using UnityEngine;
using UnityEngine.InputSystem;
public class ENEHealth_2 : MonoBehaviour
{
    public int HP = 10;
  public GameObject Exit;
    void Start()
    {
    
    }

    // Update is called once per frame
    public void TakeDamage(int damage)
    {
        HP -= damage;
        
        

        // Check if health has run out
        if (HP <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Only activate the exit when this is the last active Hazard-tagged object.
        GameObject[] hazards = GameObject.FindGameObjectsWithTag("Hazard");
        bool anotherHazardRemains = false;
        foreach (GameObject hazard in hazards)
        {
            if (hazard != gameObject)
            {
                anotherHazardRemains = true;
                break;
            }
        }

        if (!anotherHazardRemains && Exit != null)

            Exit.gameObject.SetActive(true);
            
        
        Destroy(gameObject); 
    }

    private void OnDestroy()
    {
        if (Application.isPlaying && gameObject.name == "Friend")
        {
            foreach (Dash pickup in FindObjectsByType<Dash>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                pickup.gameObject.SetActive(true);

            foreach (DoubleJump pickup in FindObjectsByType<DoubleJump>(FindObjectsInactive.Include, FindObjectsSortMode.None))
                pickup.gameObject.SetActive(true);
        }
    }
}
