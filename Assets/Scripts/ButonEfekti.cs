using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButonEfekti : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerClickHandler
{
    public void OnPointerDown(PointerEventData e)
    {
        transform.localScale = Vector3.one * 0.94f;
    }

    public void OnPointerUp(PointerEventData e)
    {
        transform.localScale = Vector3.one;
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (GetComponent<Button>().interactable) SesYoneticisi.Cal(Ses.Tik);
    }
}
