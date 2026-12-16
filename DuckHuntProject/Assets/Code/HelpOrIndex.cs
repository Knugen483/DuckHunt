using UnityEngine;
using UnityEngine.SceneManagement;

public class HelpOrIndex : MonoBehaviour
{
    public void Helps()
    {
        SceneManager.LoadScene("Help");

    }
    public void Indexs()
    {
        SceneManager.LoadScene("Index");
    }
}
