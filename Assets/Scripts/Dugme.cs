using UnityEngine;

public class Dugme : MonoBehaviour
{
    public GameObject kapatilacakObje; 
    public Sprite basiliHalSprite; 

    private bool kullanildi = false;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player") && !kullanildi)
        {
            kullanildi = true;

            
            kapatilacakObje.SetActive(false);

            
            if (basiliHalSprite != null)
            {
                spriteRenderer.sprite = basiliHalSprite;
            }
        }
    }
}