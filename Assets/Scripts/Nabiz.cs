using UnityEngine;

public class Nabiz : MonoBehaviour
{
    public float oran = 0.05f;
    public float hiz = 3f;

    void Update()
    {
        transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.unscaledTime * hiz) * oran);
    }
}
