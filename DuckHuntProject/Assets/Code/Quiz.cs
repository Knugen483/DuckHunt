using UnityEngine;

public class Quiz : MonoBehaviour
{



     public void QuitGame()
     {
        Application.Quit();
        Debug.Log("Game is exiting");
        //Just to make sure its working
     }
}