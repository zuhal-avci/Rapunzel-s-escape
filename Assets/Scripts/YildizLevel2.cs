using Unity.VisualScripting;
using UnityEngine;

public class YildizLevel2 : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            GameManagerLevel2.instance.YildizTopla();


            gameObject.SetActive(false);
        }

    }

}