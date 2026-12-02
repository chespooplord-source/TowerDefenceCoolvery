using UnityEngine;
using System.Collections.Generic;

public class PlacementManager : MonoBehaviour
{
    [Header("Peasant Prefabs")]
    [SerializeField] private GameObject housePrefab;
    [SerializeField] private GameObject peasantPrefab;

    [Header("Knight Prefab")]
    [SerializeField] private GameObject knightPrefab;

    [Header("Peasant Settings")]
    [SerializeField]
    private Vector3 peasantSpawnOffset = new Vector3(0f, -0.8f, 0f);

    [Header("UI Integration")]
    [SerializeField] private GameObject buildingMenu;
    [SerializeField] private GameObject cancelPlacementButton;

    [Header("Production System")]
    [SerializeField] private UnitProductionManager productionManager;

    [Header("Placement Collision")]
    [SerializeField] private LayerMask unitLayers;

    [SerializeField] private float housePlacementRadius = 0.8f;
    [SerializeField] private float peasantPlacementRadius = 0.35f;
    [SerializeField] private float knightPlacementRadius = 0.45f;

    private GameObject currentPreview;
    private GameObject currentPrefab;

    private SpriteRenderer[] previewRenderers;
    private Color[] originalColors;

    private bool isPlacing;
    private bool placingPeasant;
    private bool currentPositionIsValid;
    private bool hasReservedReadyUnit;

    // Все объекты, созданные во время текущего матча.
    private readonly List<GameObject> spawnedMatchObjects =
        new List<GameObject>();

    private void OnEnable()
    {
        if (productionManager != null)
            productionManager.OnReadyUnitSelected += HandleReadyUnitSelected;
    }

    private void OnDisable()
    {
        if (productionManager != null)
            productionManager.OnReadyUnitSelected -= HandleReadyUnitSelected;
    }

    private void Start()
    {
        if (productionManager == null)
            Debug.LogError("PlacementManager: не назначен Production Manager!");
    }

    private void HandleReadyUnitSelected(UnitType type)
    {
        if (isPlacing)
            return;

        if (productionManager == null)
            return;

        productionManager.CloseStorage();

        if (type == UnitType.Peasant)
        {
            if (housePrefab == null || peasantPrefab == null)
            {
                Debug.LogError("Не назначен House Prefab или Peasant Prefab!");
                return;
            }
        }
        else
        {
            if (knightPrefab == null)
            {
                Debug.LogError("Не назначен Knight Prefab!");
                return;
            }
        }

        if (!productionManager.TakeReadyUnit(type))
            return;

        hasReservedReadyUnit = true;
        placingPeasant = type == UnitType.Peasant;

        BeginPlacement(placingPeasant ? housePrefab : knightPrefab);
    }

    private void BeginPlacement(GameObject prefab)
    {
        isPlacing = true;
        currentPrefab = prefab;

        if (buildingMenu != null)
            buildingMenu.SetActive(false);

        if (cancelPlacementButton != null)
            cancelPlacementButton.SetActive(true);

        currentPreview = Instantiate(currentPrefab);

        PeasantAI[] previewAI =
            currentPreview.GetComponentsInChildren<PeasantAI>(true);

        foreach (PeasantAI ai in previewAI)
            ai.enabled = false;

        Collider2D[] colliders =
            currentPreview.GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in colliders)
            col.enabled = false;

        previewRenderers =
            currentPreview.GetComponentsInChildren<SpriteRenderer>(true);

        originalColors = new Color[previewRenderers.Length];

        for (int i = 0; i < previewRenderers.Length; i++)
            originalColors[i] = previewRenderers[i].color;

