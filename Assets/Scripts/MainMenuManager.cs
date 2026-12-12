using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    // Bu metot, butona týklandýðýnda çaðrýlacak
    public void StartGame()
    {
        // SceneManager.LoadScene(1) Build Settings'deki 1. indexteki sahneyi (Level2) yükler.
        // Veya sahne ismini kullanabilirsiniz: SceneManager.LoadScene("Level2");

        // Önerilen: Index kullanmak daha güvenlidir.
        int levelIndexToLoad = 1;

        Debug.Log("Oyun Baþlýyor... Seviye " + levelIndexToLoad + " yükleniyor.");
        SceneManager.LoadScene(levelIndexToLoad);
    }

    // Ýsteðe baðlý: Oyundan çýkýþ butonu
    public void QuitGame()
    {
        Debug.Log("Oyundan Çýkýlýyor.");
        Application.Quit();
    }
}