using UnityEngine;
using UnityEngine.InputSystem;

public class ShootScript : MonoBehaviour
{

    [SerializeField] Transform crosshair;
    [SerializeField] GameObject targetDuck;

    bool OverlappingDuck = false;


    private void Start()
    {
        Cursor.visible = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("duck"))
        {
            OverlappingDuck = true;
            targetDuck = collision.gameObject;
        }

    
        if (collision.gameObject.CompareTag("Gold_duck"))
        {
            OverlappingDuck = true;
            targetDuck = collision.gameObject;
        }
    
    
    
    }

    public void OnTriggerExit2D(Collider2D collision)
    {
        if (OverlappingDuck)
        {
            OverlappingDuck=false;
            targetDuck = null;
        }
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if(context.started && OverlappingDuck)
        {
            DestroyDuck();
            DestroyGold_duck();
        }
       

    }
    public void DestroyDuck()
    {
        
        ScoreManager scoreManager =
        FindAnyObjectByType<ScoreManager>();

        
        scoreManager.AddScore(10);
        
        Destroy(targetDuck);
    }

    public void DestroyGold_duck()
    {

        ScoreManager scoreManager =
        FindAnyObjectByType<ScoreManager>();


        scoreManager.AddScore(20);

        Destroy(targetDuck);
    }



    public void Update()
    {
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        mouseWorldPos.z = 0;
        crosshair.transform.position = mouseWorldPos;
        Vector2 direction = mouseWorldPos - transform.position;
        transform.right = direction;

    }




   



}
