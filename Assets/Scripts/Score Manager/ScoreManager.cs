using UnityEngine;
using TMPro;
public class ScoreManager : MonoBehaviour
{
    const int maxScore = 999999;
    [SerializeField] GameObject ScoreBoard;
    TMP_Text ScoreText;
    const string scoreboardText = "Score: ";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScoreText = ScoreBoard.gameObject.GetComponent<TMP_Text>();
    }

    public void UpdateScoreboard(int value)
    {
        if(value < maxScore)
            ScoreText.text = scoreboardText + value.ToString();
    }
}
