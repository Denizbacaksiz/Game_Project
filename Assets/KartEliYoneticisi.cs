using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class KralDestesi
{
    public string kralAdi;
    [Tooltip("Oyun başında garanti olarak ele gelecek 1 adet Temple / Ana Bina kartı")]
    public KartVerisi anaBinaKarti;
    [Tooltip("Sadece bu krala ait kart havuzu (başlangıçta buradan rastgele 2 kart gelir)")]
    public List<KartVerisi> kralKartHavuzu = new List<KartVerisi>();
}

public class KartEliYoneticisi : MonoBehaviour
{
    public static KartEliYoneticisi Instance;

    [Header("Referanslar")]
    public GameObject kartPrefab;       // Kart şablonu
    public Transform kartKonteyner;     // KartEliPanel

    [Header("8 Kralın Desteleri (KarakterSecim ile Aynı Sıra)")]
    public List<KralDestesi> kralDesteleri = new List<KralDestesi>();

    [Header("Başlangıç Dağıtım Ayarı")]
    public int baslangicRastgeleKartSayisi = 2;

    [Header("El Destesi (Yelpaze) Ayarları")]
    public float kartAraligi = 115f;
    public float yelpazeAcisi = 4f;
    public float kenarAlcalma = 6f;
    public float tabanYukseklikY = 55f;

    private List<KartEtkilesim> eldekiKartlar = new List<KartEtkilesim>();
    private KralDestesi aktifKralDestesi;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Sahnede KartEliPanel altında unutulmuş boş şablon kart varsa temizle
        if (kartKonteyner != null)
        {
            for (int i = kartKonteyner.childCount - 1; i >= 0; i--)
            {
                Destroy(kartKonteyner.GetChild(i).gameObject);
            }
        }
        eldekiKartlar.Clear();

        if (kralDesteleri.Count == 0) return;

        // Seçilen kralın destesini bul
        int secilenKralIndex = PlayerPrefs.GetInt("SecilenKralIndex", 0);
        secilenKralIndex = Mathf.Clamp(secilenKralIndex, 0, kralDesteleri.Count - 1);
        aktifKralDestesi = kralDesteleri[secilenKralIndex];

        // 1. Garanti olarak en başta 1 adet Temple (Ana Bina) kartı ver
        if (aktifKralDestesi.anaBinaKarti != null)
        {
            ElineKartEkle(aktifKralDestesi.anaBinaKarti);
        }

        // 2. Sadece seçilen kralın kart setinden rastgele 2 kart ekle
        if (aktifKralDestesi.kralKartHavuzu != null && aktifKralDestesi.kralKartHavuzu.Count > 0)
        {
            for (int i = 0; i < baslangicRastgeleKartSayisi; i++)
            {
                int rastgeleIndex = Random.Range(0, aktifKralDestesi.kralKartHavuzu.Count);
                KartVerisi secilenKart = aktifKralDestesi.kralKartHavuzu[rastgeleIndex];
                if (secilenKart != null)
                {
                    ElineKartEkle(secilenKart);
                }
            }
        }

        KartlariHizala();
    }

    void Update()
    {
        // Test amaçlı: Space tuşuna basınca aktif kralın destesine ait Temple veya rastgele bir kart ekler
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame &&
            aktifKralDestesi != null)
        {
            ElineKartEkle(aktifKralDestesi.anaBinaKarti);
        }
    }
    
    public void ElineKartEkle(KartVerisi yeniVeri)
    {
        if (yeniVeri == null || kartPrefab == null || kartKonteyner == null) return;

        GameObject yeniKartObj = Instantiate(kartPrefab, kartKonteyner);
        KartEtkilesim kartScript = yeniKartObj.GetComponent<KartEtkilesim>();
        kartScript.KurulumYap(yeniVeri);

        eldekiKartlar.Add(kartScript);
        KartlariHizala();
    }

    public void EldenKartCikar(KartEtkilesim oynananKart)
    {
        if (eldekiKartlar.Contains(oynananKart))
        {
            eldekiKartlar.Remove(oynananKart);
        }
        Destroy(oynananKart.gameObject);
        KartlariHizala();
    }

    public void KartlariHizala()
    {
        int adet = eldekiKartlar.Count;
        if (adet == 0) return;

        float ortaIndex = (adet - 1) / 2f;

        for (int i = 0; i < adet; i++)
        {
            float merkezeUzaklik = i - ortaIndex;
            float posX = merkezeUzaklik * kartAraligi;
            float posY = tabanYukseklikY - (Mathf.Abs(merkezeUzaklik) * kenarAlcalma);
            float aciZ = -merkezeUzaklik * yelpazeAcisi;

            eldekiKartlar[i].HedefKonumuGuncelle(new Vector2(posX, posY), aciZ, i);
        }
    }
}