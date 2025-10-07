using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Mole : MonoBehaviour
{
    public gamecontrol gameController;
    public GameObject BeatenMole;
    public int id;
    public TextMeshProUGUI scoreText;
    public static int score = 0;
    private bool isBeaten = false; // 防止重复点击

    void Start()
    {
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        gameController = GameObject.FindObjectOfType<gamecontrol>();
        Destroy(gameObject, 3f); // 3秒后自动消失（如果没被点击）
    }

    private void OnMouseDown()
    {
        score++;
        scoreText.text = "Score:" + score;

        if (isBeaten) return; // 防止重复点击
        isBeaten = true;

        GameObject beatenMoleInstance = Instantiate(BeatenMole, transform.position, Quaternion.identity);
        Destroy(beatenMoleInstance, 0.1f); // 1秒后销毁被打的地鼠效果

        // 销毁当前地鼠
        Destroy(gameObject);

        // 通知gamecontrol清理地洞状态
        if (gameController != null)
        {
            gameController.MoleDestroyed(id);
        }
    }
}