
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static bool IsGameStarted { get; private set; } = false;
    public static bool IsGameOver { get; private set; } = false;

    [Header("Victory and Defeat")]
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private GameObject defeatScreen;
    [SerializeField] private TMP_Text victoryWavesText;
    [SerializeField] private TMP_Text defeatWavesText;

    private int wavesDefended = 0;

    [Header("Resources")]
    public int wheat = 30;
    public int peasants = 0;
    public int warriors = 0;
    public int coins = 0;

    [Header("Purchase Prices")]
    public int peasantCost = 30;
    public int knightCost = 70;

    [Header("Hire Buttons")]
    [SerializeField] private Button hirePeasantButton;
    [SerializeField] private Button hireKnightButton;

    [Header("Storage Button")]
    [SerializeField] private GameObject storageButton;

    [Header("Castle Health UI")]
    [SerializeField] private GameObject castleHealthText;

    [Header("Castle")]
    [SerializeField] private CastleHealth castleHealth;

    [Header("Wave Spawner")]
    [SerializeField] private LizardSpawner lizardSpawner;

    [Header("Unit Reset")]
    [SerializeField] private PlacementManager placementManager;
    [SerializeField] private UnitProductionManager unitProductionManager;

    [Header("Consumption Settings")]
    public int wheatPerWarrior = 1;
    public bool peasantsEatToo = false;
    public int wheatPerPeasant = 1;

    [Header("Timers Duration")]
    public float wheatConsumeInterval = 8f;

    [Header("UI Windows")]
    public GameObject startScreen;
    public GameObject gameplayPanel;
    public GameObject pauseScreen;

    [Header("UI Indicators")]
    public TextMeshProUGUI wheatText;
    public TextMeshProUGUI peasantsText;
    public TextMeshProUGUI warriorsText;
    public TextMeshProUGUI coinsText;

    [Header("Background Music")]
    [SerializeField] private AudioSource backgroundMusic;

    [Header("Wave Sound")]
    [SerializeField] private AudioSource waveAudioSource;
    [SerializeField] private AudioClip waveSound;

    [Header("Click Sound")]
    [SerializeField] private AudioSource clickAudioSource;
    [SerializeField] private AudioClip clickSound;

    [Header("Starvation Warning")]
    [SerializeField] private TMP_Text starvationWarningText;
    [SerializeField] private float starvationWarningDuration = 3f;

    private float starvationWarningTimer = 0f;

    private float consumeTimer = 0f;
    private float previousTimeScale = 1f;

    private int initialWheat;
    private int initialPeasants;
    private int initialWarriors;
    private int initialCoins;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        IsGameStarted = false;
        IsGameOver = false;

        initialWheat = wheat;
        initialPeasants = peasants;
        initialWarriors = warriors;
        initialCoins = coins;
    }

    private void Start()
    {
        ResetGameValues();

        if (backgroundMusic != null)
            backgroundMusic.Stop();

        if (victoryScreen != null)
            victoryScreen.SetActive(false);

        if (defeatScreen != null)
            defeatScreen.SetActive(false);

        if (startScreen != null)
            startScreen.SetActive(true);

        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);

        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        if (storageButton != null)
            storageButton.SetActive(false);

        if (castleHealthText != null)
            castleHealthText.SetActive(false);

        Time.timeScale = 1f;
        previousTimeScale = 1f;

        UpdateUI();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (clickAudioSource != null && clickSound != null)
            {
                clickAudioSource.PlayOneShot(clickSound);
            }
        }

        if (!IsGameStarted || IsGameOver)
            return;

        HandleConsumption();

        if (starvationWarningTimer > 0f)
        {
            starvationWarningTimer -= Time.deltaTime;

            if (starvationWarningTimer <= 0f &&
                starvationWarningText != null)
            {
                starvationWarningText.gameObject.SetActive(false);
            }
        }
    }

    public void StartGame()
    {
        if (IsGameStarted && !IsGameOver)
            return;

        if (lizardSpawner != null)
            lizardSpawner.StopWaves();

        ResetGameValues();

        if (castleHealth != null)
            castleHealth.ResetHealth();

        IsGameOver = false;
        IsGameStarted = true;
        wavesDefended = 0;

        if (backgroundMusic != null && !backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }

        Time.timeScale = 1f;
        previousTimeScale = 1f;

        if (victoryScreen != null)
            victoryScreen.SetActive(false);

        if (defeatScreen != null)
            defeatScreen.SetActive(false);

        if (startScreen != null)
            startScreen.SetActive(false);

        if (gameplayPanel != null)
            gameplayPanel.SetActive(true);

        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        if (storageButton != null)
            storageButton.SetActive(true);

        if (castleHealthText != null)
            castleHealthText.SetActive(true);

        UpdateUI();

        if (lizardSpawner != null)
            lizardSpawner.StartWaves();
        else
            Debug.LogError("GameManager: Не назначен LizardSpawner!");

        Debug.Log("Игра началась!");
    }

    public void ExitGame()
    {
        Debug.Log("Выход из игры...");
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    public void PauseGame()
    {
        if (!IsGameStarted || IsGameOver)
            return;

        if (Time.timeScale > 0f)
            previousTimeScale = Time.timeScale;

        Time.timeScale = 0f;

        if (pauseScreen != null)
            pauseScreen.SetActive(true);

        Debug.Log("Игра на паузе.");
    }

    public void ResumeGame()
    {
        if (!IsGameStarted || IsGameOver)
            return;

        Time.timeScale = previousTimeScale;

        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        Debug.Log("Игра продолжена. Скорость: " + Time.timeScale);
    }

    public void ExitToMainMenu()
    {
        IsGameStarted = false;
        IsGameOver = false;
        wavesDefended = 0;

        if (backgroundMusic != null)
            backgroundMusic.Stop();

        Time.timeScale = 1f;
        previousTimeScale = 1f;

        if (placementManager != null)
            placementManager.ResetPlacedUnits();
        else
            Debug.LogError("GameManager: Не назначен PlacementManager!");

        if (unitProductionManager != null)
            unitProductionManager.ResetProduction();
        else
            Debug.LogError("GameManager: Не назначен UnitProductionManager!");

        if (lizardSpawner != null)
            lizardSpawner.StopWaves();

        ResetGameValues();

        if (castleHealth != null)
            castleHealth.ResetHealth();

        if (victoryScreen != null)
            victoryScreen.SetActive(false);

        if (defeatScreen != null)
            defeatScreen.SetActive(false);

        if (startScreen != null)
            startScreen.SetActive(true);

        if (gameplayPanel != null)
            gameplayPanel.SetActive(false);

        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        if (storageButton != null)
            storageButton.SetActive(false);

        if (castleHealthText != null)
            castleHealthText.SetActive(false);

        Debug.Log("Возврат в главное меню. Матч сброшен.");
    }

    private void ResetGameValues()
    {
        wheat = initialWheat;
        peasants = initialPeasants;
        warriors = initialWarriors;
        coins = initialCoins;

        consumeTimer = wheatConsumeInterval;
        starvationWarningTimer = 0f;

        if (starvationWarningText != null)
            starvationWarningText.gameObject.SetActive(false);

        UpdateUI();
    }

    public bool CanAffordPeasant()
    {
        return wheat >= peasantCost;
    }

    public bool CanAffordKnight()
    {
        return wheat >= knightCost;
    }

    public bool CompletePeasantPurchase()
    {
        if (!IsGameStarted || IsGameOver || !CanAffordPeasant())
            return false;

        wheat -= peasantCost;
        peasants++;

        UpdateUI();

        Debug.Log("Куплен крестьянин! Потрачено пшеницы: " + peasantCost);

        return true;
    }

    public bool CompleteKnightPurchase()
    {
        if (!IsGameStarted || IsGameOver || !CanAffordKnight())
            return false;

        wheat -= knightCost;
        warriors++;

        UpdateUI();

        Debug.Log("Куплен рыцарь! Потрачено пшеницы: " + knightCost);

        return true;
    }

    public bool TryExchangeWheatForCoins(int wheatCost, int coinsReward)
    {
        if (!IsGameStarted || IsGameOver)
            return false;

        if (wheatCost <= 0 || coinsReward <= 0)
            return false;

        if (wheat < wheatCost)
        {
            Debug.Log("Недостаточно пшеницы для обмена!");
            return false;
        }

        if (coins > int.MaxValue - coinsReward)
            return false;

        wheat -= wheatCost;
        coins += coinsReward;

        UpdateUI();

        Debug.Log($"Обмен выполнен: -{wheatCost} пшеницы, +{coinsReward} монет.");

        return true;
    }

    public void AddWheatFromPeasant(int amount)
    {
        if (!IsGameStarted || IsGameOver || amount <= 0)
            return;

        wheat += amount;

        UpdateUI();
    }

    private void HandleConsumption()
    {
        int totalEatingWarriors = warriors * wheatPerWarrior;

        int totalEatingPeasants =
            peasantsEatToo ? peasants * wheatPerPeasant : 0;

        int totalToConsume = totalEatingWarriors + totalEatingPeasants;

        if (totalToConsume <= 0)
            return;

        consumeTimer -= Time.deltaTime;

        if (consumeTimer <= 0f)
        {
            if (wheat >= totalToConsume)
            {
                wheat -= totalToConsume;
                Debug.Log("Пшеница списана на содержание юнитов.");
            }
            else
            {
                bool knightDied = false;

                if (warriors > 0 && wheatPerWarrior > 0 && placementManager != null)
                {
                    knightDied = placementManager.RemoveRandomPlacedKnight();
                }

                if (knightDied)
                {
                    warriors = Mathf.Max(0, warriors - 1);
                    ShowStarvationWarning(1);
                    Debug.Log("Рыцарь умер от голода!");
                }
                else
                {
                    wheat = 0;
                }
            }

            UpdateUI();
            consumeTimer = wheatConsumeInterval;
        }
    }
    private void ShowStarvationWarning(int deadKnights)
    {
        if (starvationWarningText == null || deadKnights <= 0)
            return;

        string word;

        int lastTwoDigits = deadKnights % 100;
        int lastDigit = deadKnights % 10;

        if (lastTwoDigits >= 11 && lastTwoDigits <= 14)
        {
            word = "рыцарей умерло";
        }
        else if (lastDigit == 1)
        {
            word = "рыцарь умер";
        }
        else if (lastDigit >= 2 && lastDigit <= 4)
        {
            word = "рыцаря умерло";
        }
        else
        {
            word = "рыцарей умерло";
        }

        starvationWarningText.text =
            deadKnights + " " + word + " от голода!";

        starvationWarningText.color = Color.red;
        starvationWarningText.gameObject.SetActive(true);

        starvationWarningTimer = starvationWarningDuration;
    }
    public void RegisterDefendedWave()
    {
        if (!IsGameStarted || IsGameOver)
            return;

        wavesDefended++;

        Debug.Log("Волна сдержана! Всего: " + wavesDefended);
    }

    public void WinGame()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;
        IsGameStarted = false;

        Time.timeScale = 0f;

        if (victoryWavesText != null)
            victoryWavesText.text = "Сдержано волн: " + wavesDefended;

        if (victoryScreen != null)
            victoryScreen.SetActive(true);

        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        Debug.Log("ПОБЕДА! Сдержано волн: " + wavesDefended);
    }

    public void LoseGame()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;
        IsGameStarted = false;

        Time.timeScale = 0f;

        if (defeatWavesText != null)
            defeatWavesText.text = "Сдержано волн: " + wavesDefended;

        if (defeatScreen != null)
            defeatScreen.SetActive(true);

        if (pauseScreen != null)
            pauseScreen.SetActive(false);

        Debug.Log("ПОРАЖЕНИЕ! Сдержано волн: " + wavesDefended);
    }

    public void UpdateUI()
    {
        if (wheatText != null)
            wheatText.text = $"Пшеница: {wheat}";

        if (peasantsText != null)
            peasantsText.text = $"Крестьяне: {peasants}";

        if (warriorsText != null)
            warriorsText.text = $"Рыцари: {warriors}";

        if (coinsText != null)
            coinsText.text = $"Монеты: {coins}";

        UpdateHireButtons();
    }

    private void UpdateHireButtons()
    {
        if (hirePeasantButton != null)
            hirePeasantButton.interactable = CanAffordPeasant();

        if (hireKnightButton != null)
            hireKnightButton.interactable = CanAffordKnight();
    }

    private void OnValidate()
    {
        peasantCost = Mathf.Max(0, peasantCost);
        knightCost = Mathf.Max(0, knightCost);
        wheatConsumeInterval = Mathf.Max(0.1f, wheatConsumeInterval);
        coins = Mathf.Max(0, coins);
    }
    public void PlayWaveSound()
    {
        if (waveAudioSource != null && waveSound != null)
        {
            waveAudioSource.PlayOneShot(waveSound);
        }
    }
}
