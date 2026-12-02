
using UnityEngine;
using System.Collections;
using UnityEngine.Video;

public class PeasantAI : MonoBehaviour
{
    [System.Serializable]
    public class PeasantLevel
    {
        [Header("Level Settings")]
        public float moveSpeed = 2f;
        public float workDuration = 2f;
        public int wheatPerTrip = 5;

        [Header("Upgrade Cost")]
        public int upgradeWheatCost = 10;
        public int upgradeCoinCost = 0;
    }

    [Header("Level System")]
    [SerializeField] private PeasantLevel[] levels = new PeasantLevel[4];

    [SerializeField] private int currentLevel = 0;

    public int CurrentLevel => currentLevel;
    public float MoveSpeed => moveSpeed;
    public float WorkDuration => workDuration;
    public int WheatPerTrip => wheatPerTrip;

    [Header("Toy Soldier Movement")]
    public float jumpHeight = 0.5f;
    public float jumpSpeed = 5f;
    public float wobbleIntensity = 10f;
    public float wobbleSpeed = 5f;

    [Header("Offsets")]
    public Vector3 houseOffset = new Vector3(0f, -0.8f, 0f);
    public Vector3 fieldOffset = Vector3.zero;

    private Transform houseTransform;
    public Transform HomeTransform => houseTransform;
    private Transform fieldTransform;
    private Vector3 targetPosition;

    private bool hasHome = false;
    private bool isWorking = false;
    private bool headingToField = true;
    private bool hasWheat = false;

    private SpriteRenderer spriteRenderer;
    private VideoPlayer videoPlayer;

    private float movementTime = 0f;

    private float moveSpeed;
    private float workDuration;
    private int wheatPerTrip;

    private void Awake()
    {
        ApplyLevelStats();
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        videoPlayer = GetComponent<VideoPlayer>();

        if (!hasHome || houseTransform == null)
            return;

        FindClosestField();
        SetNextTarget();
    }

    public void SetHome(Transform homeTransform, Vector3 offset)
    {
        if (homeTransform == null)
            return;

        houseTransform = homeTransform;
        houseOffset = offset;
        hasHome = true;

        transform.position = houseTransform.position + houseOffset;

        FindClosestField();
        SetNextTarget();
    }

    void Update()
    {
        if (!GameManager.IsGameStarted || Time.timeScale == 0f)
        {
            if (videoPlayer != null && videoPlayer.isPlaying)
                videoPlayer.Pause();

            if (!GameManager.IsGameStarted && hasHome)
                ResetPeasantState();

            return;
        }

        HandleAnimationRendering();

        if (!hasHome || houseTransform == null || fieldTransform == null)
            return;

        if (isWorking)
            return;

        MoveTowardsTarget();
    }

    private void ApplyLevelStats()
    {
        if (levels == null || levels.Length == 0)
            return;

        currentLevel = Mathf.Clamp(currentLevel, 0, levels.Length - 1);

        PeasantLevel stats = levels[currentLevel];

        if (stats == null)
            return;

        moveSpeed = Mathf.Max(0.1f, stats.moveSpeed);
        workDuration = Mathf.Max(0.1f, stats.workDuration);
        wheatPerTrip = Mathf.Max(1, stats.wheatPerTrip);
    }

    public bool Upgrade()
    {
        if (!GameManager.IsGameStarted || GameManager.IsGameOver)
            return false;

        if (levels == null || currentLevel >= levels.Length - 1)
            return false;

        PeasantLevel nextLevel = levels[currentLevel + 1];

        if (nextLevel == null || GameManager.Instance == null)
            return false;

        if (GameManager.Instance.wheat < nextLevel.upgradeWheatCost ||
            GameManager.Instance.coins < nextLevel.upgradeCoinCost)
            return false;

        GameManager.Instance.wheat -= nextLevel.upgradeWheatCost;
        GameManager.Instance.coins -= nextLevel.upgradeCoinCost;

        currentLevel++;

        ApplyLevelStats();
        GameManager.Instance.UpdateUI();

        Debug.Log("Крестьянин улучшен до уровня " + currentLevel);

        return true;
    }

    public bool IsMaxLevel()
    {
        return levels == null || currentLevel >= levels.Length - 1;
    }

    public int GetUpgradeWheatCost()
    {
        if (IsMaxLevel())
            return 0;

        return levels[currentLevel + 1].upgradeWheatCost;
    }

    public int GetUpgradeCoinCost()
    {
        if (IsMaxLevel())
            return 0;

        return levels[currentLevel + 1].upgradeCoinCost;
    }

    private void FindClosestField()
    {
        GameObject[] fields = GameObject.FindGameObjectsWithTag("WheatField");

        if (fields.Length == 0)
        {
            fieldTransform = null;
            Debug.LogWarning("PeasantAI: Не найдено ни одного объекта с тегом WheatField!");
            return;
        }

        GameObject closestField = null;
        float closestDistance = Mathf.Infinity;

        Vector3 searchPosition = houseTransform != null
            ? houseTransform.position
            : transform.position;

        foreach (GameObject field in fields)
        {
            float distance = Vector3.Distance(
                searchPosition,
                field.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestField = field;
            }
        }

        if (closestField != null)
            fieldTransform = closestField.transform;
    }

    private void MoveTowardsTarget()
    {
        if (videoPlayer != null && !videoPlayer.isPlaying)
            videoPlayer.Play();

        Vector3 currentPos = transform.position;

        float currentJumpOffsetY =
            Mathf.Abs(Mathf.Sin(movementTime * jumpSpeed)) * jumpHeight;

        currentPos.y -= currentJumpOffsetY;

        Vector3 nextPos = Vector3.MoveTowards(
            currentPos,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (nextPos != currentPos)
        {
            movementTime += Time.deltaTime;

            float jumpOffsetY =
                Mathf.Abs(Mathf.Sin(movementTime * jumpSpeed)) * jumpHeight;

            nextPos.y += jumpOffsetY;

            float wobbleZ =
                Mathf.Sin(movementTime * wobbleSpeed) * wobbleIntensity;

            transform.rotation = Quaternion.Euler(0f, 0f, wobbleZ);
        }

        transform.position = nextPos;

        if (nextPos.x > currentPos.x)
        {
            if (spriteRenderer != null)
                spriteRenderer.flipX = true;
        }
        else if (nextPos.x < currentPos.x)
        {
            if (spriteRenderer != null)
                spriteRenderer.flipX = false;
        }

        Vector2 pos2D = new Vector2(
            transform.position.x,
            transform.position.y -
            Mathf.Abs(Mathf.Sin(movementTime * jumpSpeed)) * jumpHeight
        );

        Vector2 target2D = new Vector2(
            targetPosition.x,
            targetPosition.y
        );

        if (Vector2.Distance(pos2D, target2D) < 0.1f)
        {
            if (!isWorking)
                StartCoroutine(WorkRoutine());
        }
    }

    private IEnumerator WorkRoutine()
    {
        isWorking = true;

        if (videoPlayer != null && videoPlayer.isPlaying)
            videoPlayer.Pause();

        transform.rotation = Quaternion.identity;
        movementTime = 0f;

        yield return new WaitForSeconds(workDuration);

        if (headingToField)
        {
            hasWheat = true;
        }
        else
        {
            if (hasWheat && GameManager.Instance != null)
            {
                GameManager.Instance.AddWheatFromPeasant(wheatPerTrip);
                hasWheat = false;
            }
        }

        headingToField = !headingToField;

        SetNextTarget();

        isWorking = false;
    }

    private void SetNextTarget()
    {
        if (!hasHome || houseTransform == null || fieldTransform == null)
            return;

        if (headingToField)
            targetPosition = fieldTransform.position + fieldOffset;
        else
            targetPosition = houseTransform.position + houseOffset;
    }

    private void ResetPeasantState()
    {
        if (!hasHome || houseTransform == null)
            return;

        StopAllCoroutines();

        isWorking = false;
        headingToField = true;
        hasWheat = false;
        movementTime = 0f;

        transform.rotation = Quaternion.identity;
        transform.position = houseTransform.position + houseOffset;

        FindClosestField();
        SetNextTarget();
    }

    private void HandleAnimationRendering()
    {
        if (videoPlayer != null &&
            videoPlayer.texture != null &&
            spriteRenderer != null)
        {
            Texture2D texture = videoPlayer.texture as Texture2D;

            if (texture != null)
            {
                spriteRenderer.sprite = Sprite.Create(
                    texture,
                    new Rect(0, 0, texture.width, texture.height),
                    new Vector2(0.5f, 0.5f)
                );
            }
        }
    }
}
