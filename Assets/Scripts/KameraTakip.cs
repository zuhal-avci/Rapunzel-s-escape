using UnityEngine;

public class KameraTakip : MonoBehaviour
{
    public Transform takipEdilecekObje; 
    public float yumusaklik = 0.125f; 
    public Vector3 mesafe; 

    
    void LateUpdate()
    {
        
        Vector3 istenenPozisyon = takipEdilecekObje.position + mesafe;

        
        Vector3 yumusatilmisPozisyon = Vector3.Lerp(transform.position, istenenPozisyon, yumusaklik);

        
        transform.position = yumusatilmisPozisyon;
    }
}