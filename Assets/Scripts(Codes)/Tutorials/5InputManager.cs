using UnityEngine;

public class InputManager : MonoBehaviour
{
    [SerializeField]private GameObject _spharegameobject;
     
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T))
        {
            _spharegameobject.SetActive(true);
        }
        else if (Input.GetKeyDown(KeyCode.Y))
        {
            _spharegameobject.SetActive(false);
        }
    }
}
