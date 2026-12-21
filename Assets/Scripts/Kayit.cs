using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public class Skor
{
    public string isim;
    public float sure;
    public int puan;
    public int indirim;
}

[System.Serializable]
class SkorListesi
{
    public List<Skor> skorlar = new List<Skor>();
}

public static class Kayit
{
    public static List<Skor> Skorlar()
    {
        string json = PlayerPrefs.GetString("skorlar", "");
        if (json == "") return new List<Skor>();
        return JsonUtility.FromJson<SkorListesi>(json).skorlar;
    }

    public static int SkorEkle(Skor yeni)
    {
        var liste = Skorlar();
        liste.Add(yeni);
        liste = liste.OrderBy(s => s.sure).ThenByDescending(s => s.puan).Take(10).ToList();
        PlayerPrefs.SetString("skorlar", JsonUtility.ToJson(new SkorListesi { skorlar = liste }));
        PlayerPrefs.Save();
        return liste.IndexOf(yeni);
    }

    public static bool RozetVar(string id)
    {
        return PlayerPrefs.GetInt("rozet_" + id, 0) == 1;
    }

    public static void RozetVer(string id)
    {
        PlayerPrefs.SetInt("rozet_" + id, 1);
        PlayerPrefs.Save();
    }

    public static bool SesAcik
    {
        get { return PlayerPrefs.GetInt("ses", 1) == 1; }
        set { PlayerPrefs.SetInt("ses", value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static int AcikBolum
    {
        get { return PlayerPrefs.GetInt("acik_bolum", 1); }
        set
        {
            if (value <= AcikBolum) return;
            PlayerPrefs.SetInt("acik_bolum", value);
            PlayerPrefs.Save();
        }
    }

    public static int Yildiz(int bolum)
    {
        return PlayerPrefs.GetInt("yildiz_" + bolum, 0);
    }

    public static void YildizKaydet(int bolum, int yildiz)
    {
        if (yildiz <= Yildiz(bolum)) return;
        PlayerPrefs.SetInt("yildiz_" + bolum, yildiz);
        PlayerPrefs.Save();
    }

    public static string SureYaz(float saniye)
    {
        int dk = (int)(saniye / 60f);
        float sn = saniye - dk * 60;
        if (dk > 0) return string.Format("{0}:{1:00.0}", dk, sn);
        return string.Format("{0:0.0} sn", sn);
    }
}
