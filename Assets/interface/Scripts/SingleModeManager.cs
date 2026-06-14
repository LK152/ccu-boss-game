using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SingleModeManager : MonoBehaviour
{
    [Header("Difficulty Select")]
    [SerializeField] private Button prevDifficultyButton;
    [SerializeField] private Button nextDifficultyButton;
    [SerializeField] private TextMeshProUGUI difficultyText;
    [SerializeField] private TextMeshProUGUI difficultyDescText;

    [Header("Character Select")]
    [SerializeField] private Button prevCharacterButton;
    [SerializeField] private Button nextCharacterButton;
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI characterDescText;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private Sprite[] characterSprites;

    [Header("Actions")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button settingButton;

    private static readonly string[] DifficultyNames = { "Easy", "Normal", "Hard" };
    private static readonly string[] DifficultyDescs =
    {
        "The boss uses basic melee attacks to chase and attack players.",
        "The boss has increased attack speed, damage, and health. In addition to melee attacks, the boss can also charge toward players.",
        "The boss has greatly increased attack speed, damage, and health. Besides charging attacks, the boss can also shoot projectiles at players."
    };

    private static readonly string[] CharacterNames = { "Knight", "Archer", "Mage", "Warrior" };
    private static readonly string[] CharacterDescs =
    {
        "The Knight has fast attack speed but deals lower damage and has a smaller attack range.",
        "A ranged attacker who uses a bow and arrows to attack enemies. The Archer attacks quickly but deals lower damage.",
        "A ranged attacker who uses magic orbs to attack enemies. The Mage attacks slowly but deals high damage.",
        "Warrior has slow attack speed but deals high damage and has a wide attack range."
    };

    private int difficultyIndex;
    private int characterIndex;

    private void Start()
    {
        difficultyIndex = PlayerPrefs.GetInt("SingleMode_Difficulty", 1);
        characterIndex  = PlayerPrefs.GetInt("SingleMode_Character",  0);

        UpdateDifficultyDisplay();
        UpdateCharacterDisplay();

        prevDifficultyButton.onClick.AddListener(() => StepDifficulty(+1));
        nextDifficultyButton.onClick.AddListener(() => StepDifficulty(-1));
        prevCharacterButton.onClick.AddListener(() =>  StepCharacter(-1));
        nextCharacterButton.onClick.AddListener(() =>  StepCharacter(+1));
        startButton.onClick.AddListener(OnStart);
        backButton.onClick.AddListener(OnBack);
        settingButton.onClick.AddListener(() => SettingsManager.Instance.Open());
    }

    private void StepDifficulty(int delta)
    {
        difficultyIndex = Mathf.Clamp(difficultyIndex + delta, 0, DifficultyNames.Length - 1);
        UpdateDifficultyDisplay();
    }

    private void StepCharacter(int delta)
    {
        characterIndex = (characterIndex + delta + CharacterNames.Length) % CharacterNames.Length;
        UpdateCharacterDisplay();
    }

    private void UpdateDifficultyDisplay()
    {
        difficultyText.text = DifficultyNames[difficultyIndex];
        if (difficultyDescText != null)
            difficultyDescText.text = DifficultyDescs[difficultyIndex];
    }

    private void UpdateCharacterDisplay()
    {
        characterNameText.text = CharacterNames[characterIndex];
        if (characterDescText != null)
            characterDescText.text = CharacterDescs[characterIndex];
        if (characterPortrait != null && characterSprites != null && characterIndex < characterSprites.Length)
            characterPortrait.sprite = characterSprites[characterIndex];
    }

    private void OnStart()
    {
        PlayerPrefs.SetInt("IsSingleMode",          1);
        PlayerPrefs.SetInt("SingleMode_Difficulty", difficultyIndex);
        PlayerPrefs.SetInt("SingleMode_Character",  characterIndex);
        PlayerPrefs.Save();
        SceneLoader.LoadGame();
    }

    private void OnBack()
    {
        SceneLoader.LoadLobby();
    }
}
