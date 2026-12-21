using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class OyunYoneticisi : MonoBehaviour
{
    [Header("Bölümler")]
    public BolumVerisi[] bolumler;
    public KiyafetSiralama siralama;

    [Header("İndirim süreleri (saniye)")]
    public float altinSure = 30f;
    public float gumusSure = 40f;
    public float bronzSure = 50f;

    [Header("Ekranlar")]
    public GameObject anaMenu;
    public GameObject bolumSecEkrani;
    public GameObject rozetEkrani;
    public GameObject liderlikEkrani;
    public GameObject oyunEkrani;
    public GameObject sonucEkrani;
    public GameObject gokyuzu;
    public GameObject magaza;

    [Header("Pencereler")]
    public GameObject bolumBaslaPenceresi;
    public GameObject duraklatPenceresi;
    public GameObject bolumBittiPenceresi;

    [Header("Oyun ekranı")]
    public Text bolumAdiYazisi;
    public Text sureYazisi;
    public Text puanYazisi;
    public Image[] ilerlemeNoktalari;

    [Header("Bölüm başlangıcı")]
    public Text bolumNoYazisi;

    [Header("Bölüm sonu")]
    public Text bolumSonuYazisi;
    public GameObject turButonlari;
    public GameObject antrenmanButonlari;
    public GameObject sonrakiBolumButonu;
    public GameObject sonucButonu;
    public YildizGosterge bolumSonuYildizlari;

    [Header("Bölüm seçimi")]
    public Button[] bolumButonlari;
    public YildizGosterge[] bolumKartYildizlari;

    [Header("Sonuç")]
    public Image kuponZemini;
    public Text indirimYazisi;
    public Text kuponYazisi;
    public Text toplamYazisi;
    public Text kuponKodu;
    public GameObject kuponKoduKutusu;
    public Text[] ozetSureleri;
    public YildizGosterge[] ozetYildizlari;
    public Text yeniRozetYazisi;
    public RozetKarti[] sonucRozetleri;
    public InputField isimKutusu;
    public LiderlikTablosu liderlik;
    public Konfeti konfeti;

    [Header("Çıkış")]
    public GameObject cikisButonu;
    public GameObject cikisPenceresi;

    [Header("Renkler")]
    public Color turuncu;
    public Color yesil;
    public Color gri;

    bool turModu;
    bool sureIsliyor;
    bool duraklatildi;
    int bolumNo;
    int hamle;
    int toplamPuan;
    int indirim;
    float bolumSuresi;
    float toplamSure;
    readonly List<float> bolumSureleri = new List<float>();
    readonly List<int> turYildizlari = new List<int>();

    void Start()
    {
        Application.targetFrameRate = 60;
        siralama.yerDegisti += () => hamle++;
        siralama.siralandi += BolumBitti;
#if UNITY_WEBGL && !UNITY_EDITOR
        cikisButonu.SetActive(false);
#endif
        AnaMenu();
    }

    void Update()
    {
        if (sureIsliyor && !duraklatildi)
        {
            bolumSuresi += Time.unscaledDeltaTime;
            sureYazisi.text = Kayit.SureYaz(toplamSure + bolumSuresi);
        }

        if (EscBasildi() && sureIsliyor) Duraklat();
    }

    static bool EscBasildi()
    {
#if ENABLE_INPUT_SYSTEM
        var klavye = UnityEngine.InputSystem.Keyboard.current;
        return klavye != null && klavye.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }

    void EkranAc(GameObject ekran)
    {
        foreach (var e in new[] { anaMenu, bolumSecEkrani, rozetEkrani, liderlikEkrani, oyunEkrani, sonucEkrani })
            e.SetActive(e == ekran);

        bolumBaslaPenceresi.SetActive(false);
        duraklatPenceresi.SetActive(false);
        bolumBittiPenceresi.SetActive(false);
        cikisPenceresi.SetActive(false);

        bool oyunda = ekran == oyunEkrani;
        magaza.SetActive(oyunda);
        gokyuzu.SetActive(!oyunda);
        if (!oyunda) siralama.Temizle();

        sureIsliyor = false;
        duraklatildi = false;
    }

    public void AnaMenu()
    {
        EkranAc(anaMenu);
    }

    public void RozetleriGoster()
    {
        EkranAc(rozetEkrani);
    }

    public void LiderligiGoster()
    {
        EkranAc(liderlikEkrani);
        liderlik.Goster(-1);
    }

    public void BolumSec()
    {
        EkranAc(bolumSecEkrani);
        int acik = Mathf.Clamp(Kayit.AcikBolum, 1, bolumler.Length);
        for (int i = 0; i < bolumButonlari.Length; i++)
        {
            bool acikMi = i < acik;
            bolumButonlari[i].interactable = acikMi;
            bolumButonlari[i].image.color = acikMi ? turuncu : gri;
            bolumButonlari[i].GetComponentInChildren<Text>().text = acikMi ? "OYNA" : "KİLİTLİ";
            if (i < bolumKartYildizlari.Length) bolumKartYildizlari[i].Goster(Kayit.Yildiz(i), false);
        }
    }

    public void TuraBasla()
    {
        turModu = true;
        Sifirla();
        BolumuAc(0);
    }

    public void AntrenmanBaslat(int no)
    {
        turModu = false;
        Sifirla();
        BolumuAc(no);
    }

    void Sifirla()
    {
        toplamSure = 0;
        toplamPuan = 0;
        bolumSureleri.Clear();
        turYildizlari.Clear();
    }

    void BolumuAc(int no)
    {
        EkranAc(oyunEkrani);
        bolumNo = no;
        bolumSuresi = 0;
        hamle = 0;

        var bolum = bolumler[no];
        bolumAdiYazisi.text = bolum.baslik.ToUpper(new System.Globalization.CultureInfo("tr-TR"));
        sureYazisi.text = Kayit.SureYaz(toplamSure);
        puanYazisi.text = "Puan: " + toplamPuan;
        for (int i = 0; i < ilerlemeNoktalari.Length; i++)
            ilerlemeNoktalari[i].color = i < no ? yesil : i == no ? turuncu : gri;

        siralama.Baslat(bolum);
        siralama.oynanabilir = false;

        bolumNoYazisi.text = (no + 1) + ". BÖLÜM";
        bolumBaslaPenceresi.SetActive(true);
    }

    public void BolumuBaslat()
    {
        bolumBaslaPenceresi.SetActive(false);
        siralama.oynanabilir = true;
        sureIsliyor = true;
    }

    public void Duraklat()
    {
        if (duraklatildi)
        {
            DevamEt();
            return;
        }
        duraklatildi = true;
        siralama.oynanabilir = false;
        siralama.SecimiBirak();
        duraklatPenceresi.SetActive(true);
    }

    public void DevamEt()
    {
        duraklatildi = false;
        duraklatPenceresi.SetActive(false);
        siralama.oynanabilir = true;
    }

    public void YenidenBaslat()
    {
        if (turModu) TuraBasla();
        else AntrenmanBaslat(bolumNo);
    }

    void BolumBitti()
    {
        sureIsliyor = false;

        int adet = bolumler[bolumNo].bedenler.Length;
        float hedefSure = adet * 4f;
        int sureBonusu = Mathf.Max(0, Mathf.RoundToInt((hedefSure - bolumSuresi) * 20f));
        int hamleBonusu = Mathf.Max(0, (adet * 2 - hamle) * 15);
        int kazanilan = adet * 100 + sureBonusu + hamleBonusu;

        toplamPuan += kazanilan;
        toplamSure += bolumSuresi;
        bolumSureleri.Add(bolumSuresi);
        Kayit.AcikBolum = bolumNo + 2;
        puanYazisi.text = "Puan: " + toplamPuan;
        SesYoneticisi.Cal(Ses.Seviye);
        int yildiz = YildizHesapla(adet, bolumSuresi);
        Kayit.YildizKaydet(bolumNo, yildiz);
        turYildizlari.Add(yildiz);

        string bilgi = "Bölüm süresi: " + Kayit.SureYaz(bolumSuresi) + "\nHamle: " + hamle + "\n+" + kazanilan + " puan";
        if (turModu) bilgi += "\nToplam süre: " + Kayit.SureYaz(toplamSure);
        bolumSonuYazisi.text = bilgi;

        bool sonBolum = bolumNo >= bolumler.Length - 1;
        turButonlari.SetActive(turModu);
        antrenmanButonlari.SetActive(!turModu);
        sonrakiBolumButonu.SetActive(!sonBolum);
        sonucButonu.SetActive(sonBolum);
        bolumBittiPenceresi.SetActive(true);
        bolumSonuYildizlari.Goster(yildiz, true);
        konfeti.Patlat();
    }

    int YildizHesapla(int adet, float sure)
    {
        if (sure <= adet * 2f) return 3;
        if (sure <= adet * 3.5f) return 2;
        return 1;
    }

    public void SonrakiBolum()
    {
        BolumuAc(bolumNo + 1);
    }

    public void BolumuTekrarla()
    {
        AntrenmanBaslat(bolumNo);
    }

    int IndirimHesapla(float sure)
    {
        if (sure < altinSure) return 15;
        if (sure < gumusSure) return 10;
        if (sure < bronzSure) return 5;
        return 0;
    }

    public void Sonuc()
    {
        EkranAc(sonucEkrani);
        indirim = IndirimHesapla(toplamSure);

        var yeniRozetler = new List<string>();
        RozetVer("ilk", true, yeniRozetler);
        RozetVer("bronz", indirim >= 5, yeniRozetler);
        RozetVer("gumus", indirim >= 10, yeniRozetler);
        RozetVer("altin", indirim >= 15, yeniRozetler);

        kuponZemini.color = indirim > 0 ? turuncu : gri;
        indirimYazisi.text = indirim > 0 ? "%" + indirim + " İNDİRİM" : "BİRAZ DAHA HIZLI!";
        indirimYazisi.fontSize = indirim > 0 ? 84 : 60;
        kuponYazisi.text = indirim > 0
            ? "Tebrikler! Temsili kupon kodun:"
            : "%5 indirim için toplam süren " + bronzSure + " sn'nin altında olmalı. Tekrar dene!";
        kuponKoduKutusu.SetActive(indirim > 0);
        kuponKodu.text = "BEDEN" + indirim;
        toplamYazisi.text = "Toplam: " + Kayit.SureYaz(toplamSure) + "   |   Puan: " + toplamPuan;

        for (int i = 0; i < ozetSureleri.Length; i++)
        {
            bool oynandi = i < bolumSureleri.Count;
            ozetSureleri[i].text = oynandi ? Kayit.SureYaz(bolumSureleri[i]) : "-";
            ozetYildizlari[i].Goster(oynandi ? turYildizlari[i] : 0, oynandi);
        }

        yeniRozetYazisi.text = yeniRozetler.Count > 0 ? "Yeni rozet kazandın!" : "Yeni rozet yok";
        int sira = 0;
        foreach (var rozet in sonucRozetleri)
        {
            bool yeni = yeniRozetler.Contains(rozet.id);
            rozet.gameObject.SetActive(yeni);
            if (!yeni) continue;
            rozet.Goster(true);
            float x = (sira - (yeniRozetler.Count - 1) / 2f) * 95f;
            ((RectTransform)rozet.transform).anchoredPosition = new Vector2(x, -150);
            sira++;
        }
        if (yeniRozetler.Count > 0) StartCoroutine(GecikmeliSes(Ses.Rozet, 0.5f));
        if (indirim > 0) konfeti.Patlat();

        isimKutusu.text = "";
    }

    void RozetVer(string id, bool kosul, List<string> yeniRozetler)
    {
        if (!kosul || Kayit.RozetVar(id)) return;
        Kayit.RozetVer(id);
        yeniRozetler.Add(id);
    }

    IEnumerator GecikmeliSes(Ses ses, float sure)
    {
        yield return new WaitForSecondsRealtime(sure);
        SesYoneticisi.Cal(ses);
    }

    public void CikisSor()
    {
        cikisPenceresi.SetActive(true);
    }

    public void CikisIptal()
    {
        cikisPenceresi.SetActive(false);
    }

    public void CikisYap()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void SkoruKaydet()
    {
        string isim = string.IsNullOrWhiteSpace(isimKutusu.text) ? "Oyuncu" : isimKutusu.text.Trim();
        var skor = new Skor { isim = isim, sure = toplamSure, puan = toplamPuan, indirim = indirim };
        int sira = Kayit.SkorEkle(skor);
        EkranAc(liderlikEkrani);
        liderlik.Goster(sira);
    }
}
