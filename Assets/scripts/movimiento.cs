using UnityEngine;

public class movimiento : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    float y, i;
    Rigidbody2D rb;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        i = .1f;
        y = transform.position.y;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.DownArrow))
        {
            y -= i;
        }
        if (Input.GetKey(KeyCode.UpArrow))
        {
            y += i;
        }

        transform.position = new Vector3(transform.position.x, y + i, 0);
    }
}
