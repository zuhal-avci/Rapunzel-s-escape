using UnityEngine;

public class KirilganPlatform : MonoBehaviour
{
    public float catlamaSuresi = 1.5f;
    public float yokOlmaSuresi = 1f;  
    public Sprite catlakSprite; 

    private SpriteRenderer spriteRenderer;
    private float uzerindekiSure = 0f; 
    private bool catladi = false;      
    private bool oyuncuUzerinde = false; 

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        
        if (oyuncuUzerinde)
        {
            
            uzerindekiSure += Time.deltaTime;

            
            if (!catladi && uzerindekiSure >= catlamaSuresi)
            {
                Catlat();
            }
            
            else if (catladi && uzerindekiSure >= yokOlmaSuresi)
            {
                Destroy(gameObject);
            }
        }
    }

    
    void Catlat()
    {
        catladi = true; 
        uzerindekiSure = 0f; 

        if (catlakSprite != null)
        {
            spriteRenderer.sprite = catlakSprite;
        }
    }

    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && collision.transform.position.y > transform.position.y)
        {
            oyuncuUzerinde = true; 
        }
    }

    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            oyuncuUzerinde = false; 
            uzerindekiSure = 0f;   
        }
    }
}