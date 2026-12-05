using UnityEngine;
using System.Collections;

public class Bobber : MonoBehaviour
{
    [Header("水波纹特效")]
    public GameObject ripplePrefab;

    private bool isWaiting = false;
    private Vector3 waterPos;

    // 抛竿抛物线动画
    public void CastTo(Vector3 startPos, Vector3 targetPos, float duration)
    {
        StartCoroutine(CastRoutine(startPos, targetPos, duration));
    }

    IEnumerator CastRoutine(Vector3 startPos, Vector3 targetPos, float duration)
    {
        float t = 0f;
        waterPos = targetPos;

        while (t < duration)
        {
            t += Time.deltaTime;
            float p = t / duration;

            // 线性插值计算当前位置
            Vector3 currentPos = Vector3.Lerp(startPos, targetPos, p);
            // 加上抛物线高度 (利用 Sin 波)
            currentPos.y += Mathf.Sin(p * Mathf.PI) * 2f;

            transform.position = currentPos;
            yield return null;
        }

        // 落水！
        transform.position = waterPos;

        // 生成水波纹
        if (ripplePrefab != null)
        {
            GameObject ripple = Instantiate(ripplePrefab, waterPos, Quaternion.identity);
            Destroy(ripple, 1f); // 1秒后销毁波纹
        }

        // 开始上下浮动
        isWaiting = true;
    }

    void Update()
    {
        if (isWaiting)
        {
            // 浮标在水面上做正弦波浮动
            float yOffset = Mathf.Sin(Time.time * 5f) * 0.05f;
            transform.position = waterPos + new Vector3(0, yOffset, 0);
        }
    }

    // 鱼咬钩时，浮标猛地下沉
    public void Bite()
    {
        isWaiting = false;
        transform.position = waterPos - new Vector3(0, 0.3f, 0);
    }
}