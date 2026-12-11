using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;


[System.Serializable]
public class KralTanimi
{
    public string kralAdi;
    public Sprite kartGorseli;
    public Color temaRengi = new Color(0.55f, 0.35f, 0.95f, 1f);
    public string haritaSahneAdi = "SampleScene"; // Bu krala özel haritanın sahne adı (örn: Map_Orman, Map_Col)
}
public class KralKaruselYoneticisi : MonoBehaviour
{
    [Header("8 Kralın Bilgileri")]
    public List<KralTanimi> krallar = new List<KralTanimi>();

    [Header("Referanslar")]
    public RectTransform kartSablonu;
    public Transform kartKonteyneri;
    public TextMeshProUGUI seciliKralAdiYazisi;
    public SpotArkaPlanEfekti spotArkaPlan;

    [Header("Kademeli Dizilim (9 Kings Vitrini)")]
    public float yatayAralik = 215f;
    public float dikeyBasamakFarki = 20f;
    public float merkezScale = 1.0f;
    public float yanScale = 0.86f;
    public float uzakYanScale = 0.72f;
    public float gecisHizi = 10f;

    private int aktifIndex = 0;
    private List<RectTransform> kartObjeleri = new List<RectTransform>();
    private List<Image> kartResimleri = new List<Image>();
    private List<Outline> kartCerceveleri = new List<Outline>();

    void Start()
    {
        if (krallar.Count == 0 || kartSablonu == null) return;

        for (int i = 0; i < krallar.Count; i++)
        {
            RectTransform yeniKart = Instantiate(kartSablonu, kartKonteyneri);
            yeniKart.gameObject.SetActive(true);
            yeniKart.name = "KralKart_" + i;

            Image img = yeniKart.GetComponent<Image>();
            img.sprite = krallar[i].kartGorseli;

            Outline cerceve = yeniKart.GetComponent<Outline>();
            if (cerceve == null) cerceve = yeniKart.gameObject.AddComponent<Outline>();
            cerceve.effectColor = Color.white;
            cerceve.effectDistance = new Vector2(4f, 4f);
            cerceve.enabled = false;

            Button btn = yeniKart.GetComponent<Button>();
            if (btn == null) btn = yeniKart.gameObject.AddComponent<Button>();
            btn.transition = Selectable.Transition.None;

            int sabitIndex = i;
            btn.onClick.AddListener(() => KartaTiklandi(sabitIndex));

            kartObjeleri.Add(yeniKart);
            kartResimleri.Add(img);
            kartCerceveleri.Add(cerceve);
        }

        kartSablonu.gameObject.SetActive(false);

        AtmosferiGuncelle();
    }

    void Update()
    {
        int toplam = kartObjeleri.Count;
        if (toplam == 0) return;

        for (int i = 0; i < toplam; i++)
        {
            int fark = i - aktifIndex;
            if (fark > toplam / 2) fark -= toplam;
            if (fark < -toplam / 2) fark += toplam;

            int mutlakFark = Mathf.Abs(fark);

            float hedefX = fark * yatayAralik;
            float hedefY = -mutlakFark * dikeyBasamakFarki;
            Vector2 hedefPos = new Vector2(hedefX, hedefY);

            float hedefOlcekDegeri;
            Color hedefRenk;
            bool gorunurMu = mutlakFark <= 2;

            if (mutlakFark == 0)
            {
                hedefOlcekDegeri = merkezScale;
                hedefRenk = Color.white;
            }
            else if (mutlakFark == 1)
            {
                hedefOlcekDegeri = yanScale;
                hedefRenk = new Color(0.78f, 0.78f, 0.82f, 1f);
            }
            else if (mutlakFark == 2)
            {
                hedefOlcekDegeri = uzakYanScale;
                hedefRenk = new Color(0.28f, 0.28f, 0.34f, 0.9f);
            }
            else
            {
                hedefOlcekDegeri = 0.5f;
                hedefRenk = new Color(0f, 0f, 0f, 0f);
            }

            kartObjeleri[i].anchoredPosition = Vector2.Lerp(kartObjeleri[i].anchoredPosition, hedefPos, Time.deltaTime * gecisHizi);
            kartObjeleri[i].localScale = Vector3.Lerp(kartObjeleri[i].localScale, Vector3.one * hedefOlcekDegeri, Time.deltaTime * gecisHizi);
            kartResimleri[i].color = Color.Lerp(kartResimleri[i].color, hedefRenk, Time.deltaTime * gecisHizi);
            kartResimleri[i].raycastTarget = gorunurMu;
            kartCerceveleri[i].enabled = (mutlakFark == 0);
        }

        KatmanSiralamasiniDuzenle();
    }

    private void KatmanSiralamasiniDuzenle()
    {
        int toplam = kartObjeleri.Count;
        for (int uzaklik = toplam / 2; uzaklik >= 0; uzaklik--)
        {
            for (int i = 0; i < toplam; i++)
            {
                int fark = i - aktifIndex;
                if (fark > toplam / 2) fark -= toplam;
                if (fark < -toplam / 2) fark += toplam;

                if (Mathf.Abs(fark) == uzaklik)
                {
                    kartObjeleri[i].SetAsLastSibling();
                }
            }
        }
    }

    public void KartaTiklandi(int tiklananIndex)
    {
        if (tiklananIndex == aktifIndex)
        {
            SeciliKrallaBasla();
        }
        else
        {
            aktifIndex = tiklananIndex;
            AtmosferiGuncelle();
        }
    }

    public void SonrakiKral()
    {
        if (krallar.Count == 0) return;
        aktifIndex = (aktifIndex + 1) % krallar.Count;
        AtmosferiGuncelle();
    }

    public void OncekiKral()
    {
        if (krallar.Count == 0) return;
        aktifIndex = (aktifIndex - 1 + krallar.Count) % krallar.Count;
        AtmosferiGuncelle();
    }

    public void SeciliKrallaBasla()
    {
        if (krallar.Count < 4) return;

        PlayerPrefs.SetInt("SecilenKralIndex", aktifIndex);
        PlayerPrefs.SetString("SecilenKral", krallar[aktifIndex].kralAdi);

        List<int> kalanKrallar = new List<int>();
        for (int i = 0; i < krallar.Count; i++)
        {
            if (i != aktifIndex) kalanKrallar.Add(i);
        }

        for (int i = 0; i < kalanKrallar.Count; i++)
        {
            int rastgeleIndex = Random.Range(i, kalanKrallar.Count);
            int gecici = kalanKrallar[i];
            kalanKrallar[i] = kalanKrallar[rastgeleIndex];
            kalanKrallar[rastgeleIndex] = gecici;
        }

        PlayerPrefs.SetInt("Dusman1Index", kalanKrallar[0]);
        PlayerPrefs.SetInt("Dusman2Index", kalanKrallar[1]);
        PlayerPrefs.SetInt("Dusman3Index", kalanKrallar[2]);
        PlayerPrefs.Save();

        if (SahneGecisYoneticisi.Instance != null)
            SahneGecisYoneticisi.Instance.SahneyeGec("DusmanTanitim");
        else
            SceneManager.LoadScene("DusmanTanitim");
    }

    private void AtmosferiGuncelle()
    {
        KralTanimi aktif = krallar[aktifIndex];
        if (seciliKralAdiYazisi != null)
        {
            seciliKralAdiYazisi.text = aktif.kralAdi;
            seciliKralAdiYazisi.color = Color.Lerp(Color.white, aktif.temaRengi, 0.5f);
        }
        if (spotArkaPlan != null)
        {
            spotArkaPlan.KralRengineGec(aktif.temaRengi);
        }
    }
}