using UnityEngine;

[CreateAssetMenu(fileName = "YeniKart", menuName = "Oyun/Kart Verisi")]
public class KartVerisi : ScriptableObject
{
    public string kartAdi;
    [TextArea] public string aciklama;
    public Sprite kartGorseli;        // Kartın üzerindeki çizim
    public GameObject birimPrefab;    // Izgaraya bırakınca sahnede doğacak asker/kule
}