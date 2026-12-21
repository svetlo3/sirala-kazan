using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButonEfekti : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public float nabiz;

    float hedef = 1f;
    float olcek = 1f;

    void OnDisable()
    {
        hedef = olcek = 1f;
        transform.localScale = Vector3.one;
    }

    void Update()
    {
        olcek = Mathf.Lerp(olcek, hedef, Time.unscaledDeltaTime * 14f);
        float atis = nabiz > 0 ? 1f + Mathf.Sin(Time.unscaledTime * 3f) * nabiz : 1f;
        transform.localScale = Vector3.one * olcek * atis;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (GetComponent<Button>().interactable) hedef = 1.07f;
    }

    public void OnPointerExit(PointerEventData e)
    {
        hedef = 1f;
    }

    public void OnPointerDown(PointerEventData e)
    {
        hedef = 0.93f;
    }

    public void OnPointerUp(PointerEventData e)
    {
        hedef = 1f;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (GetComponent<Button>().interactable) SesYoneticisi.Cal(Ses.Tik);
    }
}
