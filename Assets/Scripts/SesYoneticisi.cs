using UnityEngine;

public enum Ses { Tik, Al, Birak, Puan, Seviye, Rozet }

public class SesYoneticisi : MonoBehaviour
{
    public static SesYoneticisi ornek;

    public AudioSource muzik;
    public AudioSource efekt;

    public AudioClip tik, al, birak, puan, seviye, rozet;

    void Awake()
    {
        ornek = this;
        Uygula();
    }

    public void AcKapa()
    {
        Kayit.SesAcik = !Kayit.SesAcik;
        Uygula();
    }

    void Uygula()
    {
        muzik.mute = !Kayit.SesAcik;
        efekt.mute = !Kayit.SesAcik;
    }

    public static void Cal(Ses ses)
    {
        if (ornek == null) return;
        AudioClip klip = null;
        switch (ses)
        {
            case Ses.Tik: klip = ornek.tik; break;
            case Ses.Al: klip = ornek.al; break;
            case Ses.Birak: klip = ornek.birak; break;
            case Ses.Puan: klip = ornek.puan; break;
            case Ses.Seviye: klip = ornek.seviye; break;
            case Ses.Rozet: klip = ornek.rozet; break;
        }
        if (klip != null) ornek.efekt.PlayOneShot(klip);
    }
}
