using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SahneGecisYoneticisi : MonoBehaviour
{
    private static SahneGecisYoneticisi _instance;
    public static SahneGecisYoneticisi Instance
    {
        get
        {
            // Eğer oyuna AnaMenu dışındaki bir sahneden Play'e basılarak başlandıysa kendini otomatik yaratır
            if (_instance == null)
            {
                GameObject otomatikObj = new GameObject("OtomatikSahneGecisYoneticisi");
                _instance = otomatikObj.AddComponent<SahneGecisYoneticisi>();
            }
            return _instance;
        }
    }

    [Header("Geçiş Ayarları")]
    public float kararmaSuresi = 0.45f;
    public float karanliktaBekleme = 0.15f;

    private Image siyahPerde;
    private bool gecisYapiliyor = false;

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
            SiyahPerdeOlustur();
        }
        else if (_instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void SiyahPerdeOlustur()
    {
        GameObject canvasObj = new GameObject("GecisPerdesiCanvas");
        canvasObj.transform.SetParent(transform);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        GameObject perdeObj = new GameObject("SiyahPerde");
        perdeObj.transform.SetParent(canvasObj.transform);

        siyahPerde = perdeObj.AddComponent<Image>();
        siyahPerde.color = new Color(0f, 0f, 0f, 0f);
        siyahPerde.raycastTarget = false;

        RectTransform rect = perdeObj.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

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
        siyahPerde.raycastTarget = true;

        // 1. Ekranı karart (Alpha 0 -> 1)
        float gecen = 0f;
        while (gecen < kararmaSuresi)
        {
            gecen += Time.unscaledDeltaTime;
            float alpha = Mathf.Clamp01(gecen / kararmaSuresi);
            siyahPerde.color = new Color(0f, 0f, 0f, alpha);
            yield return null;
        }
        siyahPerde.color = Color.black;

        // 2. Kısa bir an karanlıkta bekle ve yeni sahneyi yükle
        yield return new WaitForSecondsRealtime(karanliktaBekleme);
        SceneManager.LoadScene(hedefSahneAdi);
        yield return null;

        // 3. Yeni sahnede ekranı aydınlat (Alpha 1 -> 0)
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