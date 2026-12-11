using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

public class MenuButonEfekti : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler
{
    [Header("Animasyon Ayarları")]
    public float buyumeOrani = 1.12f;
    public float sallanmaAcisi = 3f;
    public float hiz = 16f;

    [Header("Renk Vurgusu (İsteğe Bağlı)")]
    public TextMeshProUGUI butonYazisi;
    public Color normalRenk = Color.white;
    public Color seciliRenk = new Color(1f, 0.85f, 0.3f, 1f); // Altın sarısı vurgu

    private Vector3 orijinalScale;
    private Vector3 hedefScale;
    private bool uzerindeMi = false;
    private float zaman = 0f;

    void Awake()
    {
        orijinalScale = transform.localScale;
        hedefScale = orijinalScale;
        if (butonYazisi == null)
            butonYazisi = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Update()
    {
        transform.localScale = Vector3.Lerp(transform.localScale, hedefScale, Time.deltaTime * hiz);

        if (uzerindeMi)
        {
            zaman += Time.deltaTime * 14f;
            float aci = Mathf.Sin(zaman) * sallanmaAcisi;
            transform.localRotation = Quaternion.Euler(0f, 0f, aci);
        }
        else
        {
            transform.localRotation = Quaternion.Lerp(transform.localRotation, Quaternion.identity, Time.deltaTime * hiz);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        uzerindeMi = true;
        zaman = 0f;
        hedefScale = orijinalScale * buyumeOrani;
        if (butonYazisi != null) butonYazisi.color = seciliRenk;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        uzerindeMi = false;
        hedefScale = orijinalScale;
        if (butonYazisi != null) butonYazisi.color = normalRenk;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // Tıklandığı an hafif içeri basma hissi
        transform.localScale = orijinalScale * 0.95f;
    }
}