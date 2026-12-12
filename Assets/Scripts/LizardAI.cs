using UnityEngine;
using System.Collections;

public class LizardAI : MonoBehaviour
{
    // --- EDİTÖR AYARLARI ---
    [Header("Hız Ayarları")]
    public float patrolSpeed = 3f;
    public float chaseSpeed = 6f;
    public float attackRange = 1f;
    public float attackCooldown = 2f;

    [Header("Algılama Ayarları")]
    [Tooltip("Devriye noktaları dışına ne kadar daha bakılacağını belirler.")]
    public float detectionMarginX = 5f;
    [Tooltip("Oyuncunun algılanması için Lizard'dan ne kadar yüksek veya alçak olabileceği.")]
    public float verticalDetectionTolerance = 2.0f;

    [Header("Saldırı Hasarı")]
    [Tooltip("Her başarılı saldırıda Player'dan düşülecek can miktarı (Genellikle 1).")]
    public int attackDamage = 1;

    [Header("Devriye Noktaları")]
    public Transform pointA;
    public Transform pointB;

    // --- ÖZEL DEĞİŞKENLER ---
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private Transform playerTarget;
    private Transform targetPoint;
    private bool isChasing = false;
    private bool canAttack = true;
    private Transform lastTargetPoint; // Saldırıdan sonra geri çekilme noktası

    // Devriye Noktalarının Sınırları
    private float minX;
    private float maxX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        // Player'ı bul ve kaydet
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }

        // A ve B noktalarının X eksenindeki sınırlarını belirle
        minX = Mathf.Min(pointA.position.x, pointB.position.x) - detectionMarginX;
        maxX = Mathf.Max(pointA.position.x, pointB.position.x) + detectionMarginX;

        targetPoint = pointA;
        lastTargetPoint = pointA; // Başlangıç noktasını kaydet
        StartCoroutine(PatrolRoutine());
    }

    void Update()
    {
        // Geri çekilme rutini çalışıyorsa Update'in diğer kısımlarını atla
        if (!canAttack && isChasing) return;

        // 1. Player Algılama (Pozisyon Kontrolü)
        if (playerTarget != null)
        {
            float playerX = playerTarget.position.x;
            float playerY = playerTarget.position.y;
            float lizardY = transform.position.y;

            bool isInHorizontalArea = (playerX > minX) && (playerX < maxX);
            bool isInVerticalArea = Mathf.Abs(playerY - lizardY) <= verticalDetectionTolerance;
            bool isInDetectionArea = isInHorizontalArea && isInVerticalArea;

            if (isInDetectionArea && !isChasing)
            {
                // 🛑 TAKİP BAŞLAT 🛑
                isChasing = true;
                StopAllCoroutines();
                anim.SetFloat("Speed", chaseSpeed);
                Debug.Log("Player Devriye Alanına Girdi ve Aynı Düzlemde! Takip Başlatıldı.");
            }
            else if (!isInDetectionArea && isChasing)
            {
                // Player alandan çıktıysa VEYA yukarı/aşağı çok uzaklaştıysa devriyeye dön
                isChasing = false;
                Debug.Log("Player Alandan Çıktı Veya Uzaklaştı! Devriyeye Dönülüyor.");
                StartCoroutine(PatrolRoutine());
            }
        }

        // 2. Görseli Yöne Çevirme
        Transform currentTarget = isChasing ? playerTarget : targetPoint;
        if (currentTarget != null)
        {
            Flip(currentTarget.position.x);
        }
    }

    void FixedUpdate()
    {
        // Geri çekilme veya Cooldown sırasında hareket kontrolünü sadece RetreatRoutine yönetir.
        if (isChasing && playerTarget != null && canAttack)
        {
            HandleChaseAndAttack();
        }
    }

    // --- DURUM YÖNETİMİ METOTLARI ---

    void HandleChaseAndAttack()
    {
        // 1. Player'a Yönelme
        Vector2 direction = (playerTarget.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * chaseSpeed, rb.linearVelocity.y);

        // 2. Saldırı Kontrolü
        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= attackRange && canAttack)
        {
            // Player'a ulaştı: Hareketi Durdur ve Saldır
            rb.linearVelocity = Vector2.zero;
            anim.SetTrigger("Attack");
            canAttack = false; // Saldırı kilitlenir

            HitPlayer(); // Player'a hasar verilir

            // 🛑 YENİ: Saldırı bittikten sonra geri çekilme sırasını başlat 🛑
            StopAllCoroutines();
            StartCoroutine(RetreatRoutine());
        }
    }

    // YENİ: Player'ın canını azaltan metot (GameManager entegrasyonu)
    public void HitPlayer()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);

        if (distanceToPlayer <= attackRange + 0.5f)
        {
            if (GameManagerLevel2.instance != null)
            {
                GameManagerLevel2.instance.CanAzalt(attackDamage);
            }
        }
    }

    // YENİ: Saldırı sonrası geri çekilme ve bekleme rutini
    IEnumerator RetreatRoutine()
    {
        // Saldırı Animasyonunun oynaması için bekle (Örn: 0.5 saniye)
        yield return new WaitForSeconds(0.5f);

        anim.SetFloat("Speed", patrolSpeed); // Geri çekilirken yürüme animasyonunu başlat

        // Geri çekilme hedefini belirle: En son devriye atılan noktaya dön.
        Transform retreatPoint = lastTargetPoint;

        Debug.Log("Saldırı bitti. Geri çekilme hedefi: " + retreatPoint.name);

        // Geri çekilme döngüsü
        while (Vector3.Distance(transform.position, retreatPoint.position) > 0.5f)
        {
            Vector2 direction = (retreatPoint.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * patrolSpeed, rb.linearVelocity.y);
            Flip(retreatPoint.position.x); // Geri çekilirken hedefe baksın
            yield return null;
        }

        // Geri çekilme tamamlandı, noktada dur ve Idle moda geç
        rb.linearVelocity = Vector2.zero;
        anim.SetFloat("Speed", 0f);

        Debug.Log("Geri çekilme tamamlandı. Cooldown bekleniyor...");

        // Cooldown süresini bekle
        yield return StartCoroutine(AttackCooldownRoutine());

        // Cooldown bittikten sonra Update döngüsünün takibi tekrar başlatması için hazırız.
        // canAttack tekrar true olduğu için HandleChaseAndAttack() tekrar çalışmaya başlayacak.
    }

    IEnumerator PatrolRoutine()
    {
        anim.SetFloat("Speed", patrolSpeed);

        while (!isChasing)
        {
            // 1. Hedefe Yürüme
            Vector2 direction = (targetPoint.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * patrolSpeed, rb.linearVelocity.y);

            // 2. Hedefe Ulaşma Kontrolü
            if (Vector2.Distance(transform.position, targetPoint.position) < 0.2f)
            {
                rb.linearVelocity = Vector2.zero;
                anim.SetFloat("Speed", 0f); // Idle animasyonunu tetikle

                // 3. Noktayı Değiştirme ve kaydetme
                targetPoint = (targetPoint == pointA) ? pointB : pointA;
                lastTargetPoint = targetPoint; // Geri çekilme noktası güncellendi

                // Yeni hedefe göre hemen dön
                Flip(targetPoint.position.x);

                // 4. Kısa bir bekleme (Idle süresi)
                yield return new WaitForSeconds(1f);

                // 5. Yürüyüşe Yeni Yönde Başlama
                Vector2 newDirection = (targetPoint.position - transform.position).normalized;
                rb.linearVelocity = new Vector2(newDirection.x * patrolSpeed, rb.linearVelocity.y);
                anim.SetFloat("Speed", patrolSpeed);
            }
            yield return null;
        }
    }

    IEnumerator AttackCooldownRoutine()
    {
        // Sadece bekleme süresini yönetir
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    void Flip(float targetX)
    {
        if (targetX < transform.position.x)
        {
            sr.flipX = true; // Sola bak
        }
        else if (targetX > transform.position.x)
        {
            sr.flipX = false; // Sağa bak
        }
    }
}