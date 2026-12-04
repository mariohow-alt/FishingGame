using UnityEngine;

public class FishBreathing : MonoBehaviour
{
    public float speed = 2f;        // 呼吸速度
    public float scaleAmount = 0.05f; // 缩放幅度（0.05就是放大5%）

    private Vector3 baseScale;

    void Start()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        // 利用 Sin 函数生成平滑的循环波
        float sinWave = Mathf.Sin(Time.unscaledTime * speed);

        // 如果不需要呼吸，或者处于暂停状态，这里用 unscaledTime 保证面板动画不受游戏暂停影响
        float currentScale = 1f + (sinWave * scaleAmount);
        transform.localScale = baseScale * currentScale;
    }

    void OnDisable()
    {
        // 面板关闭时恢复原状，防止下次打开时大小不对
        transform.localScale = baseScale;
    }
}