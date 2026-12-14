using UnityEngine;

public class DataManager : MonoBehaviour
{
    private static bool hasSavedPlayerData;
    private static int savedHP;
    private static bool savedHasDash;
    private static bool savedHasDoubleJump;

    public static void SavePlayerData(FirstPersonController player)
    {
        PlayerHP playerHP = player.GetComponent<PlayerHP>();
        if (playerHP == null)
        {
            Debug.LogWarning("Cannot transfer player data because the player has no PlayerHP component.", player);
            return;
        }

        savedHP = playerHP.HP;
        savedHasDash = player.HasDash;
        savedHasDoubleJump = player.HasDoubleJump;
        hasSavedPlayerData = true;
    }

    public static void ApplyPlayerData(FirstPersonController player)
    {
        if (!hasSavedPlayerData)
            return;

        PlayerHP playerHP = player.GetComponent<PlayerHP>();
        if (playerHP != null)
            playerHP.HP = savedHP;
        else
            Debug.LogWarning("Cannot restore player health because the player has no PlayerHP component.", player);

        if (savedHasDash)
            player.UnlockDash();
        if (savedHasDoubleJump)
            player.UnlockDoubleJump();

        hasSavedPlayerData = false;
    }
}
