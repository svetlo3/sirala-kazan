using UnityEngine;
using UnityEngine.UI;

public class SesButonu : MonoBehaviour
{
    public Text yazi;

    void OnEnable()
    {
        Yaz();
    }

    public void Tikla()
    {
        SesYoneticisi.ornek.AcKapa();
        Yaz();
    }

    void Yaz()
    {
        yazi.text = Kayit.SesAcik ? "Ses: Açık" : "Ses: Kapalı";
    }
}
