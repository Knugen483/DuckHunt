using UnityEngine;

public class DuckMove : MonoBehaviour
{
    Rigidbody2D duckRb;


    [SerializeField] float moveSpeed;


    Vector2 moveVector;



    private void Start()
    {
       duckRb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        
        duckRb.linearVelocityX = transform.right.x * moveSpeed;


    }


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("crosshair"))
        {
            Destroy(gameObject);
        }
    }










}
