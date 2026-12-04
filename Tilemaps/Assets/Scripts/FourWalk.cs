using UnityEngine;

public class FourWalk : MonoBehaviour
{
    private int _speed = 5;
        
    void Update()
    {
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Time.deltaTime * _speed * Vector3.left);
        }
    
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Time.deltaTime * _speed * Vector3.right);
        }
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Time.deltaTime * _speed * Vector3.up);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Time.deltaTime * _speed * Vector3.down);
        }
    }
}
