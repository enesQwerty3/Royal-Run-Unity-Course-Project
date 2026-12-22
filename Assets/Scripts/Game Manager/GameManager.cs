using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] TMP_Text TimeText;
    [SerializeField] GameObject GameOver;
    [SerializeField] float startTime = 20f;
    bool gameover = false;
    const string leftTimeString = "Time: ";
    float timeLeft;
    float fdt;
    void Start()
    {
        timeLeft = startTime;
        
    }

    // Update is called once per frame
    void Update()
    {
        CheckLeftTime();
    }

    void RestartLevel()
    {
        Time.fixedDeltaTime = fdt;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void HandleGameOver()
    {
        TimeText.text = leftTimeString  + "0.0";
        GameOver.SetActive(true);
        Time.timeScale = 0.3f;
        fdt = Time.fixedDeltaTime;
        Time.fixedDeltaTime *= Time.timeScale;
        gameover = true;
        Invoke("RestartLevel", 2f);
    }

    public void IncreaseTime(float value)
    {
        timeLeft+= value;
        UpdateTimeText(timeLeft);
    }
    void DecreaseTime(float value)
    {
        timeLeft -= value;
        UpdateTimeText(timeLeft);
    }

    void UpdateTimeText(float value)
    {
        TimeText.text = leftTimeString  + value.ToString("F1");
    }

    void CheckLeftTime()    //use in update function
    {
        if(timeLeft > 0f)
        {
            DecreaseTime(Time.deltaTime);
        }

        else
        {
            if(!gameover)
            {
                HandleGameOver();
            }
        }
    }

    public bool GetGameOver()
    {
        return gameover;
    }
}
