using UnityEngine;
using TMPro;

public class AskerBirimi : MonoBehaviour
{
    [Header("Statlar")]
    public bool dusmanMi = false;
    public bool menzilliMi = false;
    public float can = 30f;
    public float hasar = 8f;
    public float saldiriHizi = 1.2f;
    public float hareketHizi = 1.9f;
    public float saldiriMenzili = 0.65f;

    public Sprite mermiSprite;
    public Color mermiRengi = Color.yellow;

    [Header("9 Kings Nefes Alma ve Zıplama Ayarları")]
    public float nefesHizi = 5.5f;
    public float nefesMiktari = 0.11f;
    public float ziplamaHizi = 15f;
    public float ziplamaYuksekligi = 0.08f;

    private Vector3 temelOlcek;
    private float fazFarki;
    private SpriteRenderer sr;
    private Transform gorselTransform;

    private bool savasAktifMi = false;
    private Vector3 hedefCepheKonumu;
    private bool cepheyeYerlesiyorMu = false;
    private AskerBirimi hedefDusman;
    private float saldiriSayaci = 0f;

    private static TMP_FontAsset globalPixelFont;

    public static void PixelFontAyarla(TMP_FontAsset font)
    {
        globalPixelFont = font;
    }

    public void Kur(Sprite sprite, float boyut, bool dusman, float hp, float dmg, float atkSpd, bool menzilli = false, float menzil = 0.65f, Sprite ozelMermi = null, Color? mermiRenk = null)
    {
        dusmanMi = dusman;
        can = hp;
        hasar = dmg;
        saldiriHizi = atkSpd;
        menzilliMi = menzilli;
        saldiriMenzili = menzilli ? Mathf.Max(2.8f, menzil) : 0.65f;
        mermiSprite = ozelMermi;
        mermiRengi = mermiRenk ?? (dusman ? new Color(1f, 0.35f, 0.35f) : new Color(0.4f, 0.9f, 1f));
        fazFarki = Random.Range(0f, 6.28f);

        GameObject gorselObj = new GameObject("AskerGorseli");
        gorselObj.transform.SetParent(transform);
        gorselObj.transform.localPosition = Vector3.zero;
        gorselTransform = gorselObj.transform;

        sr = gorselObj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = 14;
        if (dusmanMi) sr.flipX = true;

        if (sprite != null && sprite.bounds.size.y > 0f)
        {
            float oran = boyut / sprite.bounds.size.y;
            temelOlcek = new Vector3(oran, oran, 1f);
            gorselTransform.localScale = temelOlcek;
        }
        else
        {
            temelOlcek = Vector3.one * 0.4f;
        }
    }

    // Savaş öncesi 3x3 karenin önündeki savaş hattına koşarak dizilir
    public void CepheyeDizil(Vector3 cepheNoktasi)
    {
        savasAktifMi = false;
        hedefCepheKonumu = cepheNoktasi;
        cepheyeYerlesiyorMu = true;
    }

    public void SavasiBaslat()
    {
        cepheyeYerlesiyorMu = false;
        savasAktifMi = true;
        saldiriSayaci = Random.Range(0f, 0.35f);
    }

