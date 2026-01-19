using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Bu script oyuncunun hareket etmesini sağlar
// Dokunulan yere göre kaçar, döner ve ekrandan çıkmaz
public class PlayerMovement : MonoBehaviour
{
    // Oyuncuya uygulanan itme gücü
    [SerializeField] private float forceMagnitude;

    // Oyuncunun ulaşabileceği en yüksek hız
    [SerializeField] private float maxVelocity;

    // Oyuncunun ne kadar hızlı döneceği
    [SerializeField] private float rotationSpeed;

    // Oyuncunun fizik bileşeni
    private Rigidbody rb;

    // Ana kamera
    private Camera mainCamera;

    // Oyuncunun hangi yöne gideceğini tutar
    private Vector3 movementDirection;

    // Oyun başlarken çalışır
    void Start()
    {
        // Rigidbody bileşenini al
        rb = GetComponent<Rigidbody>();

        // Ana kamerayı bul
        mainCamera = Camera.main;
    }

    // Her karede çalışır
    void Update()
    {
        // Parmağın ekrana değip değmediğini kontrol et
        ProcessInput();

        // Oyuncunun ekrandan çıkmasını engelle
        KeepPlayerOnScreen();

        // Oyuncuyu gittiği yöne doğru döndür
        RotateToFaceVelocity();
    }

    // Fizik işlemleri burada yapılır
    void FixedUpdate()
    {
        // Eğer hiç yön yoksa, hareket etme
        if (movementDirection == Vector3.zero) { return; }

        // Oyuncuya kuvvet uygula
        rb.AddForce(
            movementDirection * forceMagnitude * Time.deltaTime,
            ForceMode.Force
        );

        // Hızı en fazla maxVelocity kadar olsun
        rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, maxVelocity);
    }

    // Ekrana dokunmayı kontrol eder
    private void ProcessInput()
    {
        // Eğer ekrana dokunuluyorsa
        if (Touchscreen.current.primaryTouch.press.isPressed)
        {
            // Parmağın ekrandaki yeri
            Vector2 touchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();

            // Ekran konumunu oyun dünyasına çevir
            Vector3 worldPosition =
                mainCamera.ScreenToWorldPoint(touchPosition);

            // Oyuncu, dokunulan yerden uzaklaşsın
            movementDirection = transform.position - worldPosition;

            // Z ekseni kullanılmadığı için sıfırla
            movementDirection.z = 0f;

            // Yönü düzgün hale getir (uzunluğu 1 olsun)
            movementDirection.Normalize();
        }
        else
        {
            // Dokunma yoksa, dur
            movementDirection = Vector3.zero;
        }
    }

    // Oyuncunun ekran dışına çıkmasını engeller
    private void KeepPlayerOnScreen()
    {
        Vector3 newPosition = transform.position;

        // Oyuncunun ekrana göre nerede olduğunu bul
        Vector3 viewportPosition =
            mainCamera.WorldToViewportPoint(transform.position);

        // Sağdan çıkarsa soldan gir
        if (viewportPosition.x > 1)
        {
            newPosition.x = -newPosition.x + 0.1f;
        }
        // Soldan çıkarsa sağdan gir
        else if (viewportPosition.x < 0)
        {
            newPosition.x = -newPosition.x - 0.1f;
        }

        // Yukarıdan çıkarsa aşağıdan gir
        if (viewportPosition.y > 1)
        {
            newPosition.y = -newPosition.y + 0.1f;
        }
        // Aşağıdan çıkarsa yukarıdan gir
        else if (viewportPosition.y < 0)
        {
            newPosition.y = -newPosition.y - 0.1f;
        }

        // Yeni pozisyonu uygula
        transform.position = newPosition;
    }

    // Oyuncuyu gittiği yöne doğru döndürür
    private void RotateToFaceVelocity()
    {
        // Eğer hareket yoksa, döndürme
        if (rb.linearVelocity == Vector3.zero) { return; }

        // Gidilen yöne bakacak dönüşü hesapla
        Quaternion targetRotation =
            Quaternion.LookRotation(rb.linearVelocity, Vector3.back);

        // Yavaş yavaş o yöne dön
        transform.rotation = Quaternion.Lerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }
}
