using UnityEngine;

public class DragonFireball : MonoBehaviour
{
    // Animasyon State'i (State ismini Animator'den kontrol edin)
    private const string FIRE_ANIM_NAME = "FireAttack";

    [Header("Ayarlar")]
    public float speed = 10f; // Hız değeri, DragonAI tarafından kullanılır.
    public int damageAmount = 1;
    [Tooltip("Çarptığında oynatılacak yok olma efekti prefab'ı.")]
    public GameObject impactEffectPrefab;

    private Rigidbody2D rb;
    private Animator anim;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        // Animasyonun başlatılması (Eğer Animator Entry'den otomatik başlatmıyorsa)
        if (anim != null)
        {
            anim.Play(FIRE_ANIM_NAME);
        }
    }

    // --- Yok Etme Mekanizmaları ---

    // 1. Çarpışma sonucu yok etme
    void OnTriggerEnter2D(Collider2D other)
    {
        // Player'a veya Zemine çarparsa yok et
        if (other.CompareTag("Player"))
        {
            // Player'a hasar ver
            if (GameManagerLevel2.instance != null)
            {
                GameManagerLevel2.instance.CanAzalt(damageAmount);
            }

            HandleDestruction();
        }
        else if (other.CompareTag("Zemin") || other.CompareTag("Wall"))
        {
            HandleDestruction();
        }
        // NOT: İhtiyacınıza göre diğer tag'ler buraya eklenebilir.
    }

    // 2. Animasyon olayından çağrılan metot
    // Bu metodun Fireball'ın uçuş animasyonunun son karesine Animation Event olarak eklenmesi gerekir.
    public void DestroyOnAnimationEnd()
    {
        HandleDestruction();
    }

    // Tüm yok etme durumlarını yöneten ana metot
    void HandleDestruction()
    {
        if (rb != null)
        {
            // Merminin hareketini durdur.
            rb.linearVelocity = Vector2.zero;
        }

        // Etki/Patlama Efekti (Opsiyonel)
        if (impactEffectPrefab != null)
        {
            Instantiate(impactEffectPrefab, transform.position, transform.rotation);
        }

        // GameObject'i kesin olarak yok et
        Destroy(gameObject);
    }
}