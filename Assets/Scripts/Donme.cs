using UnityEngine;

public class Donme : MonoBehaviour
{
    public float hiz = 20f;

    void Update()
    {
        transform.Rotate(0, 0, hiz * Time.unscaledDeltaTime);
    }
}
