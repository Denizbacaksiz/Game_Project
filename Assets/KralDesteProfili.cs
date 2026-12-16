using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "YeniKralDestesi", menuName = "Oyun/Kral Deste Profili")]
public class KralDesteProfili : ScriptableObject
{
    public string kralAdi;

    [Header("1. Ana Bina (1 Adet)")]
    public OyunKartVerisi anaBinaKarti;

    [Header("2. Özel Binalar / Kuleler (3 Adet)")]
    public List<OyunKartVerisi> binaKartlari = new List<OyunKartVerisi>(3);

    [Header("3. Özel Asker Kartları (3 Adet)")]
    public List<OyunKartVerisi> askerKartlari = new List<OyunKartVerisi>(3);

    [Header("4. Özel Buff Kartları (2 Adet)")]
    public List<OyunKartVerisi> buffKartlari = new List<OyunKartVerisi>(2);

    public List<OyunKartVerisi> TumHavuzuGetir(bool anaBinaDahil = false)
    {
        List<OyunKartVerisi> havuz = new List<OyunKartVerisi>();
        if (anaBinaDahil && anaBinaKarti != null) havuz.Add(anaBinaKarti);
        havuz.AddRange(binaKartlari);
        havuz.AddRange(askerKartlari);
        havuz.AddRange(buffKartlari);
        return havuz;
    }
}