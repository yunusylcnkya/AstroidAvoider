using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

// Bu script oyuncunun skorunu (puanını) sayar ve ekranda gösterir
public class ScoreSystem : MonoBehaviour
{
    // Skorun yazılacağı yazı alanı
    [SerializeField] private TMP_Text scoreText;

    // Skorun ne kadar hızlı artacağını belirler
    [SerializeField] private float scoreMultiplier;

    // Skor sayılmaya devam etsin mi?
    private bool shouldCount = true;

    // Skorun kendisi
    private float score;

    // Her karede çalışır
    void Update()
    {
        // Eğer skor sayılmıyorsa, hiçbir şey yapma
        if (!shouldCount) { return; }

        // Zaman geçtikçe skor artar
        score += Time.deltaTime * scoreMultiplier;

        // Skoru tam sayı yapıp ekrana yaz
        scoreText.text = Mathf.FloorToInt(score).ToString();
    }

    // Oyun bittiğinde çağrılır
    public int EndTimer()
    {
        // Skor saymayı durdur
        shouldCount = false;

        // Skor yazısını temizle
        scoreText.text = string.Empty;

        // Son skoru geri döndür
        return Mathf.FloorToInt(score);
    }

    // Oyun devam edince çağrılır
    public void StartTimer()
    {
        // Skor tekrar sayılmaya başlasın
        shouldCount = true;
    }
}
