using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Bu script oyun bittiğinde ne olacağını kontrol eder
// Game Over ekranı, skor, yeniden başlama ve reklamlardan devam etme burada
public class GameOverHandler : MonoBehaviour
{
    // Oyuncu objesi
    [SerializeField] private GameObject player;

    // Reklam izleyerek devam et butonu
    [SerializeField] private Button continueButton;

    // Game Over ekranındaki yazı (puan yazısı)
    [SerializeField] private TMP_Text gameOverText;

    // Skoru tutan sistem
    [SerializeField] private ScoreSystem scoreSystem;

    // Game Over ekranının tamamı
    [SerializeField] private GameObject gameOverDisplay;

    // Asteroidleri oluşturan sistem
    [SerializeField] private AsteroidSpawner asteroidSpawner;

    // Oyun bittiğinde çağrılır
    public void EndGame()
    {
        // Artık yeni asteroid gelmesin
        asteroidSpawner.enabled = false;

        // Skoru durdur ve son skoru al
        int finalScore = scoreSystem.EndTimer();

        // Ekrana skor yaz
        gameOverText.text = $"Your Score: {finalScore}";

        // Game Over ekranını göster
        gameOverDisplay.gameObject.SetActive(true);
    }

    // Tekrar oynamak için çağrılır
    public void PlayAgain()
    {
        // Oyunu baştan başlat (1 numaralı sahne)
        SceneManager.LoadScene(1);
    }

    // Reklam izleyerek devam et butonuna basıldığında
    public void ContinueButton()
    {
        // Reklamı göster
        AdManager.Instance.ShowAd(this);

        // Butona tekrar basılmasını engelle
        continueButton.interactable = false;
    }

    // Ana menüye dönmek için
    public void ReturnToMenu()
    {
        // Menü sahnesini yükle (0 numaralı sahne)
        SceneManager.LoadScene(0);
    }

    // Reklam bittikten sonra oyun devam etsin diye çağrılır
    public void ContinueGame()
    {
        // Skoru tekrar saymaya başla
        scoreSystem.StartTimer();

        // Oyuncuyu ortaya geri koy
        player.transform.position = Vector3.zero;

        // Oyuncuyu tekrar aktif yap
        player.SetActive(true);

        // Oyuncunun hareketini sıfırla
        player.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;

        // Asteroidler tekrar gelsin
        asteroidSpawner.enabled = true;

        // Game Over ekranını kapat
        gameOverDisplay.gameObject.SetActive(false);
    }
}
