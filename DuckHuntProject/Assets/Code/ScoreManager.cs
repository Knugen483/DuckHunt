using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] int totalscore;
    public int score = 0;
    public TMP_Text scoreText;

    

    public void AddScore(int Score)
    {
        totalscore += Score;

        scoreText.text = "Score: " + totalscore.ToString();

    }
}



