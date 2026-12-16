using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Kiyafet : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    public Image parilti;
    public Image aski;
    public Image govde;
    public GameObject etiket;
    public Text etiketYazisi;

    [HideInInspector] public int beden;
    [HideInInspector] public int yer;

    KiyafetSiralama siralama;
    RectTransform rt;
    Vector2 tutmaFarki;
    bool tutuluyor;
    Coroutine hareket;

    public Vector2 Konum
    {
        get { return rt.anchoredPosition; }
        set { rt.anchoredPosition = value; }
    }

    public void Kur(KiyafetSiralama s, BolumVerisi bolum, int bedenNo, float oran, float yerGenisligi)
    {
        siralama = s;
        beden = bedenNo;
        rt = (RectTransform)transform;
        name = bolum.bedenler[bedenNo];
        bool asili = bolum.duzen == Duzen.Aski;

        govde.sprite = bolum.gorsel;
        govde.color = bolum.renkler[bedenNo % bolum.renkler.Length];

        float enBoy = bolum.gorsel.rect.width / bolum.gorsel.rect.height;
        float h = bolum.yukseklik;
        float w = h * enBoy;
        if (w > yerGenisligi * 0.92f)
        {
            w = yerGenisligi * 0.92f;
            h = w / enBoy;
        }
        w *= oran;
        h *= oran;

        float askiBoyu = 0;
        aski.gameObject.SetActive(asili);
        if (asili)
        {
            float askiEni = w * 0.95f;
            askiBoyu = askiEni * aski.sprite.rect.height / aski.sprite.rect.width;
            Yerlestir(aski.rectTransform, true, new Vector2(0, 14), new Vector2(askiEni, askiBoyu));
        }

        rt.pivot = new Vector2(0.5f, asili ? 1f : 0f);
        Yerlestir(govde.rectTransform, asili, new Vector2(0, asili ? -askiBoyu * 0.55f : 0), new Vector2(w, h));
        Yerlestir(parilti.rectTransform, asili, new Vector2(0, asili ? 24 : -10), new Vector2(w + 30, h + askiBoyu * 0.6f + 30));
        rt.sizeDelta = new Vector2(w, h + askiBoyu * 0.55f);

        etiket.SetActive(bolum.etiketGoster);
        etiketYazisi.text = bolum.bedenler[bedenNo];
        Yerlestir((RectTransform)etiket.transform, asili, new Vector2(0, asili ? -askiBoyu * 0.55f - h - 10 : -60), new Vector2(150, 48));

        Sec(false);
    }

    static void Yerlestir(RectTransform r, bool ustten, Vector2 konum, Vector2 boyut)
    {
        float y = ustten ? 1f : 0f;
        r.anchorMin = r.anchorMax = new Vector2(0.5f, y);
        r.pivot = new Vector2(0.5f, y);
        r.anchoredPosition = konum;
        r.sizeDelta = boyut;
    }

    public void Sec(bool secili)
    {
        var c = parilti.color;
        c.a = secili ? 0.55f : 0f;
        parilti.color = c;
        transform.localScale = secili ? Vector3.one * 1.06f : Vector3.one;
    }

    public void Git(Vector2 hedef)
    {
        if (hareket != null) StopCoroutine(hareket);
        hareket = StartCoroutine(Kay(hedef));
    }

    IEnumerator Kay(Vector2 hedef)
    {
        Vector2 baslangic = Konum;
        float t = 0;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / 0.18f;
            float e = 1f - Mathf.Pow(1f - Mathf.Clamp01(t), 3f);
            Konum = Vector2.LerpUnclamped(baslangic, hedef, e);
            yield return null;
        }
        Konum = hedef;
        hareket = null;
    }

    public void Zipla()
    {
        StartCoroutine(ZiplaCo());
    }

    IEnumerator ZiplaCo()
    {
        float t = 0;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / 0.4f;
            transform.localScale = Vector3.one * (1f + 0.12f * Mathf.Sin(t * Mathf.PI));
            yield return null;
        }
        transform.localScale = Vector3.one;
    }

    Vector2 FareKonumu(PointerEventData e)
    {
        Vector2 nokta;
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)rt.parent, e.position, e.pressEventCamera, out nokta);
        return nokta;
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (!siralama.oynanabilir) return;
        siralama.SecimiBirak();
        tutuluyor = true;
        if (hareket != null)
        {
            StopCoroutine(hareket);
            hareket = null;
        }
        tutmaFarki = Konum - FareKonumu(e);
        transform.SetAsLastSibling();
        transform.localScale = Vector3.one * 1.06f;
        SesYoneticisi.Cal(Ses.Al);
    }

    public void OnDrag(PointerEventData e)
    {
        if (tutuluyor) Konum = FareKonumu(e) + tutmaFarki;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (!tutuluyor) return;
        tutuluyor = false;
        transform.localScale = Vector3.one;
        siralama.Birakildi(this);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (tutuluyor || e.dragging) return;
        siralama.Tiklandi(this);
    }
}
