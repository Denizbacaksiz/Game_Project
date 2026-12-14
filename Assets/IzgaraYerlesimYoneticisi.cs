using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class IzgaraYerlesimYoneticisi : MonoBehaviour
{
    public static IzgaraYerlesimYoneticisi Instance;

    [Header("Referanslar")]
    public Tilemap secimTilemap;

    [Header("Ses Ayarları (İsteğe Bağlı)")]
    public AudioSource sesKaynagi;
    public AudioClip yerlesimPufSesi; // İlahivari puf / chime ses dosyası

    private class HucreKaydi
    {
        public KartVerisi kart;
        public int seviye;
        public GameObject sahneObjesi;
    }

    private Dictionary<Vector3Int, HucreKaydi> yerlesikHucreler = new Dictionary<Vector3Int, HucreKaydi>();

    void Awake()
    {
        Instance = this;
        if (sesKaynagi == null)
            sesKaynagi = gameObject.AddComponent<AudioSource>();
    }

    public bool BirimYerlestir(Vector3 dunyaPozisyonu, KartVerisi kartVerisi)
    {
        if (secimTilemap == null)
        {
            Debug.LogError("HATA: IzgaraYerlesimYoneticisi içinde 'Secim Tilemap' kutusu boş!");
            return false;
        }

        if (kartVerisi == null)
        {
            Debug.LogError("HATA: Bırakılan kartın 'KartVerisi' (veri) alanı boş!");
            return false;
        }

        // Tilemap'in Z düzlemi ile farenin Z düzlemini eşitle
        dunyaPozisyonu.z = secimTilemap.transform.position.z;
        Vector3Int hucre = secimTilemap.WorldToCell(dunyaPozisyonu);

        if (!secimTilemap.HasTile(hucre))
        {
            Debug.LogWarning($"HATA: Bırakılan nokta ({hucre}) Tilemap üzerinde geçerli bir kare değil!");
            return false;
        }

        Vector3 merkezPos = secimTilemap.GetCellCenterWorld(hucre);

        // DURUM 1: Hücre tamamen boşsa -> 1. Seviye olarak kur
        if (!yerlesikHucreler.ContainsKey(hucre))
        {
            GameObject yeniBirim = null;
            if (kartVerisi.birimPrefab != null)
            {
                yeniBirim = Instantiate(kartVerisi.birimPrefab, merkezPos, Quaternion.identity);
                StartCoroutine(BirimInisAnimasyonu(yeniBirim.transform, merkezPos));
            }

            yerlesikHucreler[hucre] = new HucreKaydi
            {
                kart = kartVerisi,
                seviye = 1,
                sahneObjesi = yeniBirim
            };

            EfektVeSesOynat(hucre);
            return true;
        }

        // DURUM 2: Hücre doluysa -> Sadece AYNI kart ise seviye yükselt (en fazla 3'te sabit kalır)
        HucreKaydi kayit = yerlesikHucreler[hucre];
        if (kayit.kart == kartVerisi)
        {
            if (kayit.seviye < 3)
            {
                kayit.seviye++;
            }

            // Seviye 2 veya 3 görselini uygula
            if (kayit.sahneObjesi != null)
            {
                SpriteRenderer sr = kayit.sahneObjesi.GetComponentInChildren<SpriteRenderer>();
                if (sr != null)
                {
                    if (kayit.seviye == 2 && kartVerisi.seviye2Gorseli != null)
                        sr.sprite = kartVerisi.seviye2Gorseli;
                    else if (kayit.seviye >= 3 && kartVerisi.seviye3Gorseli != null)
                        sr.sprite = kartVerisi.seviye3Gorseli;
                }

                StopAllCoroutines();
                StartCoroutine(BirimInisAnimasyonu(kayit.sahneObjesi.transform, merkezPos));
            }

            EfektVeSesOynat(hucre);
            return true;
        }

        // Hücrede farklı bir bina varsa yerleşime izin verme
        return false;
    }

    private void EfektVeSesOynat(Vector3Int hucre)
    {
        if (GridSecimKontrol.Instance != null)
        {
            GridSecimKontrol.Instance.YerlesimEfektiOynat(hucre);
        }

        if (yerlesimPufSesi != null && sesKaynagi != null)
        {
            sesKaynagi.pitch = Random.Range(0.95f, 1.08f);
            sesKaynagi.PlayOneShot(yerlesimPufSesi);
        }
    }

    private IEnumerator BirimInisAnimasyonu(Transform birim, Vector3 hedefPos)
    {
        if (birim == null) yield break;

        Vector3 orijinalScale = birim.localScale;
        Vector3 baslangicPos = hedefPos + new Vector3(0f, 0.45f, 0f);

        float inisSuresi = 0.12f;
        float gecen = 0f;
        while (gecen < inisSuresi && birim != null)
        {
            gecen += Time.deltaTime;
            float t = gecen / inisSuresi;
            birim.position = Vector3.Lerp(baslangicPos, hedefPos, t * t);
            birim.localScale = new Vector3(orijinalScale.x * 0.85f, orijinalScale.y * 1.2f, orijinalScale.z);
            yield return null;
        }

        float yaylanmaSuresi = 0.18f;
        gecen = 0f;
        while (gecen < yaylanmaSuresi && birim != null)
        {
            gecen += Time.deltaTime;
            float t = gecen / yaylanmaSuresi;
            float esneme = Mathf.Sin(t * Mathf.PI);

            float scaleX = orijinalScale.x * (1f + esneme * 0.25f);
            float scaleY = orijinalScale.y * (1f - esneme * 0.22f);
            birim.localScale = new Vector3(scaleX, scaleY, orijinalScale.z);
            yield return null;
        }

        if (birim != null)
        {
            birim.position = hedefPos;
            birim.localScale = orijinalScale;
        }
    }
}