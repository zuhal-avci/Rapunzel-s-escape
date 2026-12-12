using UnityEngine;

public class PlayerController2 : MonoBehaviour
{
    // [HEADER("H�z ve G�� Ayarlar�")]
    public float yurumeHizi = 5f;
    public float kosmaHizi = 8f;
    public float ziplamaGucu = 10f;
    public float ezmeZiplamasi = 8f;

    // [HEADER("Zemin Kontrol Ayarlar�")]
    public Transform zeminKontrolNoktasi;
    public float zeminKontrolYaricapi;
    public LayerMask zeminKatmani;

    [Header("Sald�r� Mermisi Ayarlar�")]
    public GameObject blueShotPrefab; // Mermi Prefab'i buraya s�r�klenecek
    public Transform firePoint;       // Merminin ��k�� noktas�

    [Header("Sald�r� H�z� Ayarlar�")]
    public float fireRate = 0.2f;     // Cooldown s�resi (Saniyede 5 at�� i�in)
    private float nextFireTime = 0f;  // Bir sonraki at���n ne zaman yap�labilece�i zaman�

    // [HEADER("Canlanma Ayarlar�")]
    [Header("Canlanma Ayarlar�")]
    public Transform respawnPoint; // RespawnPoint objesi buraya s�r�klenecek

    // [HEADER("�zel De�i�kenler")]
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

        // G�venlik: RespawnPoint atanmam��sa, ba�lang�� pozisyonunu kullan
        if (respawnPoint == null)
        {
            GameObject startPoint = new GameObject("InitialRespawnPoint2");
            startPoint.transform.position = transform.position;
            respawnPoint = startPoint.transform;
            Debug.LogWarning("RespawnPoint atanmam��. Oyuncunun ba�lang�� pozisyonu kullan�ld�.");
        }
    }

    void Update()
    {
        // 1. SALDIRI KONTROL� (SER� ATI�)
        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            HandleAttack();
        }

        // --- HAREKET VE G�R�N�M KONTROLLER� ---

        yatayHareket = Input.GetAxis("Horizontal");
        bool kosuyorMu = Input.GetKey(KeyCode.LeftShift);
        float anlikHareketHizi = kosuyorMu ? kosmaHizi : yurumeHizi;

        // Karakterin Hareketi
        rb.linearVelocity = new Vector2(yatayHareket * anlikHareketHizi, rb.linearVelocity.y);

        // Y�r�me/Ko�ma Animasyonu ve HAREKET Y�N�NE BAKMA
        if (yatayHareket != 0)
        {
            animator.SetFloat("hiz", kosuyorMu ? 1f : 0.5f);

            if (yatayHareket < 0)
            {
                spriteRenderer.flipX = true;
            }
            else if (yatayHareket > 0)
            {
                spriteRenderer.flipX = false;
            }
        }
        else
        {
            animator.SetFloat("hiz", 0f);
        }

        // Z�plama
        if (Input.GetButtonDown("Jump") && zemindeMi)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ziplamaGucu);
        }

        // ATI� ANINDA FARE Y�N�NE BAKMA
        if (Input.GetMouseButton(0))
        {
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (mousePosition.x < transform.position.x)
            {
                spriteRenderer.flipX = true;
            }
            else if (mousePosition.x > transform.position.x)
            {
                spriteRenderer.flipX = false;
            }
        }
    }

    // I��n Atma Fonksiyonu
    void HandleAttack()
    {
        // Cooldown s�resini ayarla
        nextFireTime = Time.time + fireRate;

        // 1. Sald�r� Animasyonunu Tetikle
        animator.SetTrigger("Attack");

        // 2. Mermiyi f�rlat!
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
        zemindeMi = Physics2D.OverlapCircle(zeminKontrolNoktasi.position, zeminKontrolYaricapi, zeminKatmani);
        animator.SetBool("isZeminde", zemindeMi);
    }

    // Respawn Fonksiyonu
    private void Respawn()
    {
        // Oyuncunun pozisyonunu ba�lang�� noktas�na ta��
        transform.position = respawnPoint.position;

        // Oyuncunun hareketini ve h�z�n� s�f�rla
        rb.linearVelocity = Vector2.zero;
    }

    // �arp��ma ve Tetikleme metodlar�
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            // Yandan/Alttan �arp��ma hasar�
            if (collision.contacts[0].normal.y < 0.9f)
            {
                // GameManager.instance.CanAzalt(); // Can azaltma kodu
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. ZEH�RL� SUYA �ARPMA KONTROL�
        if (other.CompareTag("zehirliSu"))
        {
            Debug.Log("Zehirli suya de�di! Geri d�n�l�yor.");
            Respawn();
            return;
        }

        // 2. Di�er Trigger Kontrolleri
        if (other.CompareTag("DusmanKafasi"))
        {
            Destroy(other.transform.parent.gameObject);
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, ezmeZiplamasi);
        }
    }
}