        Debug.Log("Начато размещение: " + prefab.name);
    }

    private void Update()
    {
        if (!isPlacing || currentPreview == null)
            return;

        Vector3 mouseWorldPos = GetMouseWorldPosition();

        currentPreview.transform.position = mouseWorldPos;

        currentPositionIsValid = CanPlaceAt(mouseWorldPos);

        UpdatePreviewColor(currentPositionIsValid);

        if (IsPointerOverCancelButton())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            if (currentPositionIsValid)
                PlaceUnit(mouseWorldPos);
            else
                Debug.Log("Место занято! Выбери другую позицию.");
        }
    }

    private bool IsPointerOverCancelButton()
    {
        if (cancelPlacementButton == null ||
            !cancelPlacementButton.activeInHierarchy)
            return false;

        RectTransform rect =
            cancelPlacementButton.GetComponent<RectTransform>();

        if (rect == null)
            return false;

        Canvas canvas =
            cancelPlacementButton.GetComponentInParent<Canvas>();

        Camera uiCamera = null;

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.worldCamera;
        }

        return RectTransformUtility.RectangleContainsScreenPoint(
            rect,
            Input.mousePosition,
            uiCamera
        );
    }

    private bool CanPlaceAt(Vector3 position)
    {
        if (unitLayers.value == 0)
            return true;

        if (placingPeasant)
        {
            if (IsOccupied(position, housePlacementRadius))
                return false;

            Vector3 peasantPosition =
                position + peasantSpawnOffset;

            if (IsOccupied(peasantPosition, peasantPlacementRadius))
                return false;

            return true;
        }

        return !IsOccupied(position, knightPlacementRadius);
    }

    private bool IsOccupied(Vector3 position, float radius)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            position,
            radius,
            unitLayers
        );

        return hits.Length > 0;
    }

    private void UpdatePreviewColor(bool canPlace)
    {
        if (previewRenderers == null)
            return;

        for (int i = 0; i < previewRenderers.Length; i++)
        {
            if (canPlace)
            {
                Color color = originalColors[i];
                color.a = 0.5f;
                previewRenderers[i].color = color;
            }
            else
            {
                previewRenderers[i].color =
                    new Color(1f, 0.2f, 0.2f, 0.5f);
            }
        }
    }

    private void PlaceUnit(Vector3 position)
    {
        if (!isPlacing || !currentPositionIsValid)
            return;

        if (GameManager.Instance == null)
            return;

        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }

        if (placingPeasant)
        {
            PlacePeasant(position);
            GameManager.Instance.peasants++;
        }
        else
        {
            PlaceKnight(position);
            GameManager.Instance.warriors++;
        }

        GameManager.Instance.UpdateUI();

        hasReservedReadyUnit = false;

        FinishPlacement();

        Debug.Log("Юнит успешно размещён!");
    }

    private void PlacePeasant(Vector3 position)
    {
        GameObject finalHouse = Instantiate(
            housePrefab,
            position,
            Quaternion.identity
        );

        // Запоминаем дом для последующей очистки.
        spawnedMatchObjects.Add(finalHouse);

        Collider2D[] colliders =
            finalHouse.GetComponentsInChildren<Collider2D>(true);

        foreach (Collider2D col in colliders)
            col.enabled = true;

        Vector3 peasantPosition =
            finalHouse.transform.position + peasantSpawnOffset;

        GameObject newPeasant = Instantiate(
            peasantPrefab,
            peasantPosition,
            Quaternion.identity
        );

        // Запоминаем крестьянина.
        spawnedMatchObjects.Add(newPeasant);

        PeasantAI peasantAI = newPeasant.GetComponent<PeasantAI>();
        HouseController houseController =
            finalHouse.GetComponent<HouseController>();

        if (peasantAI != null)
        {
            peasantAI.SetHome(
                finalHouse.transform,
                peasantSpawnOffset
            );
        }
        else
        {
            Debug.LogError("На Peasant Prefab отсутствует PeasantAI!");
        }

        if (houseController != null && peasantAI != null)
        {
            houseController.SetPeasant(peasantAI);
        }
        else if (houseController == null)
        {
            Debug.LogError("На House Prefab отсутствует HouseController!");
        }
    }

    private void PlaceKnight(Vector3 position)
    {
        GameObject newKnight = Instantiate(
            knightPrefab,
            position,
            Quaternion.identity
        );

        // Запоминаем рыцаря.
        spawnedMatchObjects.Add(newKnight);

        KnightAI knightAI = newKnight.GetComponent<KnightAI>();

        if (knightAI != null)
        {
            knightAI.Activate();
        }
        else
        {
            Debug.LogError("На Knight Prefab отсутствует KnightAI!");
        }

        Debug.Log("Рыцарь размещён и активирован!");
    }

    public void CancelPlacement()
    {
        if (!isPlacing)
            return;

        isPlacing = false;
        currentPositionIsValid = false;

        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }

        currentPrefab = null;
        previewRenderers = null;
        originalColors = null;

        if (hasReservedReadyUnit && productionManager != null)
        {
            UnitType type = placingPeasant
                ? UnitType.Peasant
                : UnitType.Knight;

            productionManager.ReturnReadyUnit(type);
        }

        hasReservedReadyUnit = false;

        if (cancelPlacementButton != null)
            cancelPlacementButton.SetActive(false);

        if (buildingMenu != null)
            buildingMenu.SetActive(false);

        Debug.Log("Размещение отменено. Юнит возвращён на склад.");
    }

    private void FinishPlacement()
    {
        isPlacing = false;
        currentPositionIsValid = false;

        currentPrefab = null;
        previewRenderers = null;
        originalColors = null;

        if (cancelPlacementButton != null)
            cancelPlacementButton.SetActive(false);
    }

    // Удаление случайного рыцаря с карты при голоде.
    public bool RemoveRandomPlacedKnight()
    {
        List<GameObject> placedKnights = new List<GameObject>();

        foreach (GameObject obj in spawnedMatchObjects)
        {
            if (obj == null)
                continue;

            KnightAI knight = obj.GetComponentInChildren<KnightAI>(true);

            if (knight != null)
                placedKnights.Add(obj);
        }

        if (placedKnights.Count == 0)
            return false;

        int randomIndex = Random.Range(0, placedKnights.Count);
        GameObject selectedKnight = placedKnights[randomIndex];

        spawnedMatchObjects.Remove(selectedKnight);
        Destroy(selectedKnight);

        Debug.Log("Рыцарь умер от голода!");

        return true;
    }

    // Полная очистка созданных во время матча объектов.
    public void ResetPlacedUnits()
    {
        // Удаляем незавершённое размещение.
        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }

        // Возвращаем зарезервированного юнита на склад.
        if (hasReservedReadyUnit && productionManager != null)
        {
            UnitType type = placingPeasant
                ? UnitType.Peasant
                : UnitType.Knight;

            productionManager.ReturnReadyUnit(type);
        }

        hasReservedReadyUnit = false;

        isPlacing = false;
        placingPeasant = false;
        currentPositionIsValid = false;

        currentPrefab = null;
        previewRenderers = null;
        originalColors = null;

        // Удаляем все дома, крестьян и рыцарей этого матча.
        foreach (GameObject spawnedObject in spawnedMatchObjects)
        {
            if (spawnedObject != null)
                Destroy(spawnedObject);
        }

        spawnedMatchObjects.Clear();

        if (cancelPlacementButton != null)
            cancelPlacementButton.SetActive(false);

        if (buildingMenu != null)
            buildingMenu.SetActive(false);

        Debug.Log("Все размещённые юниты и дома удалены.");
    }

    private Vector3 GetMouseWorldPosition()
    {
        Vector3 mousePos = Input.mousePosition;

        if (Camera.main != null)
        {
            Vector3 worldPos =
                Camera.main.ScreenToWorldPoint(mousePos);

            worldPos.z = 0f;

            return worldPos;
        }

        return Vector3.zero;
    }
}