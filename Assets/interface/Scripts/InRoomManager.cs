using System;
using System.Collections;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InRoomManager : MonoBehaviour
{
    [Header("Player List")]
    [SerializeField] private PlayerSlotUI[] playerSlots;

    [Header("Character Select")]
    [SerializeField] private Button prevCharacterButton;
    [SerializeField] private Button nextCharacterButton;
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI characterDescText;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Sprite[] characterSprites;

    [Header("Difficulty")]
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private TextMeshProUGUI difficultyDescText;
    [SerializeField] private GameObject difficultyButtons;
    [SerializeField] private Button prevDifficultyButton;
    [SerializeField] private Button nextDifficultyButton;

    [Header("Actions")]
    [SerializeField] private Button readyButton;
    [SerializeField] private TextMeshProUGUI readyButtonLabel;
    [SerializeField] private Sprite readySprite;
    [SerializeField] private Sprite readyPressedSprite;
    [SerializeField] private Sprite cancelSprite;
    [SerializeField] private Sprite cancelPressedSprite;
    [SerializeField] private Button startButton;
    [SerializeField] private Button leaveButton;

    private static readonly string[] CharacterNames = { "Knight", "Archer", "Mage", "Warrior" };
    private static readonly string[] CharacterDescs =
    {
        "The Knight has fast attack speed but deals lower damage and has a smaller attack range.",
        "A ranged attacker who uses a bow and arrows to attack enemies. The Archer attacks quickly but deals lower damage.",
        "A ranged attacker who uses magic orbs to attack enemies. The Mage attacks slowly but deals high damage.",
        "Warrior has slow attack speed but deals high damage and has a wide attack range."
    };

    private static readonly string[] DifficultyNames = { "Easy", "Normal", "Hard" };
    private static readonly string[] DifficultyDescs =
    {
        "The boss uses basic melee attacks to chase and attack players.",
        "The boss has increased attack speed, damage, and health. In addition to melee attacks, the boss can also charge toward players.",
        "The boss has greatly increased attack speed, damage, and health. Besides charging attacks, the boss can also shoot projectiles at players."
    };

    private int localCharacterIndex;
    private LanRoomPlayer localPlayer;

    [Serializable]
    public class PlayerSlotUI
    {
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI statusText;
    }

    private void OnEnable()  => LanRoomPlayer.OnAnyPlayerChanged += RefreshUI;
    private void OnDisable() => LanRoomPlayer.OnAnyPlayerChanged -= RefreshUI;

    private void Start()
    {
        bool isHost = NetworkServer.active;
        if (difficultyButtons != null)
        {
            difficultyButtons.SetActive(isHost);
            if (isHost)
            {
                prevDifficultyButton.onClick.AddListener(() => StepDifficulty(-1));
                nextDifficultyButton.onClick.AddListener(() => StepDifficulty(1));
            }
        }

        prevCharacterButton.onClick.AddListener(() => StepCharacter(-1));
        nextCharacterButton.onClick.AddListener(() => StepCharacter(+1));
        readyButton.onClick.AddListener(ToggleReady);
        leaveButton.onClick.AddListener(OnLeave);

        startButton.gameObject.SetActive(NetworkServer.active);
        startButton.interactable = false;
        startButton.onClick.AddListener(OnStartGame);

        UpdateCharacterDisplay();
        RefreshUI();
        StartCoroutine(WaitForLocalPlayer());
    }

    private IEnumerator WaitForLocalPlayer()
    {
        while (localPlayer == null)
        {
            yield return null;
            RefreshUI();
        }
    }

    private void StepCharacter(int delta)
    {
        localCharacterIndex = (localCharacterIndex + delta + CharacterNames.Length) % CharacterNames.Length;
        UpdateCharacterDisplay();
        localPlayer?.CmdSetCharacter(localCharacterIndex);
    }

    private void UpdateCharacterDisplay()
    {
        if (characterNameText != null)
            characterNameText.text = CharacterNames[localCharacterIndex];
        if (characterDescText != null)
            characterDescText.text = CharacterDescs[localCharacterIndex];
        if (characterPortrait != null && characterSprites != null && localCharacterIndex < characterSprites.Length)
            characterPortrait.sprite = characterSprites[localCharacterIndex];
    }

    private void StepDifficulty(int delta)
    {
        LanRoomPlayer host = LanRoomPlayer.instances.Find(p => p.isHost);
        // Fallback: if isHost SyncVar hasn't propagated yet, use our own localPlayer
        if (host == null && NetworkServer.active)
            host = localPlayer;
        if (host == null) return;
        host.CmdSetDifficulty(host.roomDifficulty + delta);
    }

    private void ToggleReady()
    {
        if (localPlayer == null) return;
        localPlayer.CmdSetReady(!localPlayer.isReady);
    }

    private void OnStartGame()
    {
        if (!NetworkServer.active) return;
        LanRoomPlayer host = LanRoomPlayer.instances.Find(p => p.isHost);
        int difficulty = host != null ? host.roomDifficulty : 1;
        PlayerPrefs.SetInt("SingleMode_Difficulty", difficulty);
        PlayerPrefs.Save();
        NetworkCharacterSpawner spawner = (NetworkCharacterSpawner)NetworkManager.singleton;
        spawner.StoreCharacterSelections();
        spawner.ServerChangeScene("GameScene");
    }

    private void OnLeave()
    {
        if (NetworkManager.singleton != null)
        {
            if (NetworkServer.active)
                NetworkManager.singleton.StopHost();
            else if (NetworkClient.active)
                NetworkManager.singleton.StopClient();
        }

        SceneLoader.LoadRoom();
    }

    private void RefreshUI()
    {
        // 找本地玩家 — prefer Mirror's authoritative API over searching instances
        if (localPlayer == null && NetworkClient.localPlayer != null)
            localPlayer = NetworkClient.localPlayer.GetComponent<LanRoomPlayer>();
        if (localPlayer == null)
            foreach (LanRoomPlayer p in LanRoomPlayer.instances)
                if (p.isLocalPlayer) { localPlayer = p; break; }

        // 更新玩家列表
        for (int i = 0; i < playerSlots.Length; i++)
        {
            if (playerSlots[i].nameText == null) continue;

            if (i < LanRoomPlayer.instances.Count)
            {
                LanRoomPlayer p = LanRoomPlayer.instances[i];
                playerSlots[i].nameText.text   = p.playerName;
                playerSlots[i].statusText.text = p.isReady ? "Ready" : "Not Ready";
            }
            else
            {
                playerSlots[i].nameText.text   = "Waiting for player...";
                playerSlots[i].statusText.text = "—";
            }
        }

        // 難度顯示（所有人可見，由 host 的 SyncVar 同步）
        {
            LanRoomPlayer host = LanRoomPlayer.instances.Find(p => p.isHost);
            int diff = host != null ? host.roomDifficulty : 1;
            if (difficultyText != null)
                difficultyText.text = DifficultyNames[diff];
            if (difficultyDescText != null)
                difficultyDescText.text = DifficultyDescs[diff];
        }

        // 更新準備按鈕文字
        if (localPlayer != null && readyButtonLabel != null)
        {
            bool ready = localPlayer.isReady;
            readyButtonLabel.text = ready ? "Cancel" : "Ready";
            if (readySprite != null && cancelSprite != null)
            {
                readyButton.image.sprite = ready ? cancelSprite : readySprite;
                SpriteState ss = readyButton.spriteState;
                ss.pressedSprite = ready ? cancelPressedSprite : readyPressedSprite;
                readyButton.spriteState = ss;
            }
        }

        // Host 才有開始按鈕，且所有人都準備才可按
        if (NetworkServer.active && startButton != null)
        {
            bool allReady = LanRoomPlayer.instances.Count > 0 &&
                            LanRoomPlayer.instances.TrueForAll(p => p.isReady);
            startButton.interactable = allReady;
        }
    }
}
