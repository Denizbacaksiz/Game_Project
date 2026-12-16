using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IzgaraHucresi : MonoBehaviour
{
    [Header("Yerleşim ve Boyut Ayarları")]
    public SpriteRenderer binaGorseli;
    public Vector3 binaOfset = new Vector3(0f, 0.25f, 0f);
    public float hedefGorselYuksekligi = 1.25f;
    public float minikAskerYuksekligi = 0.42f;

    [Header("Güncel Hücre Durumu")]
    public OyunKartVerisi yerlesenKart;
    public int mevcutSeviye = 0;
    public float guncelHasar;
    public float guncelSaldiriHizi;
    public int guncelMermiSayisi;

    private float buffHasarBonusu = 0f;
    private float buffHizBonusu = 0f;
    private int buffMermiBonusu = 0;
    private bool buffAldiMi = false;

    private Material orijinalMateryal;
    private Material beyazFlasMateryali;
    private Vector3 hedefNormalOlcek = Vector3.one;
    private TextMesh seviyeEtiketi;
    private SpriteRenderer zeminRenderer;
    private float kuleAtisSayaci = 0f;

    private List<AskerBirimi> manganinAskerleri = new List<AskerBirimi>();

    void Awake()
    {
        zeminRenderer = GetComponent<SpriteRenderer>();
        if (zeminRenderer != null)
            zeminRenderer.color = new Color(1f, 1f, 1f, 0.12f);

        if (binaGorseli == null)
        {
            GameObject binaObj = new GameObject("YerlesenBinaGorseli");
            binaObj.transform.SetParent(transform);
            binaObj.transform.localPosition = binaOfset;
            binaGorseli = binaObj.AddComponent<SpriteRenderer>();
            binaGorseli.sortingOrder = 10;
        }

        GameObject yaziObj = new GameObject("SeviyeEtiketi");
        yaziObj.transform.SetParent(transform);
        yaziObj.transform.localPosition = binaOfset + new Vector3(0f, 0.72f, 0f);
        seviyeEtiketi = yaziObj.AddComponent<TextMesh>();
        seviyeEtiketi.alignment = TextAlignment.Center;
        seviyeEtiketi.anchor = TextAnchor.MiddleCenter;
        seviyeEtiketi.characterSize = 0.072f;
        seviyeEtiketi.fontSize = 36;
        seviyeEtiketi.color = Color.white;
        yaziObj.GetComponent<MeshRenderer>().sortingOrder = 15;
        seviyeEtiketi.text = "";

        orijinalMateryal = binaGorseli.material;

        Shader beyazShader = Shader.Find("GUI/Text Shader");
        if (beyazShader != null)
            beyazFlasMateryali = new Material(beyazShader);
    }

    void Update()
    {
        if (yerlesenKart == null || yerlesenKart.kartTuru != KartTuru.Bina) return;

        OyunDesteYoneticisi yonetici = FindFirstObjectByType<OyunDesteYoneticisi>();
        if (yonetici == null || !yonetici.SavasAktifMi()) return;

        kuleAtisSayaci += Time.deltaTime;
        float bekleme = 1f / Mathf.Max(0.2f, guncelSaldiriHizi);

        if (kuleAtisSayaci >= bekleme)
        {
            List<AskerBirimi> hedefler = EnYakinDusmanlariBul(Mathf.Max(1, guncelMermiSayisi));
            if (hedefler.Count > 0)
            {
                kuleAtisSayaci = 0f;
                Vector3 cikisNoktasi = transform.position + binaOfset + new Vector3(0f, 0.35f, 0f);
                for (int i = 0; i < hedefler.Count; i++)
                {
                    MermiObjesi.Firlat(
                        cikisNoktasi,
                        hedefler[i].transform,
                        guncelHasar,
                        yerlesenKart.ozelMermiSprite,
                        yerlesenKart.mermiRengi,
                        dusmanMi: false
                    );
                }
            }
        }
    }

    private List<AskerBirimi> EnYakinDusmanlariBul(int adet)
    {
        AskerBirimi[] tumAskerler = FindObjectsByType<AskerBirimi>(FindObjectsSortMode.None);
        List<AskerBirimi> dusmanListesi = new List<AskerBirimi>();

        for (int i = 0; i < tumAskerler.Length; i++)
        {
            if (tumAskerler[i] != null && tumAskerler[i].dusmanMi)
                dusmanListesi.Add(tumAskerler[i]);
        }

        dusmanListesi.Sort((a, b) =>
            Vector2.Distance(transform.position, a.transform.position)
            .CompareTo(Vector2.Distance(transform.position, b.transform.position))
        );

        if (dusmanListesi.Count > adet)
            dusmanListesi.RemoveRange(adet, dusmanListesi.Count - adet);

        return dusmanListesi;
    }

    public void SecimVurgusuAyarla(bool goster)
    {
        if (zeminRenderer == null) return;
        zeminRenderer.color = goster
            ? new Color(1f, 1f, 1f, 0.65f)
            : new Color(1f, 1f, 1f, 0.12f);
    }

    public bool KartKabulEdilirMi(OyunKartVerisi gelenKart)
    {
        if (gelenKart == null) return false;

        if (gelenKart.kartTuru == KartTuru.Buff)
            return yerlesenKart != null;

        if (yerlesenKart == null)
            return true;

        if (yerlesenKart.kartID == gelenKart.kartID)
        {
            if (yerlesenKart.kartTuru == KartTuru.AnaBina)
                return true;

            if (mevcutSeviye < 3)
                return true;
        }

        return false;
    }

    public bool KartiUygula(OyunKartVerisi gelenKart)
    {
        if (!KartKabulEdilirMi(gelenKart)) return false;

        if (gelenKart.kartTuru == KartTuru.Buff)
        {
            buffHasarBonusu += gelenKart.ekstraHasarBonusu;
            buffHizBonusu += gelenKart.ekstraHizBonusu;
            buffMermiBonusu += gelenKart.ekstraMermiBonusu;
            buffAldiMi = true;
        }
        else if (yerlesenKart == null)
        {
            yerlesenKart = gelenKart;
            mevcutSeviye = 1;
        }
        else
        {
            mevcutSeviye++;
        }

        StatlariVeGorseliGuncelle();
        YukariUcanPariltiEfektiOlustur();

        if (yerlesenKart.kartTuru != KartTuru.Asker)
            StartCoroutine(BeyazFlasVePunchEfekti());

        return true;
    }

    private void StatlariVeGorseliGuncelle()
    {
        int artisKademesi = mevcutSeviye - 1;

        guncelHasar = yerlesenKart.temelHasar + (artisKademesi * yerlesenKart.seviyeBasiHasarArtisi) + buffHasarBonusu;
        guncelSaldiriHizi = yerlesenKart.temelSaldiriHizi + (artisKademesi * yerlesenKart.seviyeBasiHizArtisi) + buffHizBonusu;

        int ekstraMermi = (yerlesenKart.kacSeviyedeBirEkstraMermi > 0)
            ? (artisKademesi / yerlesenKart.kacSeviyedeBirEkstraMermi)
            : 0;
        guncelMermiSayisi = yerlesenKart.temelFirlatilabilirVeyaBirimSayisi + ekstraMermi + buffMermiBonusu;

        if (yerlesenKart.kartTuru == KartTuru.Asker)
        {
            binaGorseli.sprite = null;
            AskerMangasiniOlustur(mevcutSeviye * 4);
        }
        else if (yerlesenKart.seviyeGorselleri != null && yerlesenKart.seviyeGorselleri.Length > 0)
        {
            if (yerlesenKart.kartTuru == KartTuru.AnaBina)
            {
                int gorselIndex = Mathf.Clamp(mevcutSeviye - 1, 0, Mathf.Min(2, yerlesenKart.seviyeGorselleri.Length - 1));
                binaGorseli.sprite = yerlesenKart.seviyeGorselleri[gorselIndex];
            }
            else
            {
                binaGorseli.sprite = yerlesenKart.seviyeGorselleri[0];
            }

            if (binaGorseli.sprite != null && binaGorseli.sprite.bounds.size.y > 0f)
            {
                float turCarpani = yerlesenKart.kartTuru == KartTuru.AnaBina ? 1.25f : 1.0f;
                float oran = (hedefGorselYuksekligi * turCarpani) / binaGorseli.sprite.bounds.size.y;
                hedefNormalOlcek = new Vector3(oran, oran, 1f);
                binaGorseli.transform.localScale = hedefNormalOlcek;
            }
        }

        if (seviyeEtiketi != null)
        {
            string maxIsareti = (yerlesenKart.kartTuru != KartTuru.AnaBina && mevcutSeviye >= 3) ? " (MAX)" : "";
            string buffIsareti = buffAldiMi ? " +" : "";
            seviyeEtiketi.text = $"Lv.{mevcutSeviye}{maxIsareti}{buffIsareti}";
            seviyeEtiketi.color = buffAldiMi ? new Color(0.45f, 1f, 0.55f) : Color.white;
        }
    }

    public void AskerMangasiniOlustur(int askerSayisi)
    {
        for (int i = manganinAskerleri.Count - 1; i >= 0; i--)
        {
            if (manganinAskerleri[i] != null)
                Destroy(manganinAskerleri[i].gameObject);
        }
        manganinAskerleri.Clear();

        Sprite askerSprite = (yerlesenKart.seviyeGorselleri != null && yerlesenKart.seviyeGorselleri.Length > 0)
            ? yerlesenKart.seviyeGorselleri[0] : null;

        int sutun = 4;
        for (int i = 0; i < askerSayisi; i++)
        {
            int satirIdx = i / sutun;
            int sutunIdx = i % sutun;

            float offsetX = (sutunIdx - 1.5f) * 0.24f + (satirIdx * 0.06f);
            float offsetY = (1 - satirIdx) * 0.14f - ((sutunIdx - 1.5f) * 0.05f);
            Vector3 dunyaKonumu = transform.position + new Vector3(offsetX, offsetY + 0.08f, 0f);

            GameObject askerObj = new GameObject($"DostAsker_{i}");
            askerObj.transform.position = dunyaKonumu;

            AskerBirimi birim = askerObj.AddComponent<AskerBirimi>();
            birim.Kur(
                askerSprite,
                minikAskerYuksekligi,
                dusman: false,
                hp: 25f + (mevcutSeviye * 12f),
                dmg: guncelHasar,
                atkSpd: guncelSaldiriHizi,
                menzilli: yerlesenKart.menzilliMi,
                menzil: yerlesenKart.saldiriMenzili,
                ozelMermi: yerlesenKart.ozelMermiSprite,
                mermiRenk: yerlesenKart.mermiRengi
            );
            manganinAskerleri.Add(birim);
        }
    }

    public List<AskerBirimi> ManganinAskerleriniGetir()
    {
        manganinAskerleri.RemoveAll(a => a == null);
        return manganinAskerleri;
    }

    private void YukariUcanPariltiEfektiOlustur()
    {
        GameObject efektObj = new GameObject("NineKingsParilti");
        efektObj.transform.position = transform.position + new Vector3(0f, 0.2f, 0f);

        ParticleSystem ps = efektObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.6f;
        main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.55f, 0.95f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(0.6f, 1.4f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.13f);
        main.startColor = new ParticleSystem.MinMaxGradient(Color.white, new Color(1f, 0.92f, 0.45f, 1f));
        main.gravityModifier = -0.35f;

        var emission = ps.emission;
        emission.rateOverTime = 0;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 18) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.45f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        Gradient grad = new Gradient();
        grad.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0.0f), new GradientColorKey(new Color(1f, 0.9f, 0.4f), 1.0f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1.0f, 0.0f), new GradientAlphaKey(0.0f, 1.0f) }
        );
        colorOverLifetime.color = grad;

        ParticleSystemRenderer pr = efektObj.GetComponent<ParticleSystemRenderer>();
        pr.sortingOrder = 25;
        pr.material = new Material(Shader.Find("Sprites/Default"));

        Destroy(efektObj, 1.5f);
    }

    private IEnumerator BeyazFlasVePunchEfekti()
    {
        Transform t = binaGorseli.transform;

        if (beyazFlasMateryali != null)
            binaGorseli.material = beyazFlasMateryali;
        binaGorseli.color = Color.white;
        t.localScale = hedefNormalOlcek * 1.25f;

        yield return new WaitForSeconds(0.09f);

        binaGorseli.material = orijinalMateryal;

        float gecen = 0f;
        float sure = 0.14f;
        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            t.localScale = Vector3.Lerp(hedefNormalOlcek * 1.25f, hedefNormalOlcek, gecen / sure);
            yield return null;
        }
        t.localScale = hedefNormalOlcek;
    }
}