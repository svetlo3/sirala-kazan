using UnityEngine;

public class Suzulme : MonoBehaviour
{
    public float genlik = 15f;
    public float hiz = 1f;
    public float donme = 6f;
    public float faz;

    RectTransform rt;
    Vector2 baslangic;

    void Awake()
    {
        rt = (RectTransform)transform;
        baslangic = rt.anchoredPosition;
    }

    void Update()
    {
        float t = Time.unscaledTime * hiz + faz;
        rt.anchoredPosition = baslangic + new Vector2(Mathf.Cos(t * 0.7f) * genlik * 0.5f, Mathf.Sin(t) * genlik);
        rt.localRotation = Quaternion.Euler(0, 0, Mathf.Sin(t * 0.8f) * donme);
    }
}
