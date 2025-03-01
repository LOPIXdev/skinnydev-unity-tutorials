using UnityEngine;

public class ComponenetTestScript : MonoBehaviour
{
    [SerializeField] private Rigidbody _rigidbody;
    private Collider _spharecollider;

    private void Awake()
    {
        // Eðer _rigidbody'ye Inspector'dan atama yapýlmadýysa, otomatik olarak Rigidbody bileþenini al.
        if (_rigidbody == null)
        {
            _rigidbody = GetComponent<Rigidbody>(); //sürükle býrak yerine kodla scriptin içine rigidbody compenentini entegre edebilirsin
        }
        _spharecollider = GetComponent<Collider>();
    }
    private void Start()
    {
        _rigidbody.useGravity = false;
    }

}
