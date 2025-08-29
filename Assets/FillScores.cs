using TMPro;
using UnityEngine;

public class FillScores : MonoBehaviour
{

    public TextMeshProUGUI endCountText;
    public TextMeshProUGUI highScoreText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int endCount = GameData.instance.endCount;
        endCountText.text = endCount.ToString();
        if(!PlayerPrefs.HasKey("highscore") || endCount > PlayerPrefs.GetInt("highscore"))
        {
            PlayerPrefs.SetInt("highscore", endCount);
            PlayerPrefs.Save();
        }
        highScoreText.text = PlayerPrefs.GetInt("highscore").ToString();
    }


}
