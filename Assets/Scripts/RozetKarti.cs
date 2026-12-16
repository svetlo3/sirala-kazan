using UnityEngine;
using UnityEngine.UI;

public class RozetKarti : MonoBehaviour
{
    public string id;
    public string simge;
    public Color renk;

    public Image halka;
    public Image ic;
    public Text simgeYazisi;
    public Text durumYazisi;

    static readonly Color kapaliHalka = new Color(0.85f, 0.85f, 0.85f);
    static readonly Color kapaliIc = new Color(0.93f, 0.93f, 0.93f);
    static readonly Color kapaliYazi = new Color(0.7f, 0.7f, 0.7f);

    public void Goster(bool kazanildi)
    {
        halka.color = kazanildi ? renk : kapaliHalka;
        ic.color = kazanildi ? Color.white : kapaliIc;
        simgeYazisi.text = kazanildi ? simge : "?";
        simgeYazisi.color = kazanildi ? renk : kapaliYazi;

        var cerceve = simgeYazisi.GetComponent<Outline>();
        if (cerceve != null) cerceve.enabled = kazanildi;

        if (durumYazisi != null)
        {
            durumYazisi.text = kazanildi ? "KAZANILDI" : "Henüz yok";
            durumYazisi.color = kazanildi ? new Color32(0x00, 0xA3, 0x65, 0xFF) : new Color(0.6f, 0.6f, 0.6f);
        }
    }
}
