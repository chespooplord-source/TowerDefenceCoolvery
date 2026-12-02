using UnityEngine;

public class UnitSelectionManager : MonoBehaviour
{
    public static UnitSelectionManager Instance { get; private set; }

    [Header("Unit Panels")]
    [SerializeField] private GameObject peasantPanel;
    [SerializeField] private GameObject knightPanel;

    [Header("Panel Controllers")]
    [SerializeField] private PeasantPanelUI peasantPanelUI;

    private PeasantAI selectedPeasant;
    private KnightAI selectedKnight;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        CloseAllPanels();
    }

    public void SelectPeasant(PeasantAI peasant)
    {
        if (peasant == null)
            return;

        // Повторный клик по тому же дому закрывает панель.
        if (selectedPeasant == peasant &&
            peasantPanel != null &&
            peasantPanel.activeSelf)
        {
            CloseAllPanels();
            Debug.Log("Панель крестьянина закрыта.");
            return;
        }

        selectedPeasant = peasant;
        selectedKnight = null;

        if (knightPanel != null)
            knightPanel.SetActive(false);

        if (peasantPanel != null)
            peasantPanel.SetActive(true);

        if (peasantPanelUI != null)
            peasantPanelUI.ShowPeasant(peasant);
        else
            Debug.LogWarning("UnitSelectionManager: PeasantPanelUI не назначен!");

        Debug.Log("Выбран крестьянин: " + peasant.name);
    }

    public void SelectKnight(KnightAI knight)
    {
        if (knight == null)
            return;

        if (selectedKnight == knight &&
            knightPanel != null &&
            knightPanel.activeSelf)
        {
            CloseAllPanels();
            Debug.Log("Панель рыцаря закрыта.");
            return;
        }

        selectedKnight = knight;
        selectedPeasant = null;

        if (peasantPanelUI != null)
            peasantPanelUI.ClearSelection();

        if (peasantPanel != null)
            peasantPanel.SetActive(false);

        if (knightPanel != null)
            knightPanel.SetActive(true);

        Debug.Log("Выбран рыцарь: " + knight.name);
    }

    public void CloseAllPanels()
    {
        selectedPeasant = null;
        selectedKnight = null;

        if (peasantPanelUI != null)
            peasantPanelUI.ClearSelection();

        if (peasantPanel != null)
            peasantPanel.SetActive(false);

        if (knightPanel != null)
            knightPanel.SetActive(false);
    }

    public PeasantAI GetSelectedPeasant()
    {
        return selectedPeasant;
    }

    public KnightAI GetSelectedKnight()
    {
        return selectedKnight;
    }
}