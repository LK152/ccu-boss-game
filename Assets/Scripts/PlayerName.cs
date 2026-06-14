using UnityEngine;

public class PlayerName : MonoBehaviour
{
    public string playerName = "Player";

    void Start()
    {
        if (string.IsNullOrEmpty(playerName) || playerName == "Player")
        {
            playerName = PlayerPrefs.GetString("PlayerName", "Player");
        }
    }
}