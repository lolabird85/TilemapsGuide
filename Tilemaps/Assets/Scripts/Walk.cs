using UnityEngine;

public class Walk : MonoBehaviour
{
    private int _speed = 5;
    private Rigidbody2D _rb;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
    }
    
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

        if (Input.GetKey(KeyCode.Space))
        {
            _rb.AddForce(Vector2.up, ForceMode2D.Impulse);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Damage"))
        {
            transform.position = Vector3.zero;
        }
    }
}
