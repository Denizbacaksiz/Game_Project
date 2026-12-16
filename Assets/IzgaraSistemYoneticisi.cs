using System.Collections.Generic;
using UnityEngine;

public class IzgaraSistemYoneticisi : MonoBehaviour
{
    [Header("İzometrik Hücre Ayarları")]
    public Vector2 hucreBoyutu = new Vector2(2.0f, 1.0f);
    public Color normalKareRengi = new Color(1f, 1f, 1f, 0.12f);

    [Header("Otomatik Oluşan 9 Hücre")]
    public List<IzgaraHucresi> tumHucreler = new List<IzgaraHucresi>();
    public IzgaraHucresi merkezHucre;

    private Sprite kaliciElmasSprite;

    void Awake()
    {
        kaliciElmasSprite = ElmasSpriteOlustur();
        foreach (var hucre in tumHucreler)
        {
            if (hucre == null) continue;
            SpriteRenderer sr = hucre.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sprite = kaliciElmasSprite;
                sr.color = normalKareRengi;
            }
        }
    }

    [ContextMenu("3x3 Izgarayi Olustur")]
    public void IzgarayiOlustur()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject);
        }
        tumHucreler.Clear();

        kaliciElmasSprite = ElmasSpriteOlustur();

        for (int x = -1; x <= 1; x++)
        {
            for (int y = -1; y <= 1; y++)
            {
                GameObject kareObj = new GameObject($"IzgaraKaresi_{x + 1}_{y + 1}");
                kareObj.transform.SetParent(transform);

                float isoX = (x - y) * (hucreBoyutu.x * 0.5f);
                float isoY = (x + y) * (hucreBoyutu.y * 0.5f);
                kareObj.transform.localPosition = new Vector3(isoX, isoY, 0f);

                SpriteRenderer sr = kareObj.AddComponent<SpriteRenderer>();
                sr.sprite = kaliciElmasSprite;
                sr.color = normalKareRengi;
                sr.sortingOrder = 5;

                PolygonCollider2D poly = kareObj.AddComponent<PolygonCollider2D>();
                poly.points = new Vector2[]
                {
                    new Vector2(0f, hucreBoyutu.y * 0.5f),
                    new Vector2(hucreBoyutu.x * 0.5f, 0f),
                    new Vector2(0f, -hucreBoyutu.y * 0.5f),
                    new Vector2(-hucreBoyutu.x * 0.5f, 0f)
                };

                IzgaraHucresi hucre = kareObj.AddComponent<IzgaraHucresi>();
                tumHucreler.Add(hucre);

                if (x == 0 && y == 0)
                {
                    merkezHucre = hucre;
                    kareObj.name = "Merkez_AnaBina_Karesi";
                }
            }
        }
    }

    private Sprite ElmasSpriteOlustur()
    {
        int w = 64, h = 32;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;

        float halfW = w * 0.5f;
        float halfH = h * 0.5f;

        for (int py = 0; py < h; py++)
        {
            for (int px = 0; px < w; px++)
            {
                float dx = Mathf.Abs(px - halfW + 0.5f) / halfW;
                float dy = Mathf.Abs(py - halfH + 0.5f) / halfH;
                float dist = dx + dy;

                if (dist <= 1.0f)
                {
                    float alpha = dist > 0.86f ? 0.95f : 0.25f;
                    tex.SetPixel(px, py, new Color(1f, 1f, 1f, alpha));
                }
                else
                {
                    tex.SetPixel(px, py, Color.clear);
                }
            }
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 32f);
    }
}