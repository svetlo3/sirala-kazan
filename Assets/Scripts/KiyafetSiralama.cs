using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KiyafetSiralama : MonoBehaviour
{
    public Kiyafet kiyafetPrefab;
    public RectTransform alan;
    public GameObject askilik;
    public GameObject raf;
    public Text tabelaYazisi;
    public float askiY = 250f;
    public float rafY = -40f;

    public Action siralandi;
    public Action yerDegisti;
    [HideInInspector] public bool oynanabilir;

    readonly List<Kiyafet> kiyafetler = new List<Kiyafet>();
    Kiyafet[] yerler;
    Vector2[] konumlar;
    Kiyafet secili;

    public void Baslat(BolumVerisi bolum)
    {
        Temizle();
        int n = bolum.bedenler.Length;
        bool asili = bolum.duzen == Duzen.Aski;
        askilik.SetActive(asili);
        raf.SetActive(!asili);
        if (!asili) tabelaYazisi.text = bolum.tabela;

        float genislik = asili ? 1640f : 1800f;
        float yerGenisligi = genislik / n;
        yerler = new Kiyafet[n];
        konumlar = new Vector2[n];
        for (int i = 0; i < n; i++)
            konumlar[i] = new Vector2(-genislik / 2f + yerGenisligi * (i + 0.5f), asili ? askiY : rafY);

        for (int i = 0; i < n; i++)
        {
            float oran = Mathf.Lerp(bolum.enKucukOran, 1f, n == 1 ? 1f : (float)i / (n - 1));
            var k = Instantiate(kiyafetPrefab, alan);
            k.Kur(this, bolum, i, oran, yerGenisligi);
            kiyafetler.Add(k);
        }

        int[] sira;
        do sira = Karistir(n);
        while (DogruYerdeOlan(sira) > n / 3);

        for (int y = 0; y < n; y++)
        {
            var k = kiyafetler[sira[y]];
            yerler[y] = k;
            k.yer = y;
            k.Konum = konumlar[y];
        }
    }

    public void Temizle()
    {
        foreach (var k in kiyafetler)
            if (k != null) Destroy(k.gameObject);
        kiyafetler.Clear();
        secili = null;
    }

    static int[] Karistir(int n)
    {
        var dizi = new int[n];
        for (int i = 0; i < n; i++) dizi[i] = i;
        for (int i = n - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            int gecici = dizi[i];
            dizi[i] = dizi[j];
            dizi[j] = gecici;
        }
        return dizi;
    }

    static int DogruYerdeOlan(int[] dizi)
    {
        int sayi = 0;
        for (int i = 0; i < dizi.Length; i++)
            if (dizi[i] == i) sayi++;
        return sayi;
    }

    int EnYakinYer(float x)
    {
        int enYakin = 0;
        float enKisa = float.MaxValue;
        for (int i = 0; i < konumlar.Length; i++)
        {
            float mesafe = Mathf.Abs(konumlar[i].x - x);
            if (mesafe < enKisa)
            {
                enKisa = mesafe;
                enYakin = i;
            }
        }
        return enYakin;
    }

    public void Birakildi(Kiyafet k)
    {
        int hedef = EnYakinYer(k.Konum.x);
        if (hedef != k.yer) YerDegistir(k, yerler[hedef]);
        else k.Git(konumlar[k.yer]);
    }

    public void Tiklandi(Kiyafet k)
    {
        if (!oynanabilir) return;

        if (secili == null)
        {
            secili = k;
            k.Sec(true);
            SesYoneticisi.Cal(Ses.Al);
            return;
        }

        if (secili == k)
        {
            SecimiBirak();
            return;
        }

        var ilk = secili;
        SecimiBirak();
        YerDegistir(ilk, k);
    }

    public void SecimiBirak()
    {
        if (secili == null) return;
        secili.Sec(false);
        secili = null;
    }

    void YerDegistir(Kiyafet a, Kiyafet b)
    {
        int yerA = a.yer, yerB = b.yer;
        yerler[yerA] = b;
        yerler[yerB] = a;
        a.yer = yerB;
        b.yer = yerA;
        a.Git(konumlar[yerB]);
        b.Git(konumlar[yerA]);
        SesYoneticisi.Cal(Ses.Birak);
        if (yerDegisti != null) yerDegisti();

        foreach (var k in kiyafetler)
            if (k.yer != k.beden) return;

        oynanabilir = false;
        StartCoroutine(Kutla());
    }

    IEnumerator Kutla()
    {
        yield return new WaitForSeconds(0.3f);
        foreach (var k in kiyafetler) k.Zipla();
        SesYoneticisi.Cal(Ses.Puan);
        yield return new WaitForSeconds(0.9f);
        if (siralandi != null) siralandi();
    }
}
