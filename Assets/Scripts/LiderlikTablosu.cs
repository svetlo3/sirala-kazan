using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class SkorSatiri
{
    public GameObject satir;
    public Image zemin;
    public Text sira, isim, sure, puan, indirim;
    public Image madalya;
}

public class LiderlikTablosu : MonoBehaviour
{
    public SkorSatiri[] satirlar;

    public Font kalin, normal;
    public Color yaziRengi, birinciRengi, vurguRengi, zebraRengi;
    public Color altin, gumus, bronz;

    public void Goster(int vurgulu)
    {
        var skorlar = Kayit.Skorlar();
        int gorunen = Mathf.Clamp(skorlar.Count, 5, satirlar.Length);

        for (int i = 0; i < satirlar.Length; i++)
        {
            var s = satirlar[i];
            s.satir.SetActive(i < gorunen);
            if (i >= gorunen) continue;

            bool dolu = i < skorlar.Count;
            if (i == vurgulu) s.zemin.color = vurguRengi;
            else if (i % 2 == 0) s.zemin.color = zebraRengi;
            else s.zemin.color = Color.clear;

            bool madalyali = dolu && i < 3;
            if (s.madalya != null)
            {
                s.madalya.gameObject.SetActive(madalyali);
                if (madalyali) s.madalya.color = i == 0 ? altin : i == 1 ? gumus : bronz;
            }
            s.sira.text = madalyali ? "" : (i + 1) + ".";
            s.isim.text = dolu ? skorlar[i].isim : "---";
            s.sure.text = dolu ? Kayit.SureYaz(skorlar[i].sure) : "---";
            s.puan.text = dolu ? skorlar[i].puan.ToString() : "---";
            s.indirim.text = !dolu ? "---" : skorlar[i].indirim > 0 ? "%" + skorlar[i].indirim : "-";

            Color renk = i == 0 && dolu ? birinciRengi : yaziRengi;
            foreach (var t in new[] { s.sira, s.isim, s.sure, s.puan, s.indirim })
            {
                t.color = renk;
                t.font = i == vurgulu ? kalin : normal;
            }
        }
    }
}
