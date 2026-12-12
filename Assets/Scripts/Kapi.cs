using UnityEngine;
using UnityEngine.SceneManagement;

public class Kapi : MonoBehaviour
{
    public int gerekenYildizSayisi = 6;
    public Sprite acikKapiSprite;

    private SpriteRenderer spriteRenderer;
    private bool kapiAcik = false;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !kapiAcik)
        {
            if (GameManagerLevel2.instance.toplananYildizSayisi >= gerekenYildizSayisi)
            {
                Debug.Log("Kapı Açıldı!");
                kapiAcik = true;

                if (acikKapiSprite != null)
                    spriteRenderer.sprite = acikKapiSprite;

                GetComponent<Collider2D>().enabled = false;

                // ⭐ SEVİYE GEÇİŞİ ⭐
                SonrakiSeviyeyeGec();
            }
            else
            {
                Debug.Log(
                    "Kapıyı açmak için yeterli yıldızın yok! " +
                    GameManagerLevel2.instance.toplananYildizSayisi + "/" + gerekenYildizSayisi
                );
            }
        }
    }

    void SonrakiSeviyeyeGec()
    {
        string aktifSahne = SceneManager.GetActiveScene().name;

        if (aktifSahne == "Seviye_Kule")
            SceneManager.LoadScene("Level_02");

        else if (aktifSahne == "Level_02")
            SceneManager.LoadScene("BolumSonu");

        else if (aktifSahne == "BolumSonu")
            Debug.Log("Tüm bölümler tamamlandı!");
    }
}
