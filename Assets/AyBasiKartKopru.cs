using UnityEngine;

public class AyBasiKartKopru : MonoBehaviour
{
    public enum BuffTuru
    {
        Yok,
        HasarArtisi,
        CanVeKalkan
    }

    [Header("Kart / Kule Ayarı")]
    public string kartAdi = "Buff Kulesi";
    public BuffTuru buffTuru = BuffTuru.HasarArtisi;
    public float buffDegeri = 10f;
    public float etkiYaricapi = 2.5f;
    public string dostTag = "Dost";

    [Header("Saldırı Kilidi")]
    public bool sadeceBuffKulesi = true;

    public void AyBasindaUygula()
    {
        if (buffTuru == BuffTuru.Yok || buffDegeri <= 0f) return;

        Collider2D[] yakinlar = Physics2D.OverlapCircleAll(transform.position, etkiYaricapi);
        for (int i = 0; i < yakinlar.Length; i++)
        {
            GameObject hedef = yakinlar[i].gameObject;
            if (hedef == gameObject || !hedef.CompareTag(dostTag)) continue;

            if (buffTuru == BuffTuru.HasarArtisi)
                hedef.SendMessage("HasarBuffAl", buffDegeri, SendMessageOptions.DontRequireReceiver);
            else if (buffTuru == BuffTuru.CanVeKalkan)
                hedef.SendMessage("CanBuffAl", buffDegeri, SendMessageOptions.DontRequireReceiver);
        }
    }

    public bool AtesEdebilirMi()
    {
        if (sadeceBuffKulesi) return false;
        return SavasFaziYoneticisi.HasarVeyaAtesIzniVarMi();
    }
}