
using UnityEngine;

public class LizardEnemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Toy Soldier Movement")]
    [SerializeField] private float jumpHeight = 0.5f;
    [SerializeField] private float jumpSpeed = 5f;
    [SerializeField] private float wobbleIntensity = 10f;
    [SerializeField] private float wobbleSpeed = 5f;

    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;

    [Header("Castle Attack")]
    [SerializeField] private CastleHealth castle;

    [SerializeField] private int castleDamage = 10;
    [SerializeField] private float attackInterval = 1f;

    private int currentHealth;
    private int currentWaypoint = 1;

    private SpriteRenderer spriteRenderer;

    private float movementTime = 0f;
    private float attackTimer = 0f;

    private bool isDead = false;
    private bool reachedEnd = false;

    private readonly Vector2[] waypoints =
    {
        new Vector2(-8.066f,  0.357f),
        new Vector2(-4.813f,  0.350f),
        new Vector2(-4.813f, -1.450f),
        new Vector2(-2.635f, -1.450f),
        new Vector2(-2.635f, -0.341f),
        new Vector2(-0.546f, -0.341f),
        new Vector2(-0.546f,  1.001f),
        new Vector2( 1.461f,  1.001f),
        new Vector2( 1.461f, -0.283f),
        new Vector2( 3.810f, -0.283f),
        new Vector2( 3.810f,  1.671f),
        new Vector2( 6.234f,  1.671f),
        new Vector2( 6.234f,  3.221f),
        new Vector2( 6.887f,  3.735f)
    };

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool HasReachedEnd => reachedEnd;

    private void Awake()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void SetCastle(CastleHealth castleReference)
    {
        castle = castleReference;
    }

    private void Update()
    {
        if (isDead || GameManager.IsGameOver)
            return;

        if (Time.timeScale == 0f)
            return;

        if (reachedEnd)
        {
            AttackCastle();
            return;
        }

        MoveAlongPath();
    }

    private void MoveAlongPath()
    {
        if (currentWaypoint >= waypoints.Length)
        {
            reachedEnd = true;
            transform.rotation = Quaternion.identity;
            movementTime = 0f;

            Debug.Log("Ящерица дошла до замка!");

            return;
        }

        Vector3 currentPos = transform.position;

        float currentJumpOffset =
            Mathf.Abs(Mathf.Sin(movementTime * jumpSpeed))
            * jumpHeight;

        currentPos.y -= currentJumpOffset;

        Vector3 targetPosition = new Vector3(
            waypoints[currentWaypoint].x,
            waypoints[currentWaypoint].y,
            transform.position.z
        );

        Vector3 nextPos = Vector3.MoveTowards(
            currentPos,
            targetPosition,
            moveSpeed * Time.deltaTime
        );

        if (nextPos != currentPos)
        {
            movementTime += Time.deltaTime;

            float jumpOffset =
                Mathf.Abs(Mathf.Sin(movementTime * jumpSpeed))
                * jumpHeight;

            nextPos.y += jumpOffset;

            float wobbleZ =
                Mathf.Sin(movementTime * wobbleSpeed)
                * wobbleIntensity;

            transform.rotation = Quaternion.Euler(
                0f, 0f, wobbleZ
            );

            if (spriteRenderer != null)
            {
                if (nextPos.x > currentPos.x)
                    spriteRenderer.flipX = true;
                else if (nextPos.x < currentPos.x)
                    spriteRenderer.flipX = false;
            }
        }

        transform.position = nextPos;

        Vector2 groundPosition = new Vector2(
            transform.position.x,
            transform.position.y -
            Mathf.Abs(Mathf.Sin(movementTime * jumpSpeed))
            * jumpHeight
        );

        if (Vector2.Distance(groundPosition, targetPosition) < 0.02f)
        {
            currentWaypoint++;
        }
    }

    private void AttackCastle()
    {
        if (castle == null)
        {
            Debug.LogError("У ящерицы не назначен Castle!");
            return;
        }

        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval)
        {
            attackTimer = 0f;

            castle.TakeDamage(castleDamage);

            Debug.Log("Ящерица ударила замок!");
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDead || GameManager.IsGameOver || damage <= 0)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log(
            "Ящерица получила урон! HP: " +
            currentHealth + "/" + maxHealth
        );

        if (currentHealth <= 0)
            Die();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Ящерица уничтожена!");

        Destroy(gameObject);
    }

    private void OnValidate()
    {
        moveSpeed = Mathf.Max(0f, moveSpeed);
        jumpHeight = Mathf.Max(0f, jumpHeight);
        jumpSpeed = Mathf.Max(0f, jumpSpeed);
        wobbleIntensity = Mathf.Max(0f, wobbleIntensity);
        wobbleSpeed = Mathf.Max(0f, wobbleSpeed);
        maxHealth = Mathf.Max(1, maxHealth);

        castleDamage = Mathf.Max(0, castleDamage);
        attackInterval = Mathf.Max(0.1f, attackInterval);
    }
}
