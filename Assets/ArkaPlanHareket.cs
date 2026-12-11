using UnityEngine;

public class ArkaPlanHareket : MonoBehaviour
{
    public float hareketMiktari = 15f;
    public float hiz = 0.4f;

    private RectTransform rect;
    private Vector2 baslangicPos;

    void Start()
    {
        rect = GetComponent<RectTransform>();
        baslangicPos = rect.anchoredPosition;
        // Kenarlarda boşluk görünmemesi için resmi %8 büyüt
        rect.localScale = Vector3.one * 1.08f;
    }

    void Update()
    {
        float x = Mathf.Sin(Time.time * hiz) * hareketMiktari;
        float y = Mathf.Cos(Time.time * hiz * 0.8f) * (hareketMiktari * 0.6f);
        rect.anchoredPosition = baslangicPos + new Vector2(x, y);
    }
}