using UnityEngine;
// System.Collections'a gerek yok çünkü Coroutine kullanýlmýyor.

public class PlayerController : MonoBehaviour
{
    // [HEADER("Hýz ve Güç Ayarlarý")]
    public float yurumeHizi = 5f;
    public float kosmaHizi = 8f;
    public float ziplamaGucu = 10f;
    public float ezmeZiplamasi = 8f;

    // [HEADER("Zemin Kontrol Ayarlarý")]
    public Transform zeminKontrolNoktasi;
    public float zeminKontrolYaricapi;
    public LayerMask zeminKatmani;

    [Header("Saldýrý Mermisi Ayarlarý")]
    public GameObject blueShotPrefab; // Mermi Prefab'i buraya sürüklenecek
    public Transform firePoint;       // Merminin çýkýþ noktasý

    [Header("Saldýrý Hýzý Ayarlarý")]
    public float fireRate = 0.2f;     // Cooldown süresi (Saniyede 5 atýþ için)
    private float nextFireTime = 0f;  // Bir sonraki atýþýn ne zaman yapýlabileceði zamaný

    // [HEADER("Özel Deðiþkenler")]
    private Rigidbody2D rb;
    private bool zemindeMi;
    private float yatayHareket;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // 1. SALDIRI KONTROLÜ (SERÝ ATIÞ ve HIZ KISITLAMASI)
        // Fareye basýlýyorsa (basýlý tutulursa) VE cooldown süresi dolmuþsa atýþ yap.
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            HandleAttack();
        }

        // --- HAREKET VE GÖRÜNÜM KONTROLLERÝ ---

        yatayHareket = Input.GetAxis("Horizontal");
        bool kosuyorMu = Input.GetKey(KeyCode.LeftShift);
        float anlikHareketHizi = kosuyorMu ? kosmaHizi : yurumeHizi;

        // Karakterin Hareketi
        rb.linearVelocity = new Vector2(yatayHareket * anlikHareketHizi, rb.linearVelocity.y);

        // Yürüme/Koþma Animasyonu
        if (yatayHareket != 0)
        {
            animator.SetFloat("hiz", kosuyorMu ? 1f : 0.5f);

            // HAREKET YÖNÜNE BAKMA
            if (yatayHareket < 0)
            {
                spriteRenderer.flipX = true; // Sola hareket edince sola bak
            }
            else if (yatayHareket > 0)
            {
                spriteRenderer.flipX = false; // Saða hareket edince saða bak
            }
        }
        else
        {
            animator.SetFloat("hiz", 0f);
        }

        // Zýplama
        if (Input.GetButtonDown("Jump") && zemindeMi)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaGucu);
        }

        // ATIÞ ANINDA FARE YÖNÜNE BAKMA
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (mousePosition.x < transform.position.x)
            {
                spriteRenderer.flipX = true; // Sola dön
            }
            else if (mousePosition.x > transform.position.x)
            {
                spriteRenderer.flipX = false; // Saða dön
            }
        }
    }

    // Saldýrý mantýðýný içeren fonksiyon
    void HandleAttack()
    {
        // Cooldown süresini ayarla
        nextFireTime = Time.time + fireRate;

        // 1. Saldýrý Animasyonunu Tetikle
        animator.SetTrigger("Attack");

        // 2. Mermiyi fýrlat!
        if (blueShotPrefab != null && firePoint != null)
        {
            Vector3 mousePos = Input.mousePosition;
            Vector3 targetWorldPos = Camera.main.ScreenToWorldPoint(mousePos);
            targetWorldPos.z = 0;

            GameObject shot = Instantiate(blueShotPrefab, firePoint.position, Quaternion.identity);

            if (shot.GetComponent<BlueShot>() != null)
            {
                shot.GetComponent<BlueShot>().Fire(targetWorldPos);
            }
        }
    }

    void FixedUpdate()
    {
        // Zemin kontrolü
        zemindeMi = Physics2D.OverlapCircle(zeminKontrolNoktasi.position, zeminKontrolYaricapi, zeminKatmani);
        animator.SetBool("isZeminde", zemindeMi);
    }

    // Çarpýþma ve Tetikleme metodlarý (Ayný kalýr)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            if (collision.contacts[0].normal.y < 0.5f)
            {
                 GameManager.instance.CanAzalt(); 
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("DusmanKafasi"))
        {
            Destroy(other.transform.parent.gameObject);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ezmeZiplamasi);
        }
    }
}