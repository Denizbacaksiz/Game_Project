using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class SpotArkaPlanEfekti : MonoBehaviour
{
    [Header("Spot Işığı ve Karanlık Köşe Ayarları")]
    [Tooltip("Üst ve yan köşelerdeki derin karanlık renk")]
    public Color disKaranlikRenk = new Color(0.03f, 0.03f, 0.06f, 1f);
    
    [Tooltip("Işığın merkez odağının dikey konumu (0.5 = tam orta, 0.65 = biraz yukarıdan süzülen spot)")]
    [Range(0.2f, 0.85f)] public float spotMerkezY = 0.62f;
    
    [Tooltip("Spot ışığının yayılma genişliği")]
    [Range(0.3f, 1.5f)] public float spotGenislik = 0.85f;
    
    [Tooltip("Spot ışığının nefes alma (hafif titreme/parlama) hızı")]
    public float nefesHizi = 1.2f;

    [Header("Renk Geçiş Hızı")]
    public float renkGecisHizi = 4.5f;

    private Image arkaPlanResmi;
    private Color mevcutSpotRengi;
    private Color hedefSpotRengi;

    void Awake()
    {
        arkaPlanResmi = GetComponent<Image>();
        SpotDokusuOlustur();

        mevcutSpotRengi = new Color(0.18f, 0.14f, 0.32f, 1f);
        hedefSpotRengi = mevcutSpotRengi;
        arkaPlanResmi.color = mevcutSpotRengi;
    }

    public void KralRengineGec(Color yeniKralRengi)
    {
        Color.RGBToHSV(yeniKralRengi, out float h, out float s, out float v);
        hedefSpotRengi = Color.HSVToRGB(h, Mathf.Clamp(s * 0.85f, 0.35f, 0.85f), 0.38f);
    }

    void Update()
    {
        mevcutSpotRengi = Color.Lerp(mevcutSpotRengi, hedefSpotRengi, Time.deltaTime * renkGecisHizi);

        float nabiz = 1f + Mathf.Sin(Time.time * nefesHizi) * 0.06f;
        arkaPlanResmi.color = mevcutSpotRengi * nabiz;
    }

    private void SpotDokusuOlustur()
    {
        int genislik = 256;
        int yukseklik = 256;
        Texture2D doku = new Texture2D(genislik, yukseklik, TextureFormat.RGBA32, false);
        doku.wrapMode = TextureWrapMode.Clamp;

        Vector2 merkez = new Vector2(0.5f, spotMerkezY);

        for (int y = 0; y < yukseklik; y++)
        {
            for (int x = 0; x < genislik; x++)
            {
                float u = (float)x / (genislik - 1);
                float v = (float)y / (yukseklik - 1);

                float dx = (u - merkez.x) * 1.15f;
                float dy = (v - merkez.y) * (v > merkez.y ? 1.45f : 0.85f);

                float mesafe = Mathf.Sqrt(dx * dx + dy * dy) / spotGenislik;
                float isikGucu = Mathf.Clamp01(1f - Mathf.Pow(mesafe, 1.6f));

                Color pikselRengi = Color.Lerp(disKaranlikRenk, Color.white, isikGucu);
                doku.SetPixel(x, y, pikselRengi);
            }
        }

        doku.Apply();
        arkaPlanResmi.sprite = Sprite.Create(doku, new Rect(0, 0, genislik, yukseklik), new Vector2(0.5f, 0.5f));
    }
}