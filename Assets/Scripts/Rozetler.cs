using UnityEngine;

public class Rozetler : MonoBehaviour
{
    public RozetKarti[] kartlar;

    void OnEnable()
    {
        foreach (var kart in kartlar) kart.Goster(Kayit.RozetVar(kart.id));
    }
}
