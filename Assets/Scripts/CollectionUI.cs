using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class CollectionUI : MonoBehaviour
{
    [Header("UI 引用")]
    public Transform contentParent;    // 拖入 ScrollView 的 Content
    public GameObject fishCardPrefab;  // 拖入刚才做的 FishCard Prefab
    public FishData[] allFishDatabase; // 把 Project 里所有鱼的 FishData 拖进这个数组

    [Header("详情面板")]
    public FishDetailUI detailPanel; // 👈 就是这行声明漏了！现在补上了

    void OnEnable()
    {
        // 每次面板被打开时，刷新图鉴列表
        RefreshUI();
    }

    public void RefreshUI()
    {
        foreach (Transform child in contentParent) Destroy(child.gameObject);
        if (SaveManager.Instance == null || SaveManager.Instance.CurrentData == null) return;
        var savedCollection = SaveManager.Instance.CurrentData.collection;

        foreach (var fishData in allFishDatabase)
        {
            GameObject cardObj = Instantiate(fishCardPrefab, contentParent);

            Image fishImage = cardObj.transform.Find("FishImage").GetComponent<Image>();
            TextMeshProUGUI nameText = cardObj.transform.Find("NameText").GetComponent<TextMeshProUGUI>();
            TextMeshProUGUI countText = cardObj.transform.Find("CountText").GetComponent<TextMeshProUGUI>();

            // 获取卡片上的 Button 组件（需要在 Unity 里给 Prefab 加上 Button）
            Button cardButton = cardObj.GetComponent<Button>();

            var record = savedCollection.Find(f => f.fishName == fishData.fishName);

            if (record != null)
            {
                // 已解锁
                fishImage.sprite = fishData.fishSprite;
                fishImage.color = fishData.fishSprite != null ? Color.white : Color.gray;
                nameText.text = fishData.fishName;
                countText.text = $"x {record.count}";

                // 只有解锁的鱼，点击才有反应
                if (cardButton != null)
                {
                    cardButton.interactable = true;
                    cardButton.onClick.AddListener(() => {
                            detailPanel.ShowDetail(fishData, record.count);
                    });
                }
            }
            else
            {
                // 未解锁
                fishImage.sprite = fishData.fishSprite;
                fishImage.color = new Color(0.1f, 0.1f, 0.1f, 1f);
                nameText.text = "???";
                countText.text = "Locked";

                // 未解锁的鱼，点击无效
                if (cardButton != null) cardButton.interactable = false;
            }
        }
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }
}