using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QTEMiniGame : MiniGameBase
{
    public TextMeshProUGUI arrowText;
    public Slider timeSlider;

    [Header("难度参数")]
    public float baseTime = 2f; // 基础反应时间
    private float timeLeft;
    private bool isPlaying = false;

    private KeyCode targetKey;
    private string[] arrowSymbols = { "↑", "↓", "←", "→" };
    private KeyCode[] arrowKeys = { KeyCode.UpArrow, KeyCode.DownArrow, KeyCode.LeftArrow, KeyCode.RightArrow };

    public override void Setup(FishData fish)
    {
        // 鱼越大，时间越短（例如 size 1=2秒，size 5=1秒）
        timeLeft = Mathf.Max(0.8f, baseTime - (fish.fishSize * 0.2f));

        // 随机选一个方向
        int randomIndex = Random.Range(0, 4);
        targetKey = arrowKeys[randomIndex];
        arrowText.text = arrowSymbols[randomIndex];

        timeSlider.maxValue = timeLeft;
        timeSlider.value = timeLeft;
        isPlaying = true;
    }

    void Update()
    {
        if (!isPlaying) return;

        // 倒计时减少
        timeLeft -= Time.deltaTime;
        timeSlider.value = timeLeft;

        // 时间耗尽，失败
        if (timeLeft <= 0f)
        {
            isPlaying = false;
            EndGame(false);
            return;
        }

        // 玩家按下了方向键
        if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.DownArrow) ||
            Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            // 如果按对了
            if (Input.GetKeyDown(targetKey))
            {
                isPlaying = false;
                EndGame(true);
            }
            // 按错了直接失败
            else
            {
                isPlaying = false;
                EndGame(false);
            }
        }
    }
}