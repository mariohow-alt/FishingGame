using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class TimingMiniGame : MiniGameBase
{
    public RectTransform movingCursor; // 一个可以在条上移动的 UI 光标
    public RectTransform hitZone;      // 目标判定区
    public float baseSpeed = 200f;     // 基础速度

    private float speed;
    private bool isMovingRight = true;
    private bool isPlaying = false;
    private float zoneHalfWidth;

    public override void Setup(FishData fish)
    {
        isPlaying = true;
        // 鱼越大，光标移动越快（难度越高）
        speed = baseSpeed * (1f + fish.fishSize * 0.5f);

        // 鱼越大，判定区越窄（难度越高）
        zoneHalfWidth = hitZone.rect.width / 2f;
        hitZone.sizeDelta = new Vector2(Mathf.Max(30f, 120f - fish.fishSize * 30f), hitZone.sizeDelta.y);
    }

    void Update()
    {
        if (!isPlaying) return;

        // 1. 光标来回移动
        if (isMovingRight)
        {
            movingCursor.anchoredPosition += Vector2.right * speed * Time.deltaTime;
            if (movingCursor.anchoredPosition.x >= 300f) isMovingRight = false;
        }
        else
        {
            movingCursor.anchoredPosition += Vector2.left * speed * Time.deltaTime;
            if (movingCursor.anchoredPosition.x <= -300f) isMovingRight = true;
        }

        // 2. 玩家按下空格键判定
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // 计算光标和目标区域的距离
            float distance = Mathf.Abs(movingCursor.anchoredPosition.x - hitZone.anchoredPosition.x);
            bool success = distance <= zoneHalfWidth;

            isPlaying = false;
            EndGame(success);
        }
    }
}