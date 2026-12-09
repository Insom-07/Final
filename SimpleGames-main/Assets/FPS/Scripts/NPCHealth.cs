using UnityEngine;
using UnityEngine.InputSystem;
public class NPCHealth : MonoBehaviour
{
    public int HP = 10;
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

        // Handle death effects here (like spawning particles or playing sounds)
        Destroy(gameObject); 
    }
}
