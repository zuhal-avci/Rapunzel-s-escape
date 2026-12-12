using UnityEngine;

public class EnemyShot : MonoBehaviour
{
    [Header("Mermi Ayarları")]
    public float speed = 10f; // Işının ne kadar hızlı yol kat edeceği
    public float lifetime = 5f; // Işının ne kadar süre sonra yok olacağı
    public int damage = 1; // Oyuncuya vereceği hasar miktarı

    // Bileşenler
    private Rigidbody2D rb;
    private Animator animator;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Belirlenen süre sonunda otomatik yok et.
        Destroy(gameObject, lifetime);
    }

    void Start()
    {
        // 7 karelik animasyonunuz, Animator'un varsayılan (Default) state'i olmalıdır.
        // Bu durumda animasyon, nesne oluşturulur oluşturulmaz otomatik oynayacaktır.
        // Eğer özel bir trigger veya Play komutu gerekiyorsa buraya eklenir.
    }

    // Düşman AI'ı tarafından çağrılacak fırlatma fonksiyonu
    public void Fire(Vector2 direction)
    {
        if (rb == null) return;

        Vector2 normalizedDirection = direction.normalized;

        // HAREKET (Işının yol katetmesini sağlayan kısım)
        // Işın bu hızla hedefe doğru sürekli ilerleyecektir.
        rb.linearVelocity = normalizedDirection * speed;

        // GÖRSEL YÖN
        // Işının sprite'ını hareket yönüne doğru döndür
        float angle = Mathf.Atan2(normalizedDirection.y, normalizedDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Çarptığımız objenin GameObject'ini al
        GameObject other = collision.gameObject;

        // Kendi düşmanına çarpmayı engelle
        if (other.CompareTag("Enemy"))
        {
            return;
        }

        // 1. Oyuncuya Çarpma Kontrolü
        if (other.CompareTag("Player"))
        {
            // GameManagerLevel2'nin varlığını kontrol et ve CanAzalt metodunu çağır
            if (GameManagerLevel2.instance != null)
            {
                // Varsayılan 1 hasar miktarı gönderilir.
                GameManagerLevel2.instance.CanAzalt(damage);
            }

            // Oyuncuya çarptığında ışını YOK ET
            Destroy(gameObject);
            return; // Metodu sonlandır
        }
    }
}