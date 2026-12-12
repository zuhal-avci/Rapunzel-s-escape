using UnityEngine;

public class LazerTuzagi : MonoBehaviour
{
    public Transform baslangicNoktasi;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
           
            GameManager.instance.ResetleSeviye();

            
            other.transform.position = baslangicNoktasi.position;
        }
    }
}