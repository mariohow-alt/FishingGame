using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FishDetailUI : MonoBehaviour
{
    public Image bigFishImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI descText;

    public void ShowDetail(FishData fish, int count)
    {
        gameObject.SetActive(true);

        bigFishImage.sprite = fish.fishSprite;
        nameText.text = fish.fishName;

        // 根据鱼的大小给出一个简单的描述
        string sizeDesc = fish.fishSize >= 3 ? "A rare giant!":"A common fish.";
        descText.text = $"Size:{fish.fishSize}\nFish Count: {count} \n{sizeDesc}";
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }
}