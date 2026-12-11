using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;

public class GridSecimKontrol : MonoBehaviour
{
    public static GridSecimKontrol Instance;

    [Header("Referanslar")]
    public Tilemap beyazGridTilemap;

    [Header("Hover Ayarları")]
    public float yukariKalkmaMiktari = 0.025f;
    public float animasyonHizi = 16f;
    public float parlamaSiddeti = 1.6f;

    [Header("Yerleşim (Drop) Efekti Ayarları")]
    [Tooltip("Kart konduğunda dış gridin aşağı inme derinliği")]
    public float cokmeDerinligi = 0.08f;
    [Tooltip("Dış gridin parlayıp yerine oturma süresi")]
    public float yerlesimEfektSuresi = 0.35f;

    private Dictionary<Vector3Int, float> hucreDurumlari = new Dictionary<Vector3Int, float>();
    private List<Vector3Int> aktifHucreler = new List<Vector3Int>();
    private HashSet<Vector3Int> efektOynayanHucreler = new HashSet<Vector3Int>();
    private Vector3Int suankiHucre = new Vector3Int(-999, -999, 0);

    private Sprite pikselSprite;

    void Awake()
    {
        Instance = this;
        PikselSpriteOlustur();
    }

    void PikselSpriteOlustur()
    {
        // Harici dosya gerektirmeyen 2x2 piksellik saf beyaz kıvılcım dokusu
        Texture2D tex = new Texture2D(2, 2);
        tex.filterMode = FilterMode.Point;
        Color[] renkler = { Color.white, Color.white, Color.white, Color.white };
        tex.SetPixels(renkler);
        tex.Apply();
        pikselSprite = Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 32f);
    }

    void Start()
    {
        if (beyazGridTilemap == null) return;

        BoundsInt sinirlar = beyazGridTilemap.cellBounds;
        foreach (Vector3Int pos in sinirlar.allPositionsWithin)
        {
            if (beyazGridTilemap.HasTile(pos))
            {
                beyazGridTilemap.SetTileFlags(pos, TileFlags.None);
                beyazGridTilemap.SetColor(pos, Color.white);
                hucreDurumlari[pos] = 0f;
                aktifHucreler.Add(pos);
            }
        }
    }

    public void YerlesimEfektiOynat(Vector3Int hucre)
    {
        if (beyazGridTilemap != null && beyazGridTilemap.HasTile(hucre))
        {
            StartCoroutine(DisGridParlamaVeCokme(hucre));
            Vector3 merkez = beyazGridTilemap.GetCellCenterWorld(hucre);
            StartCoroutine(MinikIsikKivilcimlari(merkez));
        }
    }

    private IEnumerator DisGridParlamaVeCokme(Vector3Int hucre)
    {
        efektOynayanHucreler.Add(hucre);
        hucreDurumlari[hucre] = 0f;

        float gecen = 0f;
        while (gecen < yerlesimEfektSuresi)
        {
            gecen += Time.deltaTime;
            float t = gecen / yerlesimEfektSuresi;

            // 1. Önce yoğun beyaz parlama (3.2f), ardından yumuşakça normal tona (1.0f) dönüş
            float parlaklik = Mathf.Lerp(3.2f, 1.0f, Mathf.Pow(t, 0.6f));
            beyazGridTilemap.SetColor(hucre, new Color(parlaklik, parlaklik, parlaklik, 1f));

            // 2. Hızlıca aşağı inip yaylanarak eski yerine çıkma (Ease-Out-Back hissi)
            float inisEgrisi = Mathf.Sin(t * Mathf.PI);
            float dikeyOfset = -inisEgrisi * cokmeDerinligi;
            float genisleme = 1f + (inisEgrisi * 0.08f);

            Matrix4x4 matris = Matrix4x4.TRS(new Vector3(0f, dikeyOfset, 0f), Quaternion.identity, new Vector3(genisleme, genisleme, 1f));
            beyazGridTilemap.SetTransformMatrix(hucre, matris);

            yield return null;
        }

        beyazGridTilemap.SetColor(hucre, Color.white);
        beyazGridTilemap.SetTransformMatrix(hucre, Matrix4x4.identity);
        efektOynayanHucreler.Remove(hucre);
    }

    private IEnumerator MinikIsikKivilcimlari(Vector3 merkez)
    {
        // Hücrenin etrafından yukarı süzülen 6 adet minik 1-2 piksellik ışık taneciği
        int adet = 6;
        for (int i = 0; i < adet; i++)
        {
            GameObject kivilcim = new GameObject("IsikKivilcimi");
            SpriteRenderer sr = kivilcim.AddComponent<SpriteRenderer>();
            sr.sprite = pikselSprite;
            sr.sortingOrder = 10;
            // Hafif altın-beyaz ilahivari parıltı tonu
            sr.color = (i % 2 == 0) ? new Color(1.5f, 1.45f, 1.1f, 1f) : new Color(1.4f, 1.4f, 1.5f, 1f);

            Vector2 rastgeleOfset = new Vector2(Random.Range(-0.28f, 0.28f), Random.Range(-0.12f, 0.12f));
            kivilcim.transform.position = merkez + (Vector3)rastgeleOfset;
            float boyut = Random.Range(0.6f, 1.1f);
            kivilcim.transform.localScale = Vector3.one * boyut;

            StartCoroutine(KivilcimYukselVeSon(kivilcim, sr, Random.Range(0.35f, 0.55f)));
        }
        yield return null;
    }

    private IEnumerator KivilcimYukselVeSon(GameObject obj, SpriteRenderer sr, float sure)
    {
        float gecen = 0f;
        Vector3 baslangic = obj.transform.position;
        Color baslangicRenk = sr.color;

        while (gecen < sure)
        {
            gecen += Time.deltaTime;
            float t = gecen / sure;
            obj.transform.position = baslangic + new Vector3(0f, t * 0.35f, 0f);
            sr.color = new Color(baslangicRenk.r, baslangicRenk.g, baslangicRenk.b, 1f - t);
            yield return null;
        }
        Destroy(obj);
    }

    void Update()
    {
        if (Mouse.current == null || beyazGridTilemap == null) return;

        Vector2 mouseEkranPos = Mouse.current.position.ReadValue();
        Vector3 mouseDunyaPos = Camera.main.ScreenToWorldPoint(new Vector3(mouseEkranPos.x, mouseEkranPos.y, 0f));
        mouseDunyaPos.z = 0f;

        Vector3Int hedefHucre = beyazGridTilemap.WorldToCell(mouseDunyaPos);
        suankiHucre = beyazGridTilemap.HasTile(hedefHucre) ? hedefHucre : new Vector3Int(-999, -999, 0);

        for (int i = 0; i < aktifHucreler.Count; i++)
        {
            Vector3Int pos = aktifHucreler[i];
            if (efektOynayanHucreler.Contains(pos)) continue;

            float hedefDeger = (pos == suankiHucre) ? 1f : 0f;
            float mevcutDeger = hucreDurumlari[pos];

            if (!Mathf.Approximately(mevcutDeger, hedefDeger) || pos == suankiHucre)
            {
                mevcutDeger = Mathf.MoveTowards(mevcutDeger, hedefDeger, Time.deltaTime * animasyonHizi);
                hucreDurumlari[pos] = mevcutDeger;

                float yumusakOran = Mathf.SmoothStep(0f, 1f, mevcutDeger);

                float anlikYukseklik = Mathf.Lerp(0f, yukariKalkmaMiktari, yumusakOran);
                Matrix4x4 matris = Matrix4x4.TRS(new Vector3(0f, anlikYukseklik, 0f), Quaternion.identity, Vector3.one);
                beyazGridTilemap.SetTransformMatrix(pos, matris);

                if (pos == suankiHucre)
                {
                    float nabiz = (Mathf.Sin(Time.time * 5f) + 1f) * 0.5f;
                    float parlaklik = Mathf.Lerp(1.25f, parlamaSiddeti, nabiz) * yumusakOran;
                    float guc = Mathf.Max(1f, parlaklik);
                    beyazGridTilemap.SetColor(pos, new Color(guc, guc, guc, 1f));
                }
                else
                {
                    beyazGridTilemap.SetColor(pos, Color.white);
                }
            }
        }
    }
}