using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class DusmanTanitimYoneticisi : MonoBehaviour
{
    [Header("8 Kralın Listesi (KarakterSecim ile Aynı Sıra)")]
    public List<KralTanimi> tumKrallar = new List<KralTanimi>();

    [Header("UI Referansları")]
    public TextMeshProUGUI baslikYazisi;          // "DÜŞMANLARINIZ BUNLAR:"
    public RectTransform desteKonumu;            // Sağ taraftaki deste objesi
    public RectTransform[] hedefSlotlar;         // Ortada yan yana 3 hedef slot (Width: 260, Height: 380)
    public TextMeshProUGUI[] dusmanIsimYazilari; // 3 kartın altındaki isim yazıları
    public SpotArkaPlanEfekti spotArkaPlan;      // İsteğe bağlı spot arka plan

    [Header("Havalı Kart Çekme Ayarları")]
    public float kartCekmeSuresi = 0.55f;        // Tek bir kartın desteden uçma süresi
    public float kartlarArasiBekleme = 0.35f;    // İki kart çekimi arasındaki gecikme
    public float kavisYuksekligi = 140f;         // Kartın uçarken çizeceği yay yüksekliği
    public float baslangicAcisi = -28f;          // Desteden çıkarken eğik açı
    public float ekrandaKalmaSuresi = 4.5f;      // 3 kart açıldıktan sonra bekleme süresi

    void Start()
    {
        if (spotArkaPlan != null)
        {
            // Düşman ekranı için hafif tehditkar kızıl-mor bir spot tonu
            spotArkaPlan.KralRengineGec(new Color(0.85f, 0.15f, 0.25f, 1f));
        }

        // Başlangıçta hedef slotları görünmez yap, sadece deste görünsün
        for (int i = 0; i < hedefSlotlar.Length; i++)
        {
            hedefSlotlar[i].gameObject.SetActive(false);
            if (i < dusmanIsimYazilari.Length && dusmanIsimYazilari[i] != null)
                dusmanIsimYazilari[i].text = "";
        }

        StartCoroutine(DusmanlariCekVeGoster());
    }

    private IEnumerator DusmanlariCekVeGoster()
    {
        if (tumKrallar.Count < 4) yield break;

        int[] dusmanIndexleri = new int[3]
        {
            PlayerPrefs.GetInt("Dusman1Index", 1),
            PlayerPrefs.GetInt("Dusman2Index", 2),
            PlayerPrefs.GetInt("Dusman3Index", 3)
        };

        // Sahne aydınlanırken kısa bir nefes payı
        yield return new WaitForSeconds(0.45f);

        for (int i = 0; i < 3; i++)
        {
            int kralIdx = Mathf.Clamp(dusmanIndexleri[i], 0, tumKrallar.Count - 1);
            KralTanimi dusmanKral = tumKrallar[kralIdx];

            RectTransform kart = hedefSlotlar[i];
            Image kartResmi = kart.GetComponent<Image>();
            kartResmi.sprite = dusmanKral.kartGorseli;

            // Hedef konumu hafızaya al ve kartı sağdaki destenin üstüne ışınla
            Vector2 hedefPos = kart.anchoredPosition;
            Vector2 baslangicPos = desteKonumu != null ? desteKonumu.anchoredPosition : new Vector2(850f, -20f);

            kart.anchoredPosition = baslangicPos;
            kart.localRotation = Quaternion.Euler(0f, 0f, baslangicAcisi);
            kart.localScale = Vector3.one * 0.65f;
            kart.gameObject.SetActive(true);

            // Kartı desteden hedefine kavisli (parabolik) ve hızlanıp yavaşlayan hareketle uçur
            float gecen = 0f;
            while (gecen < kartCekmeSuresi)
            {
                gecen += Time.deltaTime;
                float t = Mathf.Clamp01(gecen / kartCekmeSuresi);
                // SmoothStep + hafif yaylanma eğrisi (EaseOutBack hissi)
                float egrilik = 1f - Mathf.Pow(1f - t, 3f);

                Vector2 duzKonum = Vector2.Lerp(baslangicPos, hedefPos, egrilik);
                // Havada kavis çizmesi için Sinüs yay yüksekliği ekle
                float yayY = Mathf.Sin(t * Mathf.PI) * kavisYuksekligi;
                kart.anchoredPosition = duzKonum + new Vector2(0f, yayY);

                // Açıyı düzelt ve kartı büyüt
                float aci = Mathf.Lerp(baslangicAcisi, 0f, egrilik);
                kart.localRotation = Quaternion.Euler(0f, 0f, aci);
                kart.localScale = Vector3.Lerp(Vector3.one * 0.65f, Vector3.one, egrilik);

                yield return null;
            }

            // Masaya/ekrana oturma anında küçük bir "tok!" çarpma (punch) efekti
            kart.anchoredPosition = hedefPos;
            kart.localRotation = Quaternion.identity;
            kart.localScale = Vector3.one * 1.08f;

            if (i < dusmanIsimYazilari.Length && dusmanIsimYazilari[i] != null)
            {
                dusmanIsimYazilari[i].text = dusmanKral.kralAdi;
                dusmanIsimYazilari[i].color = Color.Lerp(Color.white, dusmanKral.temaRengi, 0.5f);
            }

            float punchSure = 0.12f;
            float pGecen = 0f;
            while (pGecen < punchSure)
            {
                pGecen += Time.deltaTime;
                kart.localScale = Vector3.Lerp(Vector3.one * 1.08f, Vector3.one, pGecen / punchSure);
                yield return null;
            }
            kart.localScale = Vector3.one;

            yield return new WaitForSeconds(kartlarArasiBekleme);
        }

        // 3 düşman da ekranda dizildikten sonra oyuncunun incelemesi için bekle
        yield return new WaitForSeconds(ekrandaKalmaSuresi);

        // Oyun sahnesine (SampleScene) kararma-aydınlanma ile geç
        if (SahneGecisYoneticisi.Instance != null)
            SahneGecisYoneticisi.Instance.SahneyeGec("SampleScene");
        else
            SceneManager.LoadScene("SampleScene");
    }
}