using UnityEngine;

public class HareketliPlatform : MonoBehaviour
{
    public Transform noktaA; 
    public Transform noktaB; 
    public float hiz = 3f;

    private Rigidbody2D rb;
    private Transform hedefNokta;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        
        hedefNokta = noktaB;
    }

    void FixedUpdate()
    {
        
        Vector2 yeniPozisyon = Vector2.MoveTowards(rb.position, hedefNokta.position, hiz * Time.fixedDeltaTime);
        rb.MovePosition(yeniPozisyon);

        
        if (Vector2.Distance(rb.position, hedefNokta.position) < 0.1f)
        {
            
            if (hedefNokta == noktaA)
            {
                hedefNokta = noktaB; 
            }
            else
            {
                hedefNokta = noktaA; 
            }
        }
    }
}