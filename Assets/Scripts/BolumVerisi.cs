using UnityEngine;

public enum Duzen { Aski, Raf }

[CreateAssetMenu(fileName = "Bolum", menuName = "Sirala Kazan/Bolum")]
public class BolumVerisi : ScriptableObject
{
    public string baslik;
    public Sprite gorsel;
    public string[] bedenler;
    public float enKucukOran = 0.5f;
    public float yukseklik = 330f;
    public bool etiketGoster;
    public Duzen duzen;
    public Color[] renkler = { Color.white };
}
