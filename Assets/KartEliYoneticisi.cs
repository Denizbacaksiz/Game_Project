using System.Collections.Generic;
using UnityEngine;

public class KartEliYoneticisi : MonoBehaviour
{
    public static KartEliYoneticisi Instance;

    [Header("Referanslar")]
    public GameObject kartPrefab;       // Kart şablonu
    public Transform kartKonteyner;     // KartEliPanel

    [Header("El Destesi (Yelpaze) Ayarları")]
    [Tooltip("Kartlar arası yatay mesafe (küçük değer = daha sıkı deste)")]
    public float kartAraligi = 95f;
    [Tooltip("Kartların sağa/sola eğim açısı")]
    public float yelpazeAcisi = 5f;
    [Tooltip("Kenardaki kartların aşağı doğru kavis miktarı")]
    public float kenarAlcalma = 8f;
    [Tooltip("Kartların normal taban Y yüksekliği (%75 görünür duruş)")]
    public float tabanYukseklikY = 55f;

    private List<KartEtkilesim> eldekiKartlar = new List<KartEtkilesim>();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        // Oyun başladığında sahnede hazır duran kartları otomatik deste listesine al
        if (kartKonteyner != null)
        {
            foreach (Transform cocuk in kartKonteyner)
            {
                KartEtkilesim kart = cocuk.GetComponent<KartEtkilesim>();
                if (kart != null && !eldekiKartlar.Contains(kart))
                {
                    eldekiKartlar.Add(kart);
                }
            }
            KartlariHizala();
        }
    }

    void Update()
    {
        // Test amaçlı: Play modundayken Space tuşuna basınca desteye yeni kart ekler
        if (UnityEngine.InputSystem.Keyboard.current != null &&
            UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            ElineKartEkle(null);
        }
    }
    
    // Tur sonunda yeni kart seçildiğinde bu fonksiyon çağrılır ve desteye ekler
    public void ElineKartEkle(KartVerisi yeniVeri)
    {
        GameObject yeniKartObj = Instantiate(kartPrefab, kartKonteyner);
        KartEtkilesim kartScript = yeniKartObj.GetComponent<KartEtkilesim>();
        if (yeniVeri != null) kartScript.KurulumYap(yeniVeri);

        eldekiKartlar.Add(kartScript);
        KartlariHizala();
    }

    // Kart ızgaraya bırakıldığında desteden çıkarır ve kalan kartları ortalar
    public void EldenKartCikar(KartEtkilesim oynananKart)
    {
        if (eldekiKartlar.Contains(oynananKart))
        {
            eldekiKartlar.Remove(oynananKart);
        }
        Destroy(oynananKart.gameObject);
        KartlariHizala();
    }

    // Kart sayısına göre desteyi otomatik yelpaze şeklinde dizer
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