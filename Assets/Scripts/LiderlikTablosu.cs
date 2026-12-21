using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SkorSatiri
{
    public GameObject satir;
    public Image zemin;
    public Image sira;
    public Text siraYazisi, isim, sure, puan, indirim;
}

public class LiderlikTablosu : MonoBehaviour
{
    public RectTransform panel;
    public SkorSatiri[] satirlar;

    public Color altin, gumus, bronz, mavi;
    public Color satirRengi, yeniSatirRengi;

    public void Goster(int vurgulu)
    {
        var skorlar = Kayit.Skorlar();
        int gorunen = Mathf.Clamp(skorlar.Count, 5, satirlar.Length);
        panel.sizeDelta = new Vector2(panel.sizeDelta.x, 110 + gorunen * 50);

        for (int i = 0; i < satirlar.Length; i++)
        {
            var s = satirlar[i];
            s.satir.SetActive(i < gorunen);
            if (i >= gorunen) continue;

            bool dolu = i < skorlar.Count;
            Color derece = !dolu ? mavi : i == 0 ? altin : i == 1 ? gumus : i == 2 ? bronz : mavi;
            s.sira.color = derece;
            s.siraYazisi.text = (i + 1).ToString();

            Color zemin = i == vurgulu ? yeniSatirRengi : satirRengi;
            if (dolu && i < 3 && i != vurgulu) zemin = Color.Lerp(Color.white, derece, 0.35f);
            zemin.a = dolu ? 1f : 0.55f;
            s.zemin.color = zemin;

            s.isim.text = dolu ? skorlar[i].isim : "-";
            s.sure.text = dolu ? Kayit.SureYaz(skorlar[i].sure) : "-";
            s.puan.text = dolu ? skorlar[i].puan.ToString() : "-";
            s.indirim.text = !dolu ? "-" : skorlar[i].indirim > 0 ? "%" + skorlar[i].indirim : "-";
        }
    }
}
