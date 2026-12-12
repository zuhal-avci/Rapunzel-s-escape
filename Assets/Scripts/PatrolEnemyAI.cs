using UnityEngine;
using System.Collections;

public class PatrolEnemyAI : MonoBehaviour
{
    [Header("Devriye Ayarlarý")]
    public Transform pointA;
    public Transform pointB;
    public float moveSpeed = 2f;
    private Transform nextPoint;
    private bool movingToB = true;

    [Header("Saldýrý Ayarlarý")]
    public float attackCooldown = 1.5f;
    public float attackWaitTime = 0.3f;
    public float verticalLaunchOffset = 0.4f;
    public float attackRange = 4.0f;
    public float horizontalLaunchOffset = 0.5f;

    [Header("Düþman Iþýn Ayarlarý")]
    public GameObject enemyShotPrefab;

    [Header("Düþman Can Ayarlarý")]
    public int maxHealth = 3;
    private int currentHealth;
    public Animator enemyAnimator;
    public string attackBoolParam = "isAttacking";

    private Transform playerTransform;
    private bool isPlayerInRange = false;
    private bool canAttack = true;
    private bool currentlyAttacking = false;
    private Vector3 attackTargetPosition;
    private bool isDead = false;

    void Start()
    {
        nextPoint = pointB;

        currentHealth = maxHealth;

        if (enemyAnimator == null)
            enemyAnimator = GetComponent<Animator>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTransform = player.transform;
    }

    void Update()
    {
        if (playerTransform == null || currentlyAttacking || isDead)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerTransform.position);

        isPlayerInRange = distanceToPlayer <= attackRange;

        if (isPlayerInRange)
        {
            HandleAttackOrientation();

            if (canAttack)
                HandleAttackState();
        }
        else
        {
            if (!currentlyAttacking)
            {
                PatrolMovement();
                enemyAnimator.SetBool(attackBoolParam, false);
            }
        }
    }

    // ==============================
    // SALDIRI
    // ==============================
    void HandleAttackState()
    {
        if (playerTransform != null)
            attackTargetPosition = playerTransform.position;

        StartCoroutine(AttackRoutine());
    }

    IEnumerator AttackRoutine()
    {
        currentlyAttacking = true;
        canAttack = false;

        enemyAnimator.SetBool(attackBoolParam, true);
        HandleAttackOrientation();

        yield return new WaitForSeconds(attackWaitTime);

        if (enemyShotPrefab != null)
        {
            float facingDirection = Mathf.Sign(transform.localScale.x);

            Vector3 launchPosition = transform.position;
            launchPosition += Vector3.up * verticalLaunchOffset;
            launchPosition += Vector3.right * (horizontalLaunchOffset * facingDirection);

            GameObject shot = Instantiate(enemyShotPrefab, launchPosition, Quaternion.identity);

            Vector2 direction = (attackTargetPosition - transform.position);

            if (shot.GetComponent<EnemyShot>() != null)
                shot.GetComponent<EnemyShot>().Fire(direction);
        }

        float totalAnimDuration = enemyAnimator.GetCurrentAnimatorStateInfo(0).length;
        float remainingAnimTime = totalAnimDuration - attackWaitTime;

        if (remainingAnimTime > 0)
            yield return new WaitForSeconds(remainingAnimTime);

        currentlyAttacking = false;
        enemyAnimator.SetBool(attackBoolParam, false);

        yield return new WaitForSeconds(attackCooldown);

        canAttack = true;
    }

    // ==============================
    // DEVRIYE
    // ==============================
    void PatrolMovement()
    {
        transform.position = Vector3.MoveTowards(transform.position, nextPoint.position, moveSpeed * Time.deltaTime);

        Vector3 scale = transform.localScale;
        if (nextPoint.position.x > transform.position.x)
            scale.x = Mathf.Abs(scale.x);
        else
            scale.x = -Mathf.Abs(scale.x);

        transform.localScale = scale;

        if (Vector3.Distance(transform.position, nextPoint.position) < 0.1f)
        {
            nextPoint = movingToB ? pointA : pointB;
            movingToB = !movingToB;
        }
    }

    // ==============================
    // YÖN BELÝRLEME
    // ==============================
    void HandleAttackOrientation()
    {
        Vector3 direction = playerTransform.position - transform.position;
        Vector3 scale = transform.localScale;

        scale.x = direction.x > 0 ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    // ==============================
    // HASAR ALMA ve ÖLÜM
    // ==============================

    public void TakeDamage(int amount = 1)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (currentHealth <= 0)
            Die();
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;

        if (enemyAnimator != null)
            enemyAnimator.SetTrigger("Die");

        // GameManager’a haber ver
        if (GameManagerLevel2.instance != null)
            GameManagerLevel2.instance.EnemyKilled();

        StartCoroutine(DeathRoutine());
    }

    IEnumerator DeathRoutine()
    {
        yield return new WaitForSeconds(0.7f);
        Destroy(gameObject);
    }
}
