using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public TextMeshProUGUI statsText;

    void Update()
    {
        if (SaveManager.Instance != null && SaveManager.Instance.CurrentData != null)
        {
            var data = SaveManager.Instance.CurrentData;
            statsText.text = $"Gold: {data.totalGold} | Fish Count: {data.totalCatches} ";
        }
    }
}