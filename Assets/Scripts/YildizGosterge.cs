using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class YildizGosterge : MonoBehaviour
{
    public Image[] yildizlar;
    public Sprite dolu;
    public Sprite bos;

    public void Goster(int sayi, bool animasyonlu)
    {
        StopAllCoroutines();
        for (int i = 0; i < yildizlar.Length; i++)
        {
            yildizlar[i].sprite = i < sayi && !animasyonlu ? dolu : bos;
            yildizlar[i].transform.localScale = Vector3.one;
        }
        if (animasyonlu) StartCoroutine(Doldur(sayi));
    }

    IEnumerator Doldur(int sayi)
    {
        for (int i = 0; i < sayi && i < yildizlar.Length; i++)
        {
            yield return new WaitForSecondsRealtime(0.35f);
            yildizlar[i].sprite = dolu;
            SesYoneticisi.Cal(Ses.Puan);
            float t = 0;
            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / 0.3f;
                float s = 1f + 0.5f * Mathf.Sin(Mathf.Clamp01(t) * Mathf.PI);
                yildizlar[i].transform.localScale = Vector3.one * s;
                yield return null;
            }
            yildizlar[i].transform.localScale = Vector3.one;
        }
    }
}
