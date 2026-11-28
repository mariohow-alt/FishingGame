using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CatchResultUI : MonoBehaviour
{
    public Image fishImage;
    public TextMeshProUGUI fishNameText;
    public TextMeshProUGUI fishSizeText;

    private System.Action onCloseCallback;

    public void ShowResult(FishData fish, System.Action onClose)
    {
        gameObject.SetActive(true);

        // 如果还没画美术，或者 FishData 里没填图，就显示一个白块
        fishImage.sprite = fish.fishSprite;
        fishImage.color = fish.fishSprite != null ? Color.white : Color.gray;

        fishNameText.text = fish.fishName;
        fishSizeText.text = $"Size: {fish.fishSize} ";

        onCloseCallback = onClose;
    }

    // 绑定给“收入图鉴”按钮
    public void OnConfirmClicked()
    {
        gameObject.SetActive(false);
        onCloseCallback?.Invoke(); // 通知钓鱼管理器，玩家点过确认了
    }
}