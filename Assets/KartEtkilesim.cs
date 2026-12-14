using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class KartEtkilesim : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI Elemanları")]
    public Image kartResmi;
    public TextMeshProUGUI isimYazisi;

    [Header("9 Kings Tarzı Animasyon Ayarları")]
    [Tooltip("Üzerine gelince ne kadar yukarı çıkacağı (alt %25'i gösterecek kadar)")]
    public float yukariCikma = 55f;
    [Tooltip("Üzerine gelince hafif büyüme oranı")]
    public float hoverBuyumeOrani = 1.08f;
    [Tooltip("Tutulup sürüklenirken kartın küçülme oranı")]
    public float suruklemeKuculmeOrani = 0.55f;
    public float animasyonHizi = 16f;

    [Header("Hover Sallanma (Wobble)")]
    public float sallanmaAcisi = 4f;
    public float sallanmaHizi = 18f;

    [HideInInspector] public KartVerisi veri;

    private RectTransform rect;
    private CanvasGroup canvasGroup;
    private Vector2 orijinalPos;
    private Quaternion orijinalRot;
    private Vector3 orijinalScale;

    private Vector2 hedefPos;
    private Vector3 hedefScale;
    private Quaternion hedefRot;

    private int siraIndex;
    private bool uzerindeMi = false;
    private bool surukleniyor = false;
    private float sallanmaZamani = 0f;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();

        orijinalPos = rect.anchoredPosition;
        orijinalRot = rect.localRotation;
        orijinalScale = rect.localScale;

        hedefPos = orijinalPos;
        hedefRot = orijinalRot;
        hedefScale = orijinalScale;
    }

    public void KurulumYap(KartVerisi yeniVeri)
    {
        veri = yeniVeri;
        if (kartResmi != null && veri.kartGorseli != null) kartResmi.sprite = veri.kartGorseli;
        if (isimYazisi != null) isimYazisi.text = veri.kartAdi;
    }

    public void HedefKonumuGuncelle(Vector2 pos, float aciZ, int index)
    {
        orijinalPos = pos;
        orijinalRot = Quaternion.Euler(0, 0, aciZ);
        siraIndex = index;

        if (!surukleniyor && !uzerindeMi)
        {
            hedefPos = orijinalPos;
            hedefRot = orijinalRot;
            transform.SetSiblingIndex(siraIndex);
        }
    }

    void Update()
    {
        if (!surukleniyor)
        {
            rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, hedefPos, Time.deltaTime * animasyonHizi);
            rect.localScale = Vector3.Lerp(rect.localScale, hedefScale, Time.deltaTime * animasyonHizi);

            // Üzerine gelindiğinde hafif tatlı bir sallanma animasyonu
            if (uzerindeMi)
            {
                sallanmaZamani += Time.deltaTime * sallanmaHizi;
                float anlikAci = Mathf.Sin(sallanmaZamani) * sallanmaAcisi * Mathf.Exp(-sallanmaZamani * 0.25f);
                rect.localRotation = Quaternion.Euler(0f, 0f, anlikAci);
            }
            else
            {
                rect.localRotation = Quaternion.Lerp(rect.localRotation, hedefRot, Time.deltaTime * animasyonHizi);
            }
        }
        else
        {
            // Sürüklenirken yumuşakça küçül
            rect.localScale = Vector3.Lerp(rect.localScale, hedefScale, Time.deltaTime * animasyonHizi);
            rect.localRotation = Quaternion.Lerp(rect.localRotation, Quaternion.identity, Time.deltaTime * animasyonHizi);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (surukleniyor) return;
        uzerindeMi = true;
        sallanmaZamani = 0f; // Her girişte sallanmayı tetikle
        transform.SetAsLastSibling();

        hedefPos = orijinalPos + new Vector2(0f, yukariCikma);
        hedefScale = orijinalScale * hoverBuyumeOrani;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (surukleniyor) return;
        uzerindeMi = false;
        transform.SetSiblingIndex(siraIndex);

        hedefPos = orijinalPos;
        hedefScale = orijinalScale;
        hedefRot = orijinalRot;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        surukleniyor = true;
        uzerindeMi = false;
        transform.SetAsLastSibling();
        canvasGroup.blocksRaycasts = false;

        // Tutulduğu an kart küçülür ve imlecin tam ortasına kilitlenir
        hedefScale = orijinalScale * suruklemeKuculmeOrani;
        rect.position = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {
        // Pivot (0.5, 0.5) olduğu için imleç her zaman kartın tam ortasında kalır
        rect.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        surukleniyor = false;
        canvasGroup.blocksRaycasts = true;

        Vector3 ekranNoktasi = new Vector3(eventData.position.x, eventData.position.y, -Camera.main.transform.position.z);
        Vector3 dunyaPos = Camera.main.ScreenToWorldPoint(ekranNoktasi);
        dunyaPos.z = 0f;

        if (IzgaraYerlesimYoneticisi.Instance != null && IzgaraYerlesimYoneticisi.Instance.BirimYerlestir(dunyaPos, veri))
        {
            KartEliYoneticisi.Instance.EldenKartCikar(this);
        }
        else
        {
            transform.SetSiblingIndex(siraIndex);
            hedefPos = orijinalPos;
            hedefScale = orijinalScale;
            hedefRot = orijinalRot;
        }
    }
}