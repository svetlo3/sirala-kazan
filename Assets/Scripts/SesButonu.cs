using UnityEngine;
using UnityEngine.UI;

public class SesButonu : MonoBehaviour
{
    public Image ikon;
    public Sprite acikIkon;
    public Sprite kapaliIkon;
    public Text yazi;

    void OnEnable()
    {
        Guncelle();
    }

    public void Tikla()
    {
        SesYoneticisi.ornek.AcKapa();
        Guncelle();
    }

    void Guncelle()
    {
        if (ikon != null) ikon.sprite = Kayit.SesAcik ? acikIkon : kapaliIkon;
        if (yazi != null) yazi.text = Kayit.SesAcik ? "SES: AÇIK" : "SES: KAPALI";
    }
}
