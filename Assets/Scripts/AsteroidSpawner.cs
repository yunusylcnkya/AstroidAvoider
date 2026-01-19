using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Bu script ekrana sürekli asteroid (uzay taşı) fırlatır
public class AsteroidSpawner : MonoBehaviour
{
    // Oluşturulabilecek asteroid türleri
    [SerializeField] private GameObject[] asteroidPrefabs;

    // İki asteroid arasında kaç saniye geçeceği
    [SerializeField] private float secondsBetweenAsteroids = 1.5f;

    // Asteroidlerin hız aralığı (yavaş - hızlı)
    [SerializeField] private Vector2 forceRange;

    // Ana kamera (ekranın kendisi gibi düşün)
    private Camera mainCamera;

    // Zaman sayacı
    private float timer;

    // Oyun başlarken çalışır
    void Start()
    {
        // Sahnedeki ana kamerayı bul
        mainCamera = Camera.main;
    }

    // Her karede (frame) çalışır
    void Update()
    {
        // Zamanı geriye doğru say
        timer -= Time.deltaTime;

        // Eğer süre bittiyse
        if (timer <= 0)
        {
            // Yeni bir asteroid oluştur
            SpawnAsteroid();

            // Zamanı tekrar ayarla
            timer += secondsBetweenAsteroids;
        }
    }

    // Asteroid oluşturan fonksiyon
    private void SpawnAsteroid()
    {
        // Asteroid ekranın hangi kenarından çıkacak?
        // 0 = sol, 1 = sağ, 2 = alt, 3 = üst
        int side = Random.Range(0, 4);

        // Asteroidin çıkacağı nokta
        Vector2 spawnPoint = Vector2.zero;

        // Asteroidin gideceği yön
        Vector2 direction = Vector2.zero;

        // Rastgele seçilen kenara göre ayarlamalar
        switch (side)
        {
            case 0:
                // Sol taraftan çık
                spawnPoint.x = 0;
                spawnPoint.y = Random.value;
                direction = new Vector2(1f, Random.Range(-1f, 1f));
                break;

            case 1:
                // Sağ taraftan çık
                spawnPoint.x = 1;
                spawnPoint.y = Random.value;
                direction = new Vector2(-1f, Random.Range(-1f, 1f));
                break;

            case 2:
                // Alt taraftan çık
                spawnPoint.x = Random.value;
                spawnPoint.y = 0;
                direction = new Vector2(Random.Range(-1f, 1f), 1f);
                break;

            case 3:
                // Üst taraftan çık
                spawnPoint.x = Random.value;
                spawnPoint.y = 1;
                direction = new Vector2(Random.Range(-1f, 1f), -1f);
                break;
        }

        // Ekran koordinatlarını gerçek dünya koordinatlarına çevir
        Vector3 worldSpawnPoint = mainCamera.ViewportToWorldPoint(spawnPoint);
        worldSpawnPoint.z = 0; // 2D oyun olduğu için z sıfır

        // Rastgele bir asteroid modeli seç
        GameObject selectedAsteroid =
            asteroidPrefabs[Random.Range(0, asteroidPrefabs.Length)];

        // Asteroidi sahnede oluştur
        GameObject asteroidInstance = Instantiate(
            selectedAsteroid,
            worldSpawnPoint,
            Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)) // Rastgele döndür
        );

        // Asteroidin fizik bileşenini al
        Rigidbody rb = asteroidInstance.GetComponent<Rigidbody>();

        // Asteroide hız ver (hangi yöne ve ne kadar hızlı gideceği)
        rb.linearVelocity =
            direction.normalized * Random.Range(forceRange.x, forceRange.y);
    }
}