    void Update()
    {
        if (gorselTransform == null) return;

        // 1. SÜREKLİ NEFES ALMA (Squash & Stretch)
        float nefes = Mathf.Sin((Time.time * nefesHizi) + fazFarki) * nefesMiktari;
        gorselTransform.localScale = new Vector3(
            temelOlcek.x * (1f - nefes * 0.6f),
            temelOlcek.y * (1f + nefes),
            1f
        );

        // 2. SAVAŞ ÖNCESİ CEPHEYE DİZİLİM HAREKETİ
        if (cepheyeYerlesiyorMu)
        {
            transform.position = Vector2.MoveTowards(transform.position, hedefCepheKonumu, 3.2f * Time.deltaTime);
            float zip = Mathf.Abs(Mathf.Sin((Time.time * ziplamaHizi) + fazFarki)) * ziplamaYuksekligi;
            gorselTransform.localPosition = new Vector3(0f, zip, 0f);

            if (Vector2.Distance(transform.position, hedefCepheKonumu) < 0.05f)
            {
                cepheyeYerlesiyorMu = false;
                gorselTransform.localPosition = Vector3.zero;
            }
            return;
        }

        if (!savasAktifMi)
        {
            gorselTransform.localPosition = Vector3.zero;
            return;
        }

        // 3. SAVAŞ ANI: HEDEF BUL VE SALDIR
        if (hedefDusman == null || !hedefDusman.gameObject.activeInHierarchy)
        {
            EnYakinRakibiBul();
        }

        if (hedefDusman != null)
        {
            float mesafe = Vector2.Distance(transform.position, hedefDusman.transform.position);

            // Yönünü hedefine çevir
            if (sr != null)
                sr.flipX = (hedefDusman.transform.position.x < transform.position.x);

            if (mesafe > saldiriMenzili)
            {
                transform.position = Vector2.MoveTowards(transform.position, hedefDusman.transform.position, hareketHizi * Time.deltaTime);
                float ziplama = Mathf.Abs(Mathf.Sin((Time.time * ziplamaHizi) + fazFarki)) * ziplamaYuksekligi;
                gorselTransform.localPosition = new Vector3(0f, ziplama, 0f);
            }
            else
            {
                gorselTransform.localPosition = Vector3.zero;
                saldiriSayaci += Time.deltaTime;
                if (saldiriSayaci >= (1f / Mathf.Max(0.15f, saldiriHizi)))
                {
                    saldiriSayaci = 0f;
                    VurusYap(hedefDusman);
                }
            }
        }
        else if (dusmanMi)
        {
            // Karşıda dost asker kalmadıysa doğrudan ANA BİNAYA doğru zıplayarak yürü!
            OyunDesteYoneticisi yonetici = FindFirstObjectByType<OyunDesteYoneticisi>();
            Vector3 anaBinaKonumu = (yonetici != null) ? yonetici.AnaBinaKonumunuGetir() : Vector3.zero;

            if (sr != null)
                sr.flipX = (anaBinaKonumu.x < transform.position.x);

            transform.position = Vector2.MoveTowards(transform.position, anaBinaKonumu, hareketHizi * Time.deltaTime);
            float ziplama = Mathf.Abs(Mathf.Sin((Time.time * ziplamaHizi) + fazFarki)) * ziplamaYuksekligi;
            gorselTransform.localPosition = new Vector3(0f, ziplama, 0f);

            // Tek bir düşman bile Ana Binaya değdiği an kaleye hasar verir ve o ay biter!
            if (Vector2.Distance(transform.position, anaBinaKonumu) < 0.55f)
            {
                if (yonetici != null)
                    yonetici.AnaBinayaDusmanDegdi();
                Destroy(gameObject);
            }
        }
    }

    private void EnYakinRakibiBul()
    {
        AskerBirimi[] tumAskerler = FindObjectsByType<AskerBirimi>(FindObjectsSortMode.None);
        float enKisaMesafe = float.MaxValue;
        AskerBirimi secilen = null;

        for (int i = 0; i < tumAskerler.Length; i++)
        {
            if (tumAskerler[i] == null || tumAskerler[i].dusmanMi == this.dusmanMi) continue;
            float d = Vector2.Distance(transform.position, tumAskerler[i].transform.position);
            if (d < enKisaMesafe)
            {
                enKisaMesafe = d;
                secilen = tumAskerler[i];
            }
        }
        hedefDusman = secilen;
    }

    private void VurusYap(AskerBirimi rakip)
    {
        Vector3 yon = (rakip.transform.position - transform.position).normalized;

        if (menzilliMi)
        {
            // Menzilli karakter geriye yaylanma animasyonu yapar ve ok/yıldırım fırlatır
            gorselTransform.localPosition = -yon * 0.08f;
            MermiObjesi.Firlat(transform.position + new Vector3(0f, 0.12f, 0f), rakip.transform, hasar, mermiSprite, mermiRengi, dusmanMi);
        }
        else
        {
            // Yakıncı karakter ileri atılır ve doğrudan vurur
            gorselTransform.localPosition = yon * 0.14f;
            rakip.HasarAl(hasar);
        }
    }

