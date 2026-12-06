using UnityEngine;

public class Ripple : MonoBehaviour
{
    [Header("扩散参数")]
    public float expandSpeed = 1.5f;    // 扩散变大速度（觉得不够大就调大）
    public float fadeSpeed = 1.2f;      // 变透明速度（调到 1~2 之间比较自然）

    [Header("动画帧 (可选)")]
    public Sprite[] frames;             // 把你画的 ripple_0, 1, 2 拖进这个数组
    public float frameRate = 0.1f;      // 每帧停留时间

    private SpriteRenderer sr;
    private float timer = 0f;
    private int currentFrame = 0;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        // 如果拖了序列帧进来，初始显示第一帧
        if (frames != null && frames.Length > 0)
        {
            sr.sprite = frames[0];
        }
    }

    void Update()
    {
        // 1. 播放序列帧动画
        if (frames != null && frames.Length > 1)
        {
            timer += Time.deltaTime;
            if (timer >= frameRate)
            {
                timer = 0;
                currentFrame = (currentFrame + 1) % frames.Length;
                sr.sprite = frames[currentFrame];
            }
        }

        // 2. 水波向外扩散（慢慢变大）
        transform.localScale += Vector3.one * expandSpeed * Time.deltaTime;

        // 3. 慢慢变透明
        if (sr != null)
        {
            Color c = sr.color;
            c.a -= fadeSpeed * Time.deltaTime;
            sr.color = c;

            // 完全透明后销毁物体
            if (c.a <= 0f)
            {
                Destroy(gameObject);
            }
        }
    }
}