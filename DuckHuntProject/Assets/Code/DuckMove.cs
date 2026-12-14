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
            ScoreManager scoreManager =
            FindAnyObjectByType<ScoreManager>();

            scoreManager.AddScore(10);

            Destroy(gameObject);
        }
    }










}
