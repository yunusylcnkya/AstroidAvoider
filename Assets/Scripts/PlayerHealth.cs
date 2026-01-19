using UnityEngine;

// Bu script oyuncunun canını / durumunu kontrol eder
public class PlayerHealth : MonoBehaviour
{
    // Oyun bitince ne olacağını yöneten script
    [SerializeField] private GameOverHandler gameOverHandler;

    // Oyuncu bir şeye çarptığında çağrılır
    public void Crash()
    {
        // Oyunun bittiğini söyle
        gameOverHandler.EndGame();

        // Oyuncuyu görünmez ve pasif yap
        // (Yani sahneden silinmiş gibi olur)
        gameObject.SetActive(false);
    }
}
