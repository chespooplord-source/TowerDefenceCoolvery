
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum UnitType
{
    Peasant,
    Knight
}

public class UnitProductionManager : MonoBehaviour
{
    [Header("Production Time")]
    [SerializeField] private float peasantProductionTime = 10f;
    [SerializeField] private float knightProductionTime = 15f;

    [Header("Storage UI")]
    [SerializeField] private GameObject storagePanel;
    [SerializeField] private Button storageButton;
    [SerializeField] private Button closeStorageButton;

    [Header("Production Texts")]
    [SerializeField] private TMP_Text queueText;
    [SerializeField] private TMP_Text productionTimerText;
    [SerializeField] private TMP_Text readyCountText;

    [Header("Ready Unit Buttons")]
    [SerializeField] private Button readyPeasantButton;
    [SerializeField] private Button readyKnightButton;

    private readonly Queue<UnitType> productionQueue =
        new Queue<UnitType>();

    private int readyPeasants;
    private int readyKnights;

    private bool isProducing;
    private UnitType currentUnit;
    private float productionTimer;
    private float currentProductionTime;

    public event Action<UnitType> OnReadyUnitSelected;

    public int ReadyPeasants => readyPeasants;
    public int ReadyKnights => readyKnights;

    private void Awake()
    {
        if (storageButton != null)
            storageButton.onClick.AddListener(ToggleStorage);

        if (closeStorageButton != null)
            closeStorageButton.onClick.AddListener(CloseStorage);

        if (readyPeasantButton != null)
        {
            readyPeasantButton.onClick.AddListener(
                () =>
                {
                    if (GameManager.IsGameStarted &&
                        !GameManager.IsGameOver)
                    {
                        OnReadyUnitSelected?.Invoke(UnitType.Peasant);
                    }
                }
            );
        }

        if (readyKnightButton != null)
        {
            readyKnightButton.onClick.AddListener(
                () =>
                {
                    if (GameManager.IsGameStarted &&
                        !GameManager.IsGameOver)
                    {
                        OnReadyUnitSelected?.Invoke(UnitType.Knight);
                    }
                }
            );
        }
    }

    private void Start()
    {
        if (storagePanel != null)
            storagePanel.SetActive(false);

        UpdateStorageUI();
    }

    private void Update()
    {
        if (!GameManager.IsGameStarted ||
            GameManager.IsGameOver ||
            !isProducing)
            return;

        productionTimer -= Time.deltaTime;

        if (productionTimer <= 0f)
            CompleteCurrentProduction();

        UpdateProductionUI();
    }

    public void RequestPeasant()
    {
        if (!GameManager.IsGameStarted ||
            GameManager.IsGameOver ||
            GameManager.Instance == null)
            return;

        if (GameManager.Instance.wheat <
            GameManager.Instance.peasantCost)
        {
            Debug.Log("Недостаточно пшеницы для заказа крестьянина!");
            return;
        }

        GameManager.Instance.wheat -= GameManager.Instance.peasantCost;
        GameManager.Instance.UpdateUI();

        productionQueue.Enqueue(UnitType.Peasant);

        StartNextProduction();
        UpdateStorageUI();

        Debug.Log("Крестьянин добавлен в очередь производства.");
    }

    public void RequestKnight()
    {
        if (!GameManager.IsGameStarted ||
            GameManager.IsGameOver ||
            GameManager.Instance == null)
            return;

        if (GameManager.Instance.wheat <
            GameManager.Instance.knightCost)
        {
            Debug.Log("Недостаточно пшеницы для заказа рыцаря!");
            return;
        }

        GameManager.Instance.wheat -= GameManager.Instance.knightCost;
        GameManager.Instance.UpdateUI();

        productionQueue.Enqueue(UnitType.Knight);

        StartNextProduction();
        UpdateStorageUI();

        Debug.Log("Рыцарь добавлен в очередь производства.");
    }

    private void StartNextProduction()
    {
        if (isProducing || productionQueue.Count == 0)
            return;

        currentUnit = productionQueue.Dequeue();

        currentProductionTime = currentUnit == UnitType.Peasant
            ? peasantProductionTime
            : knightProductionTime;

        productionTimer = currentProductionTime;
        isProducing = true;

        UpdateStorageUI();
    }

    private void CompleteCurrentProduction()
    {
        if (currentUnit == UnitType.Peasant)
            readyPeasants++;
        else
            readyKnights++;

        isProducing = false;
        productionTimer = 0f;

        Debug.Log("Производство завершено: " + currentUnit);

        StartNextProduction();
        UpdateStorageUI();
    }

    public bool TakeReadyUnit(UnitType type)
    {
        if (!GameManager.IsGameStarted ||
            GameManager.IsGameOver)
            return false;

        if (type == UnitType.Peasant)
        {
            if (readyPeasants <= 0)
                return false;

            readyPeasants--;
        }
        else
        {
            if (readyKnights <= 0)
                return false;

            readyKnights--;
        }

        UpdateStorageUI();
        return true;
    }

    public void ReturnReadyUnit(UnitType type)
    {
        if (type == UnitType.Peasant)
            readyPeasants++;
        else
            readyKnights++;

        UpdateStorageUI();
    }

    public void ToggleStorage()
    {
        if (!GameManager.IsGameStarted ||
            GameManager.IsGameOver ||
            storagePanel == null)
            return;

        storagePanel.SetActive(!storagePanel.activeSelf);
        UpdateStorageUI();
    }

    public void CloseStorage()
    {
        if (storagePanel != null)
            storagePanel.SetActive(false);
    }

    // Полный сброс производства при выходе в главное меню.
    public void ResetProduction()
    {
        productionQueue.Clear();

        readyPeasants = 0;
        readyKnights = 0;

        isProducing = false;
        productionTimer = 0f;
        currentProductionTime = 0f;

        currentUnit = UnitType.Peasant;

        CloseStorage();

        UpdateStorageUI();

        Debug.Log("Производство и склад полностью сброшены.");
    }

    private void UpdateStorageUI()
    {
        if (readyCountText != null)
        {
            readyCountText.text =
                "Готово: " + (readyPeasants + readyKnights);
        }

        if (readyPeasantButton != null)
        {
            TMP_Text text =
                readyPeasantButton.GetComponentInChildren<TMP_Text>();

            if (text != null)
                text.text = "Крестьянин: " + readyPeasants;

            readyPeasantButton.interactable = readyPeasants > 0;
        }

        if (readyKnightButton != null)
        {
            TMP_Text text =
                readyKnightButton.GetComponentInChildren<TMP_Text>();

            if (text != null)
                text.text = "Рыцарь: " + readyKnights;

            readyKnightButton.interactable = readyKnights > 0;
        }

        UpdateProductionUI();
    }

    private void UpdateProductionUI()
    {
        if (productionTimerText != null)
        {
            if (isProducing)
            {
                string unitName = currentUnit == UnitType.Peasant
                    ? "Крестьянин"
                    : "Рыцарь";

                productionTimerText.text =
                    unitName + ": " +
                    Mathf.CeilToInt(productionTimer) + " сек.";
            }
            else
            {
                productionTimerText.text = "Производство: нет";
            }
        }

        if (queueText != null)
        {
            queueText.text = "Очередь: " + productionQueue.Count;
        }
    }

    private void OnValidate()
    {
        peasantProductionTime = Mathf.Max(0.1f, peasantProductionTime);
        knightProductionTime = Mathf.Max(0.1f, knightProductionTime);
    }
}
