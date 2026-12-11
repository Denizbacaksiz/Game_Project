using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SahneGecisYoneticisi : MonoBehaviour
{
    public static SahneGecisYoneticisi Instance;

    [Header("Geçiş Ayarları")]
    public float kararmaSuresi = 0.45f;
    public float karanliktaBekleme = 0.15f;

    private Image siyahPerde;
    private bool gecisYapiliyor = false;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Sahneler değişse bile bu yönetici silinmez
            SiyahPerdeOlustur();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void SiyahPerdeOlustur()
    {
        // Kodla otomatik tam ekran, en önde duran siyah bir perde oluşturur
        GameObject canvasObj = new GameObject("GecisPerdesiCanvas");
        canvasObj.transform.SetParent(transform);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999; // Her şeyin en önünde dursun

        GameObject perdeObj = new GameObject("SiyahPerde");
        perdeObj.transform.SetParent(canvasObj.transform);

        siyahPerde = perdeObj.AddComponent<Image>();
        siyahPerde.color = new Color(0f, 0f, 0f, 0f);
        siyahPerde.raycastTarget = false; // Şeffafken tıklamaları engellemesin

        RectTransform rect = perdeObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    // Dışarıdan sahne adı verilerek çağrılır (örn: "KarakterSecim")
    public void SahneyeGec(string hedefSahneAdi)
    {
        if (!gecisYapiliyor)
        {
            StartCoroutine(KararVeAcilRutini(hedefSahneAdi));
        }
    }

    private IEnumerator KararVeAcilRutini(string hedefSahneAdi)
    {
        gecisYapiliyor = true;
        siyahPerde.raycastTarget = true; // Geçiş sırasında çift tıklamayı önle

        // 1. Aşama: Ekranı karart (Alpha 0 -> 1)
        float gecen = 0f;
        while (gecen < kararmaSuresi)
        {
            gecen += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(gecen / kararmaSuresi);
            siyahPerde.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        siyahPerde.color = Color.black;

        // 2. Aşama: Kısa bir an karanlıkta bekle ve yeni sahneyi yükle
        yield return new WaitForSecondsRealtime(karanliktaBekleme);
        SceneManager.LoadScene(hedefSahneAdi);
        yield return null; // Yeni sahnenin kareyi çizmesi için 1 kare bekle

        // 3. Aşama: Yeni sahnede ekranı aydınlat (Alpha 1 -> 0)
        gecen = 0f;
        while (gecen < kararmaSuresi)
        {
            gecen += Time.unscaledDeltaTime;
            float alpha = 1f - Mathf.Clamp01(gecen / kararmaSuresi);
            siyahPerde.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }

        siyahPerde.color = new Color(0f, 0f, 0f, 0f);
        siyahPerde.raycastTarget = false;
        gecisYapiliyor = false;
    }
}