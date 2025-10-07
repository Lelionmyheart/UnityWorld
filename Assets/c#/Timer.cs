using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Timer : MonoBehaviour
{
    public TextMeshProUGUI timerText;
    public float time = 10.0f;
    private bool canCountDown = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (canCountDown == true)
        {
            time -= Time.deltaTime;
            timerText.text = "Time:" + time.ToString("F1");
        }
    }
    public void CountDown(bool countDown)
    {
        this.canCountDown = countDown;
        if (!canCountDown)
        {
            time = 0;
            timerText.text = "Game Over";
        }
    }
}