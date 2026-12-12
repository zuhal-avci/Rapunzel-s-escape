using UnityEngine;
using System.Collections;

public class DragonAI : MonoBehaviour
{
    // --- EDİTÖR AYARLARI ---
    [Header("Hız ve Mesafe Ayarları")]
    public float chaseSpeed = 8f;
    [Tooltip("Dragon'un Player'dan uzakta kalmak istediği ideal mesafe (Örn: 5 metre).")]
    public float engagementDistance = 5f;
    [Tooltip("Saldırı yapmadan önce Dragon'un bekleyeceği süre.")]
    public float attackCooldown = 1f;

    [Header("Duvar ve Zemin Ayarları")]
    public LayerMask groundLayer;
    public Transform wallCheck;
    public float wallCheckDistance = 0.5f;
    public float hurtWaitTime = 0.5f;

    [Header("Algılama ve Tolerans")]
    [Tooltip("Dragon'un durma ve saldırma kararını alırken kullanacağı mesafe hassasiyeti.")]
    public float stopTolerance = 0.5f;
    public float verticalDetectionTolerance = 5.0f;

    [Header("Bileşenler")]
    public GameObject fireProjectilePrefab;

    // FirePoint'i döndüren ana pivot obje (Dragon'un merkezinde olmalı)
    public Transform firePointPivot;

    // Merminin fırlatıldığı ağız ucu konumu (Pivot'un alt objesi olmalı)
    public Transform firePoint;

    // --- ÖZEL DEĞİŞKENLER ---
    private Rigidbody2D rb;
    private Animator anim;
    private SpriteRenderer sr;
    private Transform playerTarget;

    private bool canAttack = true;
    private bool isDead = false;
    private bool isReactingToWall = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTarget = playerObj.transform;
        }
    }

    void Update()
    {
        if (isDead) return;

        // Duvara tepki veriyorsa tüm hareket mantığını atla
        if (isReactingToWall) return;

        if (playerTarget != null)
        {
            // Daima Player'a dönük ol (FirePoint'i de döndüren yeni Flip metodu)
            Flip(playerTarget.position.x);
        }

        // Yürüme Animasyonu Kontrolü (rb.velocity kullanılır)
        anim.SetFloat("Speed", rb.linearVelocity.magnitude);
    }

    void FixedUpdate()
    {
        if (isDead || isReactingToWall || playerTarget == null) return;

        // Duvar Kontrolü ve Tepkisi
        if (CheckForWallCollision())
        {
            StartCoroutine(HandleWallCollision());
            return;
        }

        // Ana Takip, Durma ve Saldırı Mantığı
        HandleEngagement();
    }

    // --- ANA OYUN MEKANİKLERİ ---

    void HandleEngagement()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, playerTarget.position);
        float directionX = (playerTarget.position.x > transform.position.x) ? 1f : -1f;

        // Dikey menzil kontrolü
        bool isInVerticalArea = Mathf.Abs(playerTarget.position.y - transform.position.y) <= verticalDetectionTolerance;

        if (!isInVerticalArea)
        {
            // Player dikey olarak çok uzakta, hareket etme
            rb.linearVelocity = Vector2.zero;
            return;
        }

        // 1. SALDIRI VE BEKLEME DURUMU
        if (canAttack && distanceToPlayer <= engagementDistance + stopTolerance)
        {
            rb.linearVelocity = Vector2.zero; // Dur
            canAttack = false;

            anim.SetTrigger("Attack");

            StopAllCoroutines();
            StartCoroutine(AttackCooldownRoutine());
        }
        // 2. İDEAL MESAFEYİ KORUYAN DURUM
        else if (distanceToPlayer <= engagementDistance)
        {
            rb.linearVelocity = Vector2.zero; // Dur ve sadece bekle
        }
        // 3. TAKİP DURUMU
        else
        {
            // Player'a doğru takip et
            rb.linearVelocity = new Vector2(directionX * chaseSpeed, rb.linearVelocity.y);
        }
    }

    bool CheckForWallCollision()
    {
        // flipX durumu ile çarpışma yönünü doğru hesapla
        Vector2 direction = sr.flipX ? Vector2.left : Vector2.right;
        RaycastHit2D hit = Physics2D.Raycast(wallCheck.position, direction, wallCheckDistance, groundLayer);
        return hit.collider != null;
    }

    IEnumerator HandleWallCollision()
    {
        isReactingToWall = true;
        rb.linearVelocity = Vector2.zero;

        anim.SetTrigger("Hurt");
        yield return new WaitForSeconds(hurtWaitTime);

        // Duvara çarpınca basitçe yön değiştir (Flip metodu otomatik olarak FirePoint'i düzeltir)
        sr.flipX = !sr.flipX;

        isReactingToWall = false;
    }

    // 💥 ANIMATION EVENT METODU (Attack animasyonu tarafından çağrılır)
    public void TriggerFireballLaunch()
    {
        if (fireProjectilePrefab != null && firePoint != null && playerTarget != null)
        {
            // Ateş topunu fırlat
            GameObject fireball = Instantiate(fireProjectilePrefab, firePoint.position, Quaternion.identity);

            // Player'ın mevcut pozisyonuna nişan al
            Vector3 direction = (playerTarget.position - firePoint.position).normalized;

            Rigidbody2D fireballRb = fireball.GetComponent<Rigidbody2D>();
            DragonFireball fireballScript = fireball.GetComponent<DragonFireball>();

            if (fireballRb != null && fireballScript != null)
            {
                // Hızı uygula
                fireballRb.linearVelocity = direction * fireballScript.speed;

                // Rotasyonu hareket yönüne doğru ayarla (mermi animasyonunun havada çalışması için)
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                fireball.transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
            }
        }
    }

    // --- COROUTINE'LER ---

    IEnumerator AttackCooldownRoutine()
    {
        // 1. Saldırı Animasyonunun Oynanması İçin Bekle (Kısa bekleme)
        yield return new WaitForSeconds(0.8f);

        // 2. Cooldown Süresini Bekle
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true; // Saldırıya tekrar hazır ol
    }

    // YENİLENMİŞ FLIP METODU: Hem SpriteRenderer'ı hem de FirePoint'i döndürür
    void Flip(float targetX)
    {
        // Hedefin pozisyonuna göre hangi yöne bakılması gerektiğini belirle
        bool shouldBeFacingRight = (targetX > transform.position.x);

        // 1. SpriteRenderer'ı döndürme (Görseli çevirme)
        sr.flipX = !shouldBeFacingRight;

        // 2. Fire Point Pivot'unu döndürme
        if (firePointPivot != null)
        {
            // Pivotun X skalasını, SpriteRenderer'ın flipX durumuna göre ayarla.
            // Eğer Dragon flipX=true (sola bakıyor) ise, pivotun X skalası -1 olmalı.
            float pivotScaleX = sr.flipX ? -1f : 1f;

            // Eğer pivotun y ve z skalaları 1 değilse, abs kullanmak daha güvenli olabilir.
            // firePointPivot.localScale = new Vector3(pivotScaleX * Mathf.Abs(firePointPivot.localScale.x), firePointPivot.localScale.y, firePointPivot.localScale.z);

            // Basitlik için varsayılan 1 kullanılıyor:
            firePointPivot.localScale = new Vector3(pivotScaleX, 1f, 1f);
        }
    }

    // --- CAN/ÖLÜM METOTLARI (BossHealth.cs tarafından çağrılmalı) ---

    public void TakeHit()
    {
        if (isDead || isReactingToWall) return;
        anim.SetTrigger("Hurt");
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;
        StopAllCoroutines();
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        anim.SetTrigger("Death");
        GetComponent<Collider2D>().enabled = false;
        enabled = false;

    }
}