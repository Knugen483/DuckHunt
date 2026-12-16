using UnityEngine;
using UnityEngine.InputSystem;

public class ShootScript : MonoBehaviour
{

    [SerializeField] Transform crosshair;
    [SerializeField] GameObject crosshairCollider;

    public void OnAttack(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            if (crosshairCollider.gameObject.CompareTag("duck")) ;
            {
                Debug.Log("duckattackable");
             }

            //if crosshair collider is overlapping the duck collider destroy duck.
        }

        if(context.canceled)
        {
            //Stöäng av colliderm
        }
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
