using UnityEngine;

public class EnableDisable : MonoBehaviour
{
    private void OnEnable()
    {
        //bu script aktif olduðunda çalýþan yer.
        print("Enabled");
    }
    private void OnDisable()
    {
        //bu script deaktif olduðu zaman burasý çalýþýr
        print("Disabled");
    }
}
