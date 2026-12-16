using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class OyunDesteYoneticisi : MonoBehaviour
{
    [Header("Font ve Görsel Stil (Pixelify Sans)")]
    public TMP_FontAsset pixelifyFont;

    [Header("Kral Deste Profili")]
    public List<KralDesteProfili> kralDesteleri = new List<KralDesteProfili>();

    [Header("Düşman Asker Görselleri (Diğer Kralların Askerleri)")]
    public List<Sprite> dusmanAskerSpritelari = new List<Sprite>();

    [Header("İzometrik Savaş ve Kamera Ayarları (Sağ Alt Çapraz)")]
    public Vector3 normalKameraKonumu = new Vector3(0f, 0f, -10f);
    public Vector3 savasKameraKaymasi = new Vector3(1.8f, -1.0f, 0f);
    public Vector2 dostCepheMerkezi = new Vector2(1.6f, -0.85f);
    public Vector2 dusmanUzakDogusMerkezi = new Vector2(7.5f, -3.8f); // Düşmanların çok uzaktan geldiği nokta

    [Header("Eldeki 3 Kart Slotu")]
    public List<SuruklenebilirBinaKarti> eldekiKartSlotlari;
    public Vector2 kartBoyutu = new Vector2(230f, 335f);
    public float altYKonumu = -395f;
    public float kartlarArasiBosluk = 235f;

    [Header("12 Aylık Demo ve Can Ayarları")]
    public int toplamAy = 12;
    public int baslangicCani = 2;
    public TextMeshProUGUI ayGostergeYazisi;
    public TextMeshProUGUI canGostergeYazisi;

    [Header("12. Ay Kırmızı Boss Uyarısı ve Oyun Sonu UI")]
    public Image kirmiziAlarmPerdesi;
    public TextMeshProUGUI uyariVeSonucYazisi;

    private KralDesteProfili aktifKralDestesi;
    private IzgaraHucresi anaBinaHucresi;
    private bool anaBinaKurulduMu = false;
    private int mevcutAy = 1;
    private int kalanCan;
    private bool kartOynamaKilidi = false;
    private bool savasSuAnAktifMi = false;
    private bool anaBinaSaldiriyaUgradiMi = false;
    private float anaBinaAtisSayaci = 0f;

    void Start()
    {
        if (Camera.main != null)
            normalKameraKonumu = Camera.main.transform.position;

        TumFontlariPixelifyYap();

        kalanCan = baslangicCani;
        UIGuncelle();

        if (kirmiziAlarmPerdesi != null)
            kirmiziAlarmPerdesi.color = new Color(0.85f, 0.05f, 0.05f, 0f);
        if (uyariVeSonucYazisi != null)
            uyariVeSonucYazisi.gameObject.SetActive(false);

        if (kralDesteleri.Count == 0 || eldekiKartSlotlari.Count == 0) return;

        int secilenKralIdx = Mathf.Clamp(PlayerPrefs.GetInt("SecilenKralIndex", 0), 0, kralDesteleri.Count - 1);
        aktifKralDestesi = kralDesteleri[secilenKralIdx];

        for (int i = 0; i < eldekiKartSlotlari.Count; i++)
        {
            if (eldekiKartSlotlari[i] != null)
            {
                eldekiKartSlotlari[i].GetComponent<RectTransform>().sizeDelta = kartBoyutu;
                eldekiKartSlotlari[i].gameObject.SetActive(false);
            }
        }

        if (aktifKralDestesi.anaBinaKarti != null && eldekiKartSlotlari[0] != null)
        {
            SuruklenebilirBinaKarti ilkKart = eldekiKartSlotlari[0];
            ilkKart.gameObject.SetActive(true);
            ilkKart.KartiGorsellestir(aktifKralDestesi.anaBinaKarti);
            ilkKart.DesteYuvasinaGonder(new Vector2(0f, altYKonumu), 0f, 0f);
        }
    }

    void Update()
    {
        if (Camera.main != null)
        {
            Vector3 hedefKamera = savasSuAnAktifMi ? (normalKameraKonumu + savasKameraKaymasi) : normalKameraKonumu;
            Camera.main.transform.position = Vector3.Lerp(Camera.main.transform.position, hedefKamera, Time.deltaTime * 4.2f);
        }

        // Mouse ile Ana Binadan manuel yıldırım atışı
        if (savasSuAnAktifMi && anaBinaHucresi != null)
        {
            anaBinaAtisSayaci += Time.deltaTime;
            float beklemeSuresi = 1f / Mathf.Max(0.4f, anaBinaHucresi.guncelSaldiriHizi);

            if (Input.GetMouseButton(0) && anaBinaAtisSayaci >= beklemeSuresi)
            {
                anaBinaAtisSayaci = 0f;
                Vector2 mouseDunya = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                AnaBinadanAtesEt(mouseDunya);
            }
        }
    }

    private void AnaBinadanAtesEt(Vector2 hedefNokta)
    {
        Vector3 baslangic = anaBinaHucresi.transform.position + new Vector3(0f, 0.55f, 0f);
        float hasar = Mathf.Max(8f, anaBinaHucresi.guncelHasar);

        GameObject isinObj = new GameObject("AnaBinaYildirimi");
        LineRenderer lr = isinObj.AddComponent<LineRenderer>();
        lr.positionCount = 3;
        Vector3 ortaNokta = Vector3.Lerp(baslangic, hedefNokta, 0.5f) + new Vector3(Random.Range(-0.25f, 0.25f), 0.35f, 0f);
        lr.SetPosition(0, baslangic);
        lr.SetPosition(1, ortaNokta);
        lr.SetPosition(2, hedefNokta);
        lr.startWidth = 0.09f;
        lr.endWidth = 0.03f;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = new Color(0.5f, 0.9f, 1f, 1f);
        lr.endColor = Color.white;
        lr.sortingOrder = 30;
        Destroy(isinObj, 0.14f);

        AskerBirimi[] tumAskerler = FindObjectsByType<AskerBirimi>(FindObjectsSortMode.None);
        for (int i = 0; i < tumAskerler.Length; i++)
        {
            if (tumAskerler[i] != null && tumAskerler[i].dusmanMi)
            {
                if (Vector2.Distance(tumAskerler[i].transform.position, hedefNokta) <= 0.85f)
                {
                    tumAskerler[i].HasarAl(hasar);
                }
            }
        }
    }

    public Vector3 AnaBinaKonumunuGetir()
    {
        return anaBinaHucresi != null ? anaBinaHucresi.transform.position : Vector3.zero;
    }

    public bool KartOynanabilirMi()
    {
        return !kartOynamaKilidi;
    }

    public bool SavasAktifMi()
    {
        return savasSuAnAktifMi;
    }

    public void KartOynandi(OyunKartVerisi oynananKart)
    {
        if (!anaBinaKurulduMu && oynananKart.kartTuru == KartTuru.AnaBina)
        {
            anaBinaKurulduMu = true;
            IzgaraHucresi[] hucreler = FindObjectsByType<IzgaraHucresi>(FindObjectsSortMode.None);
            foreach (var h in hucreler)
            {
                if (h.yerlesenKart != null && h.yerlesenKart.kartTuru == KartTuru.AnaBina)
                {
                    anaBinaHucresi = h;
                    break;
                }
            }
            EliUceTamamlaVeHizala();
            return;
        }

        AktifKartlariOrtala();

        // 1..11. Aylar: Oyuncu elindeki 3 karttan 2 tanesini oynar, 1 kart elde yedek kalır ve savaş başlar!
        if (mevcutAy < toplamAy)
        {
            if (AktifKartSayisi() <= 1)
            {
                kartOynamaKilidi = true;
                StartCoroutine(AylikSavasRutini(sonSavasMi: false));
            }
        }
        // 12. Ay (Final): Elindeki 3 kartın tamamını oynadığında final savaşı başlar!
        else
        {
            if (AktifKartSayisi() == 0)
            {
                kartOynamaKilidi = true;
                StartCoroutine(AylikSavasRutini(sonSavasMi: true));
            }
        }
    }

    private int AktifKartSayisi()
    {
        int sayac = 0;
        for (int i = 0; i < eldekiKartSlotlari.Count; i++)
        {
            if (eldekiKartSlotlari[i] != null && eldekiKartSlotlari[i].gameObject.activeSelf)
                sayac++;
        }
        return sayac;
    }

    private void EliUceTamamlaVeHizala()
    {
        if (aktifKralDestesi == null) return;
        List<OyunKartVerisi> havuz = aktifKralDestesi.TumHavuzuGetir(anaBinaDahil: true);
        if (havuz.Count == 0) return;

        // Upgrade şansını artırmak için sahada kurulu olan birim/kulelerin kartlarını da havuza ekstra ekle
        List<OyunKartVerisi> agirlikliHavuz = new List<OyunKartVerisi>(havuz);
        IzgaraHucresi[] hucreler = FindObjectsByType<IzgaraHucresi>(FindObjectsSortMode.None);
        foreach (var h in hucreler)
        {
            if (h.yerlesenKart != null && h.mevcutSeviye < 3)
            {
                agirlikliHavuz.Add(h.yerlesenKart);
            }
        }

        for (int i = 0; i < eldekiKartSlotlari.Count; i++)
        {
            if (eldekiKartSlotlari[i] != null && !eldekiKartSlotlari[i].gameObject.activeSelf)
            {
                OyunKartVerisi yeniKart = agirlikliHavuz[Random.Range(0, agirlikliHavuz.Count)];
                eldekiKartSlotlari[i].gameObject.SetActive(true);
                eldekiKartSlotlari[i].KartiGorsellestir(yeniKart);
            }
        }
        AktifKartlariOrtala();
    }

    private void AktifKartlariOrtala()
    {
        List<SuruklenebilirBinaKarti> aktifler = new List<SuruklenebilirBinaKarti>();
        for (int i = 0; i < eldekiKartSlotlari.Count; i++)
        {
            if (eldekiKartSlotlari[i] != null && eldekiKartSlotlari[i].gameObject.activeSelf)
                aktifler.Add(eldekiKartSlotlari[i]);
        }

        int adet = aktifler.Count;
        float baslangicX = -((adet - 1) * kartlarArasiBosluk) * 0.5f;

        for (int i = 0; i < adet; i++)
        {
            float merkezdenUzaklik = i - ((adet - 1) * 0.5f);
            float yelpazeAcisi = -merkezdenUzaklik * 5.5f;
            float kavisY = -Mathf.Abs(merkezdenUzaklik) * 16f;

            Vector2 yuva = new Vector2(baslangicX + (i * kartlarArasiBosluk), altYKonumu + kavisY);
            aktifler[i].DesteYuvasinaGonder(yuva, yelpazeAcisi, i * 0.15f);
        }
    }

    private IEnumerator AylikSavasRutini(bool sonSavasMi)
    {
        savasSuAnAktifMi = true;
        anaBinaSaldiriyaUgradiMi = false;

        // 1. BİZİM ASKERLERİMİZİ 3x3 KARENİN SAĞ-ALT ÖN HATTINA DİZ
        IzgaraHucresi[] tumHucreler = FindObjectsByType<IzgaraHucresi>(FindObjectsSortMode.None);
        List<AskerBirimi> dostOrdu = new List<AskerBirimi>();
        foreach (var h in tumHucreler)
        {
            if (h.yerlesenKart != null && h.yerlesenKart.kartTuru == KartTuru.Asker)
                dostOrdu.AddRange(h.ManganinAskerleriniGetir());
        }

        for (int i = 0; i < dostOrdu.Count; i++)
        {
            int satir = i % 5;
            int sutun = i / 5;
            Vector3 cephePos = new Vector3(
                dostCepheMerkezi.x - (sutun * 0.35f) + ((satir - 2) * 0.25f),
                dostCepheMerkezi.y + (sutun * 0.18f) + ((satir - 2) * 0.22f),
                0f
            );
            dostOrdu[i].CepheyeDizil(cephePos);
        }

        // 2. DÜŞMANLARI ÇOK UZAKTAN (SAĞ-ALT DERİNLİKTEN) AYNI TÜR MANGALAR HALİNDE GETİR
        List<AskerBirimi> dusmanlar = new List<AskerBirimi>();
        if (dusmanAskerSpritelari.Count > 0)
        {
            // İlk aylarda az (2-3), ilerleyen aylarda gittikçe çoğalan kademeli dalga
            int toplamDusman = sonSavasMi ? 24 : Mathf.RoundToInt(1.5f + (mevcutAy * 1.4f));

            // O ay için 1 veya 2 düşman birliği türü seç (aynı tipten birden fazla asker gelir)
            Sprite birincilTip = dusmanAskerSpritelari[Random.Range(0, dusmanAskerSpritelari.Count)];
            Sprite ikincilTip = dusmanAskerSpritelari[Random.Range(0, dusmanAskerSpritelari.Count)];

            for (int i = 0; i < toplamDusman; i++)
            {
                // İlk %65'i birincil türden, kalan %35'i ikincil türden aynı manga olarak gelir
                bool ikincilMi = (mevcutAy >= 3 && i >= Mathf.CeilToInt(toplamDusman * 0.65f));
                Sprite secilenSprite = ikincilMi ? ikincilTip : birincilTip;

                int satir = i % 5;
                int sutun = i / 5;

                // Ekranın çok uzağında (sağ alt derinlikte) doğarlar ve doğrudan yürüyerek gelirler
                Vector3 uzakBaslangic = new Vector3(
                    dusmanUzakDogusMerkezi.x + (sutun * 0.5f) + Random.Range(-0.15f, 0.15f),
                    dusmanUzakDogusMerkezi.y - (sutun * 0.25f) + ((satir - 2) * 0.35f),
                    0f
                );

                GameObject dObj = new GameObject($"DusmanAsker_{i}");
                dObj.transform.position = uzakBaslangic;
                AskerBirimi dBirim = dObj.AddComponent<AskerBirimi>();

                // İkincil tip 3. aydan itibaren menzilli destek birliği olabilir
                bool dusmanMenzilli = ikincilMi;
                float dusmanCan = 16f + (mevcutAy * 4.5f);
                float dusmanHasar = 4f + (mevcutAy * 0.9f);

                dBirim.Kur(secilenSprite, 0.42f, dusman: true, hp: dusmanCan, dmg: dusmanHasar, atkSpd: 0.95f, menzilli: dusmanMenzilli, menzil: 2.9f);
                dusmanlar.Add(dBirim);
            }
        }

        // Bizim askerlerin ön hatta dizilmesi için kısa bekleme
        yield return new WaitForSeconds(0.85f);

        // 3. SAVAŞI BAŞLAT (Düşmanlar uzaktan zıplayarak gelir, kuleler ve askerler saldırır!)
        foreach (var d in dostOrdu) if (d != null) d.SavasiBaslat();
        foreach (var e in dusmanlar) if (e != null) e.SavasiBaslat();

        float maksimumSure = 35f;
        float gecen = 0f;
        while (gecen < maksimumSure && !anaBinaSaldiriyaUgradiMi)
        {
            gecen += Time.deltaTime;
            bool dusmanKaldiMi = false;
            for (int i = 0; i < dusmanlar.Count; i++)
            {
                if (dusmanlar[i] != null)
                {
                    dusmanKaldiMi = true;
                    break;
                }
            }
            if (!dusmanKaldiMi) break;
            yield return null;
        }

        for (int i = 0; i < dusmanlar.Count; i++)
        {
            if (dusmanlar[i] != null) Destroy(dusmanlar[i].gameObject);
        }

        savasSuAnAktifMi = false;

        if (kalanCan <= 0)
            yield break;

        foreach (var h in tumHucreler)
        {
            if (h.yerlesenKart != null && h.yerlesenKart.kartTuru == KartTuru.Asker)
                h.AskerMangasiniOlustur(h.mevcutSeviye * 4);
        }

        if (sonSavasMi)
        {
            OyunuBitir(kazandiMi: true);
            yield break;
        }

        mevcutAy++;
        UIGuncelle();

        if (mevcutAy == toplamAy)
        {
            yield return StartCoroutine(KirmiziFinalUyarisiRutini());
        }

        EliUceTamamlaVeHizala();
        kartOynamaKilidi = false;
    }

    public void AnaBinayaDusmanDegdi()
    {
        if (anaBinaSaldiriyaUgradiMi) return;
        anaBinaSaldiriyaUgradiMi = true;

        kalanCan = Mathf.Max(0, kalanCan - 1);
        UIGuncelle();

        if (kalanCan <= 0)
        {
            OyunuBitir(kazandiMi: false);
        }
    }

    private IEnumerator KirmiziFinalUyarisiRutini()
    {
        if (uyariVeSonucYazisi != null)
        {
            uyariVeSonucYazisi.gameObject.SetActive(true);
            uyariVeSonucYazisi.color = new Color(1f, 0.2f, 0.2f);
            uyariVeSonucYazisi.text = "DİKKAT!\nDİĞER KRALLAR TÜM GÜCÜYLE SALDIRIYA GEÇİYOR!\n(TÜM KARTLARINI KULLAN!)";
        }

        float gecen = 0f;
        float sure = 2.6f;
        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            if (kirmiziAlarmPerdesi != null)
            {
                float nabiz = Mathf.Abs(Mathf.Sin(gecen * 6f)) * 0.35f;
                kirmiziAlarmPerdesi.color = new Color(0.9f, 0.05f, 0.05f, nabiz);
            }
            yield return null;
        }

        if (kirmiziAlarmPerdesi != null)
            kirmiziAlarmPerdesi.color = new Color(0.9f, 0.05f, 0.05f, 0.12f);
        if (uyariVeSonucYazisi != null)
            uyariVeSonucYazisi.gameObject.SetActive(false);
    }

    private void OyunuBitir(bool kazandiMi)
    {
        kartOynamaKilidi = true;
        savasSuAnAktifMi = false;

        if (!kazandiMi && kirmiziAlarmPerdesi != null)
            kirmiziAlarmPerdesi.color = new Color(0.85f, 0.02f, 0.02f, 0.55f);

        if (uyariVeSonucYazisi != null)
        {
            uyariVeSonucYazisi.gameObject.SetActive(true);
            uyariVeSonucYazisi.color = kazandiMi ? new Color(1f, 0.85f, 0.25f) : Color.white;
            uyariVeSonucYazisi.text = kazandiMi
                ? "ZAFER!\nTÜM DÜŞMAN KRALLARI PÜSKÜRTTÜN!"
                : "KRALLIĞIN YOK EDİLDİ";
        }
        StartCoroutine(AnaMenuyeDonRutini());
    }

    private IEnumerator AnaMenuyeDonRutini()
    {
        yield return new WaitForSeconds(3.5f);
        if (SahneGecisYoneticisi.Instance != null)
            SahneGecisYoneticisi.Instance.SahneyeGec("AnaMenu");
        else
            SceneManager.LoadScene("AnaMenu");
    }

    private void TumFontlariPixelifyYap()
    {
        if (pixelifyFont == null) return;
        AskerBirimi.PixelFontAyarla(pixelifyFont);

        TextMeshProUGUI[] tumTMPYazilari = FindObjectsByType<TextMeshProUGUI>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var yazi in tumTMPYazilari)
        {
            yazi.font = pixelifyFont;
        }
    }

    private void UIGuncelle()
    {
        string kalpler = "";
        for (int i = 0; i < baslangicCani; i++)
            kalpler += (i < kalanCan) ? "♥ " : "♡ ";

        if (ayGostergeYazisi != null)
            ayGostergeYazisi.text = $"YIL {mevcutAy} / {toplamAy}";
        if (canGostergeYazisi != null)
            canGostergeYazisi.text = kalpler.Trim();
    }
}