using UnityEngine;

[CreateAssetMenu(fileName = "YeniKart", menuName = "Oyun/Kart Verisi")]
public class KartVerisi : ScriptableObject
{
    public string kartAdi;
    [TextArea] public string aciklama;
    public Sprite kartGorseli;        // Kartın üzerindeki çizim
    public GameObject birimPrefab;    // 1. Seviye: Izgaraya bırakınca sahnede doğacak bina/asker

    [Header("Seviye Yükseltme Görselleri (2. ve 3. Seviye)")]
    [Tooltip("Hücreye 2. kez aynı kart koyulduğunda değişecek sprite")]
    public Sprite seviye2Gorseli;
    [Tooltip("Hücreye 3. ve daha fazla kez aynı kart koyulduğunda kalacak son sprite")]
    public Sprite seviye3Gorseli;
}