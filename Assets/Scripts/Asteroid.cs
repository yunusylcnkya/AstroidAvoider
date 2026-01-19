using UnityEngine;

// Bu script bir asteroid (uzay taşı) için yazılmıştır
// Asteroid oyuncuya çarparsa oyuncu zarar görür
public class Asteroid : MonoBehaviour
{
    // Bu fonksiyon asteroid bir şeye DEĞDİĞİNDE çalışır
    private void OnTriggerEnter(Collider other)
    {
        // Asteroide çarpan şeyde PlayerHealth var mı diye bakıyoruz
        // (Yani bu çarpan şey oyuncu mu?)
        PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

        // Eğer çarpan şey oyuncu değilse, hiçbir şey yapma
        if (playerHealth == null) { return; }

        // Eğer oyuncuysa, çarpma işlemini başlat
        // (Can azaltma, oyunu bitirme vb.)
        playerHealth.Crash();
    }

    // Bu fonksiyon asteroid ekranda GÖRÜNMEZ olunca çalışır
    private void OnBecameInvisible()
    {
        // Asteroid ekrandan çıktıysa, yok et
        // Böylece boşuna hafıza kullanmaz
        Destroy(gameObject);
    }
}
