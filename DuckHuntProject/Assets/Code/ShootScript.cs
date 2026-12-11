using UnityEngine;
using UnityEngine.InputSystem;

public class ShootScript : MonoBehaviour
{

    [SerializeField] Transform crosshair;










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