    public void HasarAl(float miktar)
    {
        can -= miktar;
        KirmiziHasarPopUpOlustur(transform.position + new Vector3(0f, 0.35f, 0f), Mathf.RoundToInt(miktar));

        if (can <= 0f)
        {
            Destroy(gameObject);
        }
    }

    public static void KirmiziHasarPopUpOlustur(Vector3 konum, int hasarMiktari)
    {
        GameObject popObj = new GameObject("HasarPopUp");
        popObj.transform.position = konum + new Vector3(Random.Range(-0.15f, 0.15f), 0f, 0f);

        TextMeshPro tmp = popObj.AddComponent<TextMeshPro>();
        tmp.text = "-" + hasarMiktari;
        tmp.fontSize = 3.2f;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = new Color(1f, 0.18f, 0.18f, 1f); // Canlı kırmızı hasar yazısı
        tmp.sortingOrder = 40;
        if (globalPixelFont != null)
            tmp.font = globalPixelFont;

        popObj.AddComponent<HasarPopUpAnimasyonu>();
    }
}

// Kırmızı hasar yazısının yukarı süzülüp kaybolma animasyonu
public class HasarPopUpAnimasyonu : MonoBehaviour
{
    private float gecen = 0f;
    private TextMeshPro tmp;

    void Awake()
    {
        tmp = GetComponent<TextMeshPro>();
    }

    void Update()
    {
        gecen += Time.deltaTime;
        transform.position += Vector3.up * (0.95f * Time.deltaTime);
        if (tmp != null)
        {
            Color c = tmp.color;
            c.a = Mathf.Lerp(1f, 0f, gecen / 0.65f);
            tmp.color = c;
        }
        if (gecen >= 0.65f)
            Destroy(gameObject);
    }
}

// Ok, mızrak veya yıldırım mermisi sınıfı
public class MermiObjesi : MonoBehaviour
{
    private Transform hedefTransform;
    private Vector3 hedefSonKonum;
    private float hasar;
    private bool dusmanMermisi;
    private float hiz = 7.5f;

    public static void Firlat(Vector3 baslangic, Transform hedef, float dmg, Sprite ozelSprite, Color renk, bool dusmanMi)
    {
        GameObject mObj = new GameObject("Mermi");
        mObj.transform.position = baslangic;

        SpriteRenderer sr = mObj.AddComponent<SpriteRenderer>();
        sr.sprite = ozelSprite != null ? ozelSprite : VarsayilanOkSpriteOlustur();
        sr.color = ozelSprite != null ? Color.white : renk;
        sr.sortingOrder = 22;

        MermiObjesi mermi = mObj.AddComponent<MermiObjesi>();
        mermi.hedefTransform = hedef;
        mermi.hedefSonKonum = hedef != null ? hedef.position : baslangic + Vector3.right;
        mermi.hasar = dmg;
        mermi.dusmanMermisi = dusmanMi;
    }

    void Update()
    {
        if (hedefTransform != null)
            hedefSonKonum = hedefTransform.position;

        Vector3 yon = (hedefSonKonum - transform.position).normalized;
        float aci = Mathf.Atan2(yon.y, yon.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, aci);
        transform.position = Vector2.MoveTowards(transform.position, hedefSonKonum, hiz * Time.deltaTime);

        if (Vector2.Distance(transform.position, hedefSonKonum) < 0.15f)
        {
            if (hedefTransform != null)
            {
                AskerBirimi hedefAsker = hedefTransform.GetComponent<AskerBirimi>();
                if (hedefAsker != null)
                    hedefAsker.HasarAl(hasar);
            }
            Destroy(gameObject);
        }
    }

    private static Sprite VarsayilanOkSpriteOlustur()
    {
        Texture2D tex = new Texture2D(12, 4, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        for (int y = 0; y < 4; y++)
            for (int x = 0; x < 12; x++)
                tex.SetPixel(x, y, (y == 1 || y == 2 || x > 8) ? Color.white : Color.clear);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, 12, 4), new Vector2(0.5f, 0.5f), 16f);
    }
}