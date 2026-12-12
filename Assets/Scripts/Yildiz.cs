using Unity.VisualScripting;
using UnityEngine;

public class Yildiz : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.instance.YildizTopla();

            
            gameObject.SetActive(false);
        }

    }
    
}