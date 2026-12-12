using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro; // TextMeshPro bileşenleri için gerekli

public class GameManagerLevel2 : MonoBehaviour
{
    public static GameManagerLevel2 instance;

    [Header("Yıldız Sistemi")]
    public int toplananYildizSayisi = 0;

    [Header("Can Sistemi Ayarları")]
    public int maxCan = 3;
    private int mevcutCan;
    private GameObject player;

    [Header("Can UI Ayarları")]
    public Image[] kalpler;
    public Sprite doluKalpSprite;
    public Sprite bosKalpSprite;

    [Header("Sonuç Paneli Ayarları")]
    public GameObject resultPanel;      // Sahnede oluşturduğun Arka Planlı Panel
    public TextMeshProUGUI resultText;  // Panel içindeki "WIN/GAME OVER" yazısı

    private int totalEnemies = 0;
    private int deadEnemies = 0;
    private bool gameEnded = false;

    void Awake()
    {
        // Singleton Yapısı
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        // Zamanı normale döndür (Önceki oyundan durmuş kalabilir)
        Time.timeScale = 1f;

        // Karakteri bul
        player = GameObject.FindGameObjectWithTag("Player");
        mevcutCan = maxCan;

        // Düşman Sayımı (Boss ve Enemy tag'lerini topluyoruz)
        int normalEnemies = GameObject.FindGameObjectsWithTag("Enemy").Length;
        int bossEnemies = GameObject.FindGameObjectsWithTag("Boss").Length;
        totalEnemies = normalEnemies + bossEnemies;

        deadEnemies = 0;
        gameEnded = false;

        // Paneli başlangıçta gizle
        if (resultPanel != null)
            resultPanel.SetActive(false);

        Debug.Log("Oyun Başladı. Toplam Düşman: " + totalEnemies);
    }

    void Start()
    {
        GuncelleCanUI();
    }

    // --- YILDIZ TOPLAMA ---
    public void YildizTopla()
    {
        toplananYildizSayisi++;
    }

    // --- CAN AZALTMA (Hasar Alma) ---
    public void CanAzalt(int hasarMiktari = 1)
    {
        if (gameEnded) return;

        mevcutCan -= hasarMiktari;
        GuncelleCanUI();

        if (mevcutCan <= 0)
        {
            ShowResult("GAME OVER");
        }
    }

    // --- DÜŞMAN ÖLDÜĞÜNDE ÇAĞRILIR ---
    public void EnemyKilled()
    {
        if (gameEnded) return;

        deadEnemies++;
        Debug.Log("Düşman Öldü: " + deadEnemies + " / " + totalEnemies);

        if (deadEnemies >= totalEnemies)
        {
            ShowResult("WIN");
        }
    }

    // --- SONUÇ EKRANI VE OYUNU DURDURMA ---
    private bool kazandiMi = false;

    // ShowResult fonksiyonunu şu şekilde güncelle:
    private void ShowResult(string message)
    {
        gameEnded = true;

        // Eğer gelen mesaj "WIN" ise kazandiMi değişkenini true yap
        if (message == "WIN")
        {
            kazandiMi = true;
        }
        else
        {
            kazandiMi = false;
        }

        if (resultPanel != null)
        {
            resultPanel.SetActive(true);
            if (resultText != null)
                resultText.text = message;
        }

        Time.timeScale = 0f;
    }

    // --- UI GÜNCELLEME ---
    void GuncelleCanUI()
    {
        for (int i = 0; i < kalpler.Length; i++)
        {
            if (i < mevcutCan)
                kalpler[i].sprite = doluKalpSprite;
            else
                kalpler[i].sprite = bosKalpSprite;

            kalpler[i].enabled = i < maxCan;
        }
    }

    // --- BUTON FONKSİYONU: 1. BÖLÜMDEN BAŞLAT ---
    public void RestartButtonAction()
    {
        Time.timeScale = 1f; // Zamanı normale döndür

        if (kazandiMi)
        {
            // KAZANDIYSA: Tüm oyuna en baştan (Level 1) başla
            // Not: Eğer Level 1 Build Settings'de 0. sıradaysa 0 yaz, 1. sıradaysa 1 yaz.
            SceneManager.LoadScene(1);
        }
        else
        {
            // KAYBETTİYSE: Sadece bulunduğun bölümü tekrar yükle
            Scene mevcutSahne = SceneManager.GetActiveScene();
            SceneManager.LoadScene(mevcutSahne.buildIndex);
        }
    }
}