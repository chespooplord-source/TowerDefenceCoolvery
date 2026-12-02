using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PeasantPanelUI : MonoBehaviour
{
    [Header("Peasant Information")]
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text speedText;
    [SerializeField] private TMP_Text workTimeText;
    [SerializeField] private TMP_Text wheatText;

    [Header("Upgrade")]
    [SerializeField] private TMP_Text upgradeCostText;
    [SerializeField] private Button upgradeButton;

    [Header("Selling")]
    [SerializeField] private Button sellButton;
    [SerializeField] private TMP_Text sellRewardText;
    [SerializeField] private int sellReward = 2;

    private PeasantAI currentPeasant;

    private void Awake()
    {
        if (upgradeButton != null)
            upgradeButton.onClick.AddListener(UpgradeSelectedPeasant);

        if (sellButton != null)
            sellButton.onClick.AddListener(SellSelectedPeasant);
    }

    private void OnDestroy()
    {
        if (upgradeButton != null)
            upgradeButton.onClick.RemoveListener(UpgradeSelectedPeasant);

        if (sellButton != null)
            sellButton.onClick.RemoveListener(SellSelectedPeasant);
    }

    public void ShowPeasant(PeasantAI peasant)
    {
        currentPeasant = peasant;
        RefreshPanel();
    }

    public void RefreshPanel()
    {
        if (currentPeasant == null)
            return;

        if (levelText != null)
            levelText.text = "Уровень: " + currentPeasant.CurrentLevel;

        if (speedText != null)
            speedText.text = "Скорость: " +
                             currentPeasant.MoveSpeed.ToString("0.0");

        if (workTimeText != null)
            workTimeText.text = "Время работы: " +
                                currentPeasant.WorkDuration.ToString("0.0") + " сек.";

        if (wheatText != null)
            wheatText.text = "Пшеницы за поход: " +
                             currentPeasant.WheatPerTrip;

        bool maxLevel = currentPeasant.IsMaxLevel();

        if (maxLevel)
        {
            if (upgradeCostText != null)
                upgradeCostText.text = "Максимальный уровень";

            if (upgradeButton != null)
                upgradeButton.interactable = false;
        }
        else
        {
            if (upgradeCostText != null)
                upgradeCostText.text =
                    currentPeasant.GetUpgradeWheatCost() + " пшеницы";

            if (upgradeButton != null)
                upgradeButton.interactable = true;
        }

        if (sellRewardText != null)
            sellRewardText.text = "+" + sellReward + " пшеницы";
    }

    public void UpgradeSelectedPeasant()
    {
        if (currentPeasant == null)
            return;

        if (currentPeasant.Upgrade())
        {
            RefreshPanel();
            Debug.Log("Панель обновлена после улучшения.");
        }
        else
        {
            Debug.Log("Не удалось улучшить крестьянина. Проверь ресурсы.");
        }
    }

    public void SellSelectedPeasant()
    {
        if (currentPeasant == null)
            return;

        if (!GameManager.IsGameStarted || GameManager.IsGameOver)
            return;

        PeasantAI peasantToSell = currentPeasant;
        Transform home = peasantToSell.HomeTransform;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager не найден!");
            return;
        }

        GameManager.Instance.wheat += sellReward;
        GameManager.Instance.UpdateUI();

        currentPeasant = null;

        if (UnitSelectionManager.Instance != null)
            UnitSelectionManager.Instance.CloseAllPanels();

        if (home != null)
            Destroy(home.gameObject);

        Destroy(peasantToSell.gameObject);

        Debug.Log("Крестьянин продан. Получено пшеницы: " + sellReward);
    }

    public void ClearSelection()
    {
        currentPeasant = null;
    }
}