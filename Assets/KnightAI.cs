
using UnityEngine;
using System.Collections;

public class KnightAI : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private int damage = 10;
    [SerializeField] private float attackInterval = 0.5f;
    [SerializeField] private LayerMask enemyLayers;

    [Header("Attack Animation")]
    [SerializeField] private Transform visual;
    [SerializeField] private float attackMoveDistance = 0.12f;
    [SerializeField] private float attackRotation = 18f;
    [SerializeField] private float animationDuration = 0.16f;

    private bool isActivated = false;
    private float attackTimer = 0f;
    private Coroutine attackAnimation;

    private Vector3 visualStartPosition;
    private Quaternion visualStartRotation;

    private void Awake()
    {
        if (visual == null)
        {
            SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();

            if (sr != null)
                visual = sr.transform;
        }

        if (visual != null)
        {
            visualStartPosition = visual.localPosition;
            visualStartRotation = visual.localRotation;
        }
    }

    private void Update()
    {
        if (!isActivated)
            return;

        attackTimer -= Time.deltaTime;

        LizardEnemy target = FindTarget();

        if (target == null)
            return;

        if (attackTimer <= 0f)
        {
            Attack(target);
            attackTimer = attackInterval;
        }
    }

    // Вызывается PlacementManager после успешного размещения.
    public void Activate()
    {
        isActivated = true;
        attackTimer = 0f;

        Debug.Log("Рыцарь активирован и готов к бою!");
    }

    private LizardEnemy FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            attackRadius,
            enemyLayers
        );

        LizardEnemy closestTarget = null;
        float closestDistance = float.MaxValue;

        foreach (Collider2D hit in hits)
        {
            LizardEnemy enemy = hit.GetComponentInParent<LizardEnemy>();

            if (enemy == null || enemy.CurrentHealth <= 0)
                continue;

            float distance = Vector2.Distance(
                transform.position,
                enemy.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestTarget = enemy;
            }
        }

        return closestTarget;
    }

    private void Attack(LizardEnemy target)
    {
        if (target == null)
            return;

        target.TakeDamage(damage);

        if (visual != null)
        {
            if (attackAnimation != null)
                StopCoroutine(attackAnimation);

            attackAnimation = StartCoroutine(AttackAnimation(target));
        }

        Debug.Log("Рыцарь атаковал ящерицу! Урон: " + damage);
    }

    private IEnumerator AttackAnimation(LizardEnemy target)
    {
        Vector3 direction = target.transform.position - transform.position;
        direction.z = 0f;

        if (direction.sqrMagnitude < 0.001f)
            direction = Vector3.right;

        direction.Normalize();

        // Небольшой диагональный рывок.
        Vector3 diagonalDirection = new Vector3(
            direction.x,
            direction.y,
            0f
        ).normalized;

        Vector3 targetPosition =
            visualStartPosition + diagonalDirection * attackMoveDistance;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / animationDuration);

            // Сначала рывок, затем возврат.
            float movement = Mathf.Sin(progress * Mathf.PI);

            visual.localPosition = Vector3.Lerp(
                visualStartPosition,
                targetPosition,
                movement
            );

            float rotation = Mathf.Sin(progress * Mathf.PI) * attackRotation;

            visual.localRotation =
                visualStartRotation * Quaternion.Euler(0f, 0f, rotation);

            yield return null;
        }

        visual.localPosition = visualStartPosition;
        visual.localRotation = visualStartRotation;

        attackAnimation = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }

    private void OnValidate()
    {
        attackRadius = Mathf.Max(0.1f, attackRadius);
        damage = Mathf.Max(1, damage);
        attackInterval = Mathf.Max(0.05f, attackInterval);
        attackMoveDistance = Mathf.Max(0f, attackMoveDistance);
        attackRotation = Mathf.Max(0f, attackRotation);
        animationDuration = Mathf.Max(0.01f, animationDuration);
    }
}
