using UnityEngine;
using UnityEngine.UI;

public class MashingMiniGame : MiniGameBase
{
    public Slider progressSlider;

    [Header("难度参数")]
    public float maxTime = 3f;         // 限制时间
    public float progressPerPress = 5f; // 每按一次增加多少进度

    private float currentProgress = 0f;
    private float timer;
    private FishData currentFish;
    private bool isPlaying = false;

    public override void Setup(FishData fish)
    {
        currentFish = fish;
        timer = maxTime;
        currentProgress = 0f;
        progressSlider.value = 0f;
        isPlaying = true;

        // 根据鱼的大小调整难度：鱼越大，按一下加的进度越少
        progressPerPress = Mathf.Max(2f, 10f - fish.fishSize * 2f);
    }

    void Update()
    {
        if (!isPlaying) return;

        // 倒计时
        timer -= Time.deltaTime;

        // 按下空格键增加进度
        if (Input.GetKeyDown(KeyCode.Space))
        {
            currentProgress += progressPerPress;
            progressSlider.value = currentProgress;

            if (currentProgress >= 100f)
            {
                isPlaying = false;
                EndGame(true); // 成功
                return;
            }
        }

        // 时间耗尽，失败
        if (timer <= 0f)
        {
            isPlaying = false;
            EndGame(false); // 失败
        }
    }
}