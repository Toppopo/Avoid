using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class timer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;
    [SerializeField]float startSecound = 60f;
    [SerializeField]float secound = 0f;

    private void Update()
    {
        StartTimer();
        ShowTimer();
        GameFinish();
    }

    void StartTimer()
    {
        secound = startSecound - (int)Time.time;
        if (secound < 0) secound = 0;
    }
    void ShowTimer()
    {
        text.text = "0 : " + secound.ToString();
    }

    void GameFinish()
    {
        if (secound <= 0)
        {
            SceneManager.LoadScene("clear");
        }
    }
}
