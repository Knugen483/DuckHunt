using UnityEngine;
using TMPro;
public class HighscoreManager : MonoBehaviour
{
    public TMP_Text highscoreText;

    int highscore;

    void Start()
    {
        highscore = PlayerPrefs.GetInt("Highscore", 0);

        highscoreText.text = "Highscore: " + highscore;
    }

    public void CheckHighscore(int score)
    {
        if (score > highscore)
        {
            highscore = score;

            PlayerPrefs.SetInt("Highscore", highscore);

            highscoreText.text = "Highscore: " + highscore;
        }
    }
 
}


