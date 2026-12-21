using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Konfeti : MonoBehaviour
{
    public Sprite[] parcalar;
    public Color[] renkler;
    public int adet = 60;
    public float sure = 2.5f;

    public void Patlat()
    {
        var alan = (RectTransform)transform;
        for (int i = 0; i < adet; i++)
        {
            var go = new GameObject("Parca", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(alan, false);
            var img = go.GetComponent<Image>();
            img.sprite = parcalar[Random.Range(0, parcalar.Length)];
            img.color = renkler[Random.Range(0, renkler.Length)];
            img.raycastTarget = false;
            float boyut = Random.Range(28f, 70f);
            img.rectTransform.sizeDelta = new Vector2(boyut, boyut);
            StartCoroutine(Dus(img, alan.rect));
        }
    }

    IEnumerator Dus(Image img, Rect alan)
    {
        var rt = img.rectTransform;
        Vector2 konum = new Vector2(Random.Range(alan.xMin, alan.xMax), alan.yMax + Random.Range(20f, 400f));
        Vector2 hiz = new Vector2(Random.Range(-120f, 120f), Random.Range(-700f, -350f));
        float donme = Random.Range(-360f, 360f);
        float gecen = 0;
        Color renk = img.color;
        while (gecen < sure)
        {
            float dt = Time.unscaledDeltaTime;
            gecen += dt;
            konum += hiz * dt;
            konum.x += Mathf.Sin(gecen * 6f + konum.y * 0.01f) * 40f * dt;
            rt.anchoredPosition = konum;
            rt.Rotate(0, 0, donme * dt);
            renk.a = Mathf.Clamp01((sure - gecen) / 0.6f);
            img.color = renk;
            yield return null;
        }
        Destroy(img.gameObject);
    }
}
