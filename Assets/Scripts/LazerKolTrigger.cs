using UnityEngine;
using System.Collections;

public class LazerKolTrigger : MonoBehaviour
{
    [Header("Görsel Ayarlar")]
    [Tooltip("LazerKol'un baþlangýç resmi")]
    public Sprite startSprite;
    [Tooltip("LazerKol'un bitiþ resmi")]
    public Sprite endSprite;
    [Tooltip("Sprite'lar arasý geçiþ süresi (saniye)")]
    public float transitionDuration = 0.5f;

    [Header("Mekanik Ayarlar")]
    [Tooltip("Aktivasyon için gereken temas süresi (saniye)")]
    public float activationTime = 0.05f;

    [Header("Hedef Kontrolü")]
    // YENÝ: Kapatýlacak ýþýn objesini Inspector'dan buraya sürükleyin.
    [Tooltip("LazerKol aktive edildiðinde devre dýþý býrakýlacak GameObject.")]
    public GameObject TargetObjectToDisable;

    // Özel Deðiþkenler
    private SpriteRenderer spriteRenderer;
    private float currentContactTime = 0f;
    private bool isActivated = false;
    private Coroutine transitionCoroutine;
    private bool isTransitioning = false;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer bileþeni gerekli!");
            enabled = false;
        }

        if (startSprite != null)
        {
            spriteRenderer.sprite = startSprite;
        }
    }

    // Player'ýn çarpýþtýðý sürece çalýþýr (Is Trigger KAPALI olduðunda)
    private void OnCollisionStay2D(Collision2D collision)
    {
        // Temas eden cisim "Player" tag'ine sahipse ve henüz aktive olmadýysa
        if (collision.gameObject.CompareTag("Player") && !isActivated)
        {
            currentContactTime += Time.deltaTime;

            // Temas süresi aktivasyon süresini geçtiyse
            if (currentContactTime >= activationTime)
            {
                isActivated = true;
                Debug.Log("LazerKol aktive edildi! Bitiþ resmine geçiliyor ve hedef kapatýlýyor.");

                // Geçiþi baþlat (Birden fazla kez baþlatýlmasýný engelle)
                if (!isTransitioning)
                {
                    transitionCoroutine = StartCoroutine(TransitionSprite());
                }
            }
        }
    }

    // Player çarpýþmadan ayrýldýðýnda çalýþýr
    private void OnCollisionExit2D(Collision2D collision)
    {
        // Eðer Player ayrýlýyorsa ve aktive olmadýysa, süreyi sýfýrla
        if (collision.gameObject.CompareTag("Player") && !isActivated)
        {
            currentContactTime = 0f;
            Debug.Log("Player LazerKol'dan ayrýldý. Temas süresi sýfýrlandý.");
        }
    }

    // Sprite'lar arasý gecikmeli geçiþi ve obje kapatmayý saðlayan Coroutine
    IEnumerator TransitionSprite()
    {
        isTransitioning = true;

        // 1. Sprite Deðiþimi için Gecikme
        yield return new WaitForSeconds(transitionDuration);

        // 2. Sprite'ý Bitiþ Resmine Ayarla
        if (spriteRenderer != null && endSprite != null)
        {
            spriteRenderer.sprite = endSprite;
            Debug.Log("LazerKol bitiþ resmine geçti.");
        }

        // 3. Hedef Objeyi Kapat (Ýstenen Ek Ýþlev)
        if (TargetObjectToDisable != null)
        {
            TargetObjectToDisable.SetActive(false);
            Debug.Log(TargetObjectToDisable.name + " objesi devre dýþý býrakýldý (KAPATILDI).");
        }

        isTransitioning = false;
    }
}