using UnityEngine;
using UnityEngine.InputSystem;

public class pelota : MonoBehaviour
{
    // Start is called once before the firs
    Rigidbody2D rb;
    Vector2 zero = new Vector2(0, 0);
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform.position = new Vector3(0, 0, 0);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(new Vector2(2f, -2f), ForceMode2D.Impulse);
        }
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("paredJ1"))
        {
            transform.position = new Vector3(0, 0, 0);
            rb.linearVelocity = zero;
            rb.angularVelocity = 0f;
        }

        if (collision.gameObject.CompareTag("paredJ2"))
        {
            transform.position = new Vector3(0, 0, 0);
            rb.linearVelocity = zero;
            rb.angularVelocity = 0f;
        }
    }
}
