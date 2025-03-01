using UnityEngine;

public class Test : MonoBehaviour
{
    int score;
    void Awake()
    {
        //awake metotu oyun baþlamadan önce çalýþýr. Mesela oyun baþlamadan önce skoru sýfýrlamak istiyorsak buradan yapabiliriz.
        //1 kere çalýþan bir metottur
        score = 0;
        Debug.Log("Awake"); //sadece konsolda çýkacak logu temsil eder, print ile ayný görevi görür
        TestMethod();
    }
    void Start()
    {
        //oyun baþlarken çalýþýr. burada da mesela skoru sýfýrlayaiblirsin. 1 kere çalýþan bir metottur.  
        score = 0;
        print("Start");
    }

    void Update()
    {
        
    }

    void FixedUpdate()
    {
        //daha çok fiziksel iþlemler için yapýlýr. Update den daha optimize edilmiþ bir metottur.
    }

    void LateUpdate()
    {
        //yukarýdaki iki update metotundan sonra çalýþan metottur. Ama güncel olarak çok kullanýlmayan bir metottur.
    }


    void TestMethod()
    {

    }
}
