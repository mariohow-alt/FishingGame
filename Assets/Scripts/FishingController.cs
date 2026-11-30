using UnityEngine;
using TMPro;
using System.Collections;

public class FishingController : MonoBehaviour
{
    public TextMeshProUGUI statusText;
    public CatchResultUI catchResultPanel;

    [Header("鱼数据与UI池")]
    public FishData[] allFishTypes;
    public Transform canvasTransform; // 用来生成小游戏UI的父节点

    private bool isFishing = false;

    void Start()
    {
        statusText.text = "Press [Space] to Cast";
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isFishing)
        {
            StartCoroutine(FishingRoutine());
        }
    }

    IEnumerator FishingRoutine()
    {
        isFishing = true;
        statusText.text = "Casting...";
        yield return new WaitForSeconds(1f);

        statusText.text = "Waiting for bite...";
        yield return new WaitForSeconds(Random.Range(1.5f, 3.5f)); // 随机等待时间

        statusText.text = "Bite! Press SPACE!";

        // 随机选一条鱼
        FishData caughtFish = allFishTypes[Random.Range(0, allFishTypes.Length)];

        // 生成小游戏面板
        if (caughtFish.miniGamePrefab == null)
        {
            Debug.LogError($"<color=red>【配置错误】鱼种 {caughtFish.fishName} 没有配置小游戏预制体！</color>");
            statusText.text = "Error: No MiniGame";
            isFishing = false;
            yield break; // 终止这次钓鱼流程
        }

        GameObject miniGameObj = Instantiate(caughtFish.miniGamePrefab, canvasTransform);
        MiniGameBase miniGame = miniGameObj.GetComponent<MiniGameBase>();
        miniGame.Setup(caughtFish);

        // 等待小游戏结束
        bool result = false;
        bool gameEnded = false;
        miniGame.OnMiniGameEnded += (success) => {
            result = success;
            gameEnded = true;
        };

        yield return new WaitUntil(() => gameEnded);

        if (result)
        {
            statusText.text = "";

            if (SaveManager.Instance != null)
            {
                SaveManager.Instance.AddFishToCollection(caughtFish);
            }
            bool isPanelClosed = false;
            catchResultPanel.ShowResult(caughtFish, () => {
                isPanelClosed = true;
            });

            // 等待玩家点击“收入图鉴”
            yield return new WaitUntil(() => isPanelClosed);

            // （以后可以在这里把鱼存入图鉴数据或背包）

        }
        else
        {
            statusText.text = "It got away...";
            yield return new WaitForSeconds(2f);
        }
        statusText.text = "Press [Space] to Cast";
        isFishing = false;
    }
}