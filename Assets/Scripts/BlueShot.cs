using UnityEngine;

public class BlueShot : MonoBehaviour
{
    [Header("Mermi Ayarları")]
    public float speed = 15f;
    public float lifetime = 15f;
    public int damage = 1;

    private Rigidbody2D rb;
    private bool isFired = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        // Işın çok uzağa giderse hafızayı yormamak için otomatik yok etme süresi
        Destroy(gameObject, lifetime);
    }

    // PlayerController tarafından çağrılacak fırlatma fonksiyonu
    public void Fire(Vector3 targetPosition)
    {
        if (rb == null) return;

        isFired = true;

        // 1. Yön Vektörünü Hesapla
        Vector2 direction = (targetPosition - transform.position).normalized;

        // 2. Hareketi Başlat
        rb.linearVelocity = direction * speed;

        // 3. Merminin hedefe doğru dönmesini sağla
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Işının kendi atıcısıyla (Player) çarpışmasını göz ardı et
        if (other.CompareTag("Player"))
        {
            return;
        }

        // 1. DÜŞMANA ÇARPMA KONTROLÜ (Tag: "Enemy")
        // Düşmanın ana gövdesine çarptıysa:
        if (other.CompareTag("Enemy"))
        {
            // 🛑 DÜŞMANI YOK ET 🛑
            Destroy(other.gameObject);

            Debug.Log("Mavi ışın 'Enemy' tag'li objeye çarptı ve düşman yok edildi.");

            // ⭐ GameManager’a haber ver ⭐
            if (GameManagerLevel2.instance != null)
                GameManagerLevel2.instance.EnemyKilled();

            Destroy(gameObject); // Işını da yok et
            return;
        }


        if (other.CompareTag("Boss"))
        {
            BossHealth bossHealth = other.GetComponent<BossHealth>();

            if (bossHealth != null)
            {
                // Boss'tan sadece küçük bir miktar can azalt
                bossHealth.TakeDamage();

                // Işın/mermi ise kendini yok et
                // Destroy(gameObject); 
            }
        }

      

        // 3. Diğer Her Şeye Çarpma Kontrolü (Duvarlar, Zemin vb.)
        Destroy(gameObject);
    }
}