using UnityEngine;
using UnityEngine.SceneManagement;

// Bu script ana menüdeki "Başla" butonu içindir
public class MainMenu : MonoBehaviour
{
    // Oyuna başla butonuna basıldığında çalışır
    public void StartGame()
    {
        // 1 numaralı sahneyi yükle
        // (Yani asıl oyunun başladığı sahne)
        SceneManager.LoadScene(1);
    }
}
