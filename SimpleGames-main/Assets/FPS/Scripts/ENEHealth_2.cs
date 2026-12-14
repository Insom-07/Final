using UnityEngine;
using UnityEngine.InputSystem;
public class ENEHealth_2 : MonoBehaviour
{
    public int HP = 10;
  public GameObject Key;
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
        // Only activate the key when this is the last active Hazard-tagged object.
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

        if (!anotherHazardRemains && Key != null)

            Key.gameObject.SetActive(true);
            
        
        Destroy(gameObject); 
    }

}
