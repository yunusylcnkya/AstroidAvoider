using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Advertisements; // Unity’nin reklam sistemini kullanmak için

// Bu sınıf oyundaki reklamları yöneten sınıftır
// Reklamı başlatır, yükler, gösterir ve bitince ne olacağını söyler
public class AdManager : MonoBehaviour,
    IUnityAdsInitializationListener, // Reklam başlatma durumunu dinler
    IUnityAdsLoadListener,            // Reklam yüklenince haber verir
    IUnityAdsShowListener             // Reklam gösterilince haber verir
{
    // Android ve iPhone için oyun kimlikleri
    [SerializeField] private string androidGameId;
    [SerializeField] private string iOSGameId;

    // Test modu açık mı?
    // true = Sahte reklam (para kazanılmaz, deneme içindir)
    [SerializeField] private bool testMode = true;

    // Gösterilecek reklamların kimlikleri
    [SerializeField] private string androidAdUnitId;
    [SerializeField] private string iOSAdUnitId;

    // Bu sınıftan oyunda sadece 1 tane olsun diye (Singleton)
    public static AdManager Instance;

    // O anda kullanılacak oyun ve reklam kimlikleri
    private string gameId;
    private string adUnitId;

    // Oyun bittiğinde oyunu devam ettirecek sınıf
    private GameOverHandler gameOverHandler;

    // Oyun başlar başlamaz çalışan fonksiyon
    private void Awake()
    {
        // Eğer zaten bir AdManager varsa, yenisini sil
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            // Reklam sistemini hazırla
            InitialiseAds();

            // Bu AdManager’ı herkes kullanabilsin
            Instance = this;

            // Sahne değişse bile bu obje silinmesin
            DontDestroyOnLoad(gameObject);
        }
    }

    // Telefonun türüne göre doğru reklam ayarlarını seçer
    private void InitialiseAds()
    {
#if UNITY_IOS
        gameId = iOSGameId;
        adUnitId = iOSAdUnitId;
#elif UNITY_ANDROID
        gameId = androidGameId;
        adUnitId = androidAdUnitId;
#elif UNITY_EDITOR
        // Unity içindeyken Android ayarlarını kullan
        gameId = androidGameId;
        adUnitId = androidAdUnitId;
#endif

        // Eğer reklam sistemi daha önce başlatılmadıysa
        if (!Advertisement.isInitialized)
        {
            // Reklam sistemini başlat
            Advertisement.Initialize(gameId, testMode, this);
        }
    }

    // Reklam sistemi başarıyla hazır olunca çalışır
    public void OnInitializationComplete()
    {
        Debug.Log("Unity Ads initialization complete.");
    }

    // Reklam sistemi başlatılamazsa çalışır
    public void OnInitializationFailed(UnityAdsInitializationError error, string message)
    {
        Debug.Log($"Unity Ads Initialization Failed: {error.ToString()} - {message}");
    }

    // Reklam başarıyla yüklendiğinde çalışır
    public void OnUnityAdsAdLoaded(string placementId)
    {
        // Reklamı ekranda göster
        Advertisement.Show(placementId, this);
    }

    // Reklam yüklenemezse çalışır
    public void OnUnityAdsFailedToLoad(string placementId, UnityAdsLoadError error, string message)
    {
        Debug.Log($"Error loading Ad Unit {adUnitId}: {error.ToString()} - {message}");
    }

    // Reklam gösterilirken hata olursa çalışır
    public void OnUnityAdsShowFailure(string placementId, UnityAdsShowError error, string message)
    {
        Debug.Log($"Error showing Ad Unit {adUnitId}: {error.ToString()} - {message}");
    }

    // Reklam başladığında çalışır (şu an boş)
    public void OnUnityAdsShowStart(string placementId)
    {

    }

    // Reklama tıklanırsa çalışır (şu an boş)
    public void OnUnityAdsShowClick(string placementId)
    {

    }

    // Reklam tamamen bitince çalışır
    public void OnUnityAdsShowComplete(string placementId, UnityAdsShowCompletionState showCompletionState)
    {
        // Eğer doğru reklam izlendiyse VE reklam sonuna kadar izlendiyse
        if (placementId.Equals(adUnitId)
            && showCompletionState.Equals(UnityAdsShowCompletionState.COMPLETED))
        {
            // Oyunu devam ettir
            gameOverHandler.ContinueGame();
        }
    }

    // Dışarıdan reklam göstermek için çağrılan fonksiyon
    public void ShowAd(GameOverHandler gameOverHandler)
    {
        // Oyun bittiğinde hangi fonksiyonun devam edeceğini kaydet
        this.gameOverHandler = gameOverHandler;

        // Reklamı yükle
        Advertisement.Load(adUnitId, this);
    }
}
