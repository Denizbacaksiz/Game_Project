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

    private HashSet<Vector3Int> doluHucreler = new HashSet<Vector3Int>();

    void Awake()
    {
        Instance = this;
        if (sesKaynagi == null)
            sesKaynagi = gameObject.AddComponent<AudioSource>();
    }

    public bool BirimYerlestir(Vector3 dunyaPozisyonu, KartVerisi kartVerisi)
    {
        Vector3Int hucre = secimTilemap.WorldToCell(dunyaPozisyonu);

        if (secimTilemap.HasTile(hucre) && !doluHucreler.Contains(hucre))
        {
            Vector3 merkezPos = secimTilemap.GetCellCenterWorld(hucre);

            // 1. Birimi/Kuleyi oluştur ve 9 Kings tarzı düşme-yaylanma animasyonu oynat
            if (kartVerisi != null && kartVerisi.birimPrefab != null)
            {
                GameObject yeniBirim = Instantiate(kartVerisi.birimPrefab, merkezPos, Quaternion.identity);
                StartCoroutine(BirimInisAnimasyonu(yeniBirim.transform, merkezPos));
            }

            // 2. Dışındaki beyaz grid çerçevesinde parlama + aşağı inip oturma efekti
            if (GridSecimKontrol.Instance != null)
            {
                GridSecimKontrol.Instance.YerlesimEfektiOynat(hucre);
            }

            // 3. İlahivari puf sesi
            if (yerlesimPufSesi != null && sesKaynagi != null)
            {
                sesKaynagi.pitch = Random.Range(0.95f, 1.08f);
                sesKaynagi.PlayOneShot(yerlesimPufSesi);
            }

            doluHucreler.Add(hucre);
            return true;
        }

        return false;
    }

    private IEnumerator BirimInisAnimasyonu(Transform birim, Vector3 hedefPos)
    {
        if (birim == null) yield break;

        Vector3 orijinalScale = birim.localScale;
        Vector3 baslangicPos = hedefPos + new Vector3(0f, 0.45f, 0f); // Hafif yukarıdan düşer

        // Aşama 1: Yukarıdan yere iniş (0.12 sn)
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

        // Aşama 2: Yere çarpınca yassılaşıp yaylanma (Squash & Stretch - 0.18 sn)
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