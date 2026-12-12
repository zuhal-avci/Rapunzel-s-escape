using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Yıldız Sistemi")]
    public int toplananYildizSayisi = 0;
    private List<GameObject> yildizlarListesi = new List<GameObject>();

    
    [Header("Can Sistemi")]
    public int maxCan = 3; 
    private int mevcutCan; 
    public Transform baslangicNoktasi; 
    private GameObject player; 

    [Header("Can UI (Arayüz) Ayarları")]
    public Image[] kalpler; 
    public Sprite doluKalpSprite; 
    public Sprite bosKalpSprite; 
    

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        
        GameObject[] yildizlarDizisi = GameObject.FindGameObjectsWithTag("Yildiz");
        yildizlarListesi.AddRange(yildizlarDizisi);
        Debug.Log("GameManager uyanırken " + yildizlarListesi.Count + " adet yıldız buldu.");

        
        mevcutCan = maxCan; 
        player = GameObject.FindGameObjectWithTag("Player"); 
    }

    
    void Start()
    {
     
        GuncelleCanUI();
    }

    public void YildizTopla()
    {
        toplananYildizSayisi++;
        Debug.Log("Yıldız Toplandı! Toplam: " + toplananYildizSayisi);
    }

   
    public void CanAzalt()
    {
        mevcutCan--; 
        GuncelleCanUI(); 

        if (mevcutCan <= 0)
        {
            
            Debug.Log("Can Bitti! Seviye yeniden başlatılıyor.");
            ResetleSeviye();
        }
        
    }

  
    void PlayerRespawn()
    {
        if (player != null && baslangicNoktasi != null)
        {
            
            player.transform.position = baslangicNoktasi.position;
            
            player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        }
    }

    
    void GuncelleCanUI()
    {
        for (int i = 0; i < kalpler.Length; i++)
        {
            if (i < mevcutCan)
            {
                kalpler[i].sprite = doluKalpSprite;
            }
            else
            {
                kalpler[i].sprite = bosKalpSprite;
            }

            
            kalpler[i].SetNativeSize();
           
        }
    }


    public void ResetleSeviye()
    {
        Debug.Log("Can Bitti! Sahne yeniden başlatılıyor...");

        
        Scene mevcutSahne = SceneManager.GetActiveScene();

        
        SceneManager.LoadScene(mevcutSahne.buildIndex);
    }

}