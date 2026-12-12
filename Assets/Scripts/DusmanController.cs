using UnityEngine;

public class DusmanController : MonoBehaviour
{
    public float hareketHizi = 2f;
    public Transform onKontrol;
    public float kontrolMesafesi = 0.1f;
    public LayerMask zeminKatmani;

    
    public float zeminKontrolYaricapi = 0.2f;
    

    private Rigidbody2D rb;
    private bool sagaGidiyor = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(sagaGidiyor ? hareketHizi : -hareketHizi, rb.linearVelocity.y);

        
        RaycastHit2D duvarBilgisi = Physics2D.Raycast(onKontrol.position, transform.right, kontrolMesafesi, zeminKatmani);

        
        bool zeminVarMi = Physics2D.OverlapCircle(onKontrol.position, zeminKontrolYaricapi, zeminKatmani);
        
        if (duvarBilgisi.collider != null || !zeminVarMi)
        {
            YonDegistir();
        }
    }

    void YonDegistir()
    {
        sagaGidiyor = !sagaGidiyor;
        transform.Rotate(0f, 180f, 0f);
    }
}