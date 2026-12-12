using System.Collections;
using UnityEngine;

public class WorldButton : MonoBehaviour
{
    [Header("Görsel Ayarlar")]
    public Sprite normalSprite;
    public Sprite pressedSprite;

    [Header("Collider Ayarlarý")]
    public float normalColliderRadius = 0.5f;
    public Vector2 normalColliderOffset;
    public float pressedColliderRadius = 0.25f;
    public Vector2 pressedColliderOffset;

    [Header("Etkileþim Ayarlarý")]
    public GameObject targetDoor;

    [Header("Parmaklýk Hareketi Ayarlarý")]
    public GameObject parmaklikImage;
    public float openSpeed = 2f;
    public float maxOpenDistance = 5f;

    private int pressCount = 0;
    private SpriteRenderer sr;
    private CircleCollider2D circleCollider;

    private Coroutine releaseCoroutine;
    private Coroutine moveCoroutine;
    private bool isPressed = false;

    private Vector3 initialParmaklikPosition;

    private const float MIN_HORIZONTAL_NORMAL = 0.9f;
    private const float RELEASE_DELAY = 0.1f;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        circleCollider = GetComponent<CircleCollider2D>();

        sr.sprite = normalSprite;
        UpdateCollider(normalColliderRadius, normalColliderOffset);

        if (parmaklikImage != null)
        {
            initialParmaklikPosition = parmaklikImage.transform.position;
        }

        if (sr == null || circleCollider == null)
        {
            Debug.LogError("WorldButton: SpriteRenderer veya CircleCollider2D bileþeni eksik!");
        }
    }

    void UpdateCollider(float radius, Vector2 offset)
    {
        if (circleCollider != null)
        {
            circleCollider.radius = radius;
            circleCollider.offset = offset;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.contacts.Length > 0)
        {
            float normalX = collision.contacts[0].normal.x;

            if (Mathf.Abs(normalX) >= MIN_HORIZONTAL_NORMAL)
            {
                pressCount++;

                if (pressCount == 1 && !isPressed)
                {
                    if (releaseCoroutine != null)
                    {
                        StopCoroutine(releaseCoroutine);
                        releaseCoroutine = null;
                    }

                    isPressed = true;
                    sr.sprite = pressedSprite;
                    UpdateCollider(pressedColliderRadius, pressedColliderOffset);

                    Debug.Log("Düðme basýldý. Parmaklýk açýlýyor...");

                    // EÐER düðmeye basýlýrsa: Önceki hareketi durdur ve YUKARI hareket et
                    if (parmaklikImage != null)
                    {
                        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
                        moveCoroutine = StartCoroutine(MoveParmaklik(maxOpenDistance, openSpeed));
                    }
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        pressCount = Mathf.Max(0, pressCount - 1);

        if (pressCount == 0 && isPressed)
        {
            if (releaseCoroutine == null)
            {
                releaseCoroutine = StartCoroutine(ReleaseButtonAfterDelay(RELEASE_DELAY));
            }
        }
    }

    IEnumerator ReleaseButtonAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (pressCount == 0)
        {
            isPressed = false;
            sr.sprite = normalSprite;
            UpdateCollider(normalColliderRadius, normalColliderOffset);

            Debug.Log("Düðme serbest kaldý. Parmaklýk geri iniyor...");

            // EÐER düðme býrakýlýrsa: Önceki hareketi durdur ve AÞAÐI (0 konumuna) hareket et
            if (parmaklikImage != null)
            {
                if (moveCoroutine != null) StopCoroutine(moveCoroutine);
                moveCoroutine = StartCoroutine(MoveParmaklik(0f, openSpeed));
            }
        }
        releaseCoroutine = null;
    }

    IEnumerator MoveParmaklik(float targetYOffset, float speed)
    {
        // Hedef Pozisyon: Baþlangýç Pozisyonu + (Yukarý Yön * Mesafe)
        Vector3 targetPosition = initialParmaklikPosition + Vector3.up * targetYOffset;

        // Hedefe ulaþana kadar döngü çalýþýr
        while (Vector3.Distance(parmaklikImage.transform.position, targetPosition) > 0.01f)
        {
            parmaklikImage.transform.position = Vector3.MoveTowards(
                parmaklikImage.transform.position,
                targetPosition,
                speed * Time.deltaTime
            );

            yield return null;
        }

        // Tam konuma sabitle
        parmaklikImage.transform.position = targetPosition;
        moveCoroutine = null;
    }
}