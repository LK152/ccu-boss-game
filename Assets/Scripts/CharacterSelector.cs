using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    public GameObject[] characters;
    public int selectedCharacter = 0;

    public CameraFollow cameraFollow;
    public BossAI bossAI;
    public HealthBarUI playerHealthBar;
    public ItemHUD itemHUD;

    void Start()
    {
        if (PlayerPrefs.GetInt("IsSingleMode", 0) == 1)
            selectedCharacter = PlayerPrefs.GetInt("SingleMode_Character", 0);

        SelectCharacter(selectedCharacter);
    }

    void SelectCharacter(int index)
    {
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetActive(i == index);
        }

        Transform selectedTarget = characters[index].transform;

        cameraFollow.target = selectedTarget;
        bossAI.player = selectedTarget;

        playerHealthBar.target = selectedTarget.GetComponent<NetworkHealth>();

        UIFollowTarget follow = playerHealthBar.GetComponent<UIFollowTarget>();
        if (follow != null)
            follow.target = selectedTarget;

        if (itemHUD != null)
            itemHUD.playerInventory = selectedTarget.GetComponent<PlayerInventory>();
    }
}