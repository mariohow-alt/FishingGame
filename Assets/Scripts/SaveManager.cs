using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance;

    public GameSaveData CurrentData;
    private string saveKey = "FishingGameSave";

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        LoadGame();
    }

    // 读档
    public void LoadGame()
    {
        if (PlayerPrefs.HasKey(saveKey))
        {
            string json = PlayerPrefs.GetString(saveKey);
            CurrentData = JsonUtility.FromJson<GameSaveData>(json);
        }
        else
        {
            // 如果没有存档，创建一个新档
            CurrentData = new GameSaveData();
        }
    }

    // 存档
    public void SaveGame()
    {
        string json = JsonUtility.ToJson(CurrentData);
        PlayerPrefs.SetString(saveKey, json);
        PlayerPrefs.Save();
        Debug.Log("游戏已保存！");
    }

    // 核心：当钓到一条鱼时，调用这个方法
    public void AddFishToCollection(FishData caughtFish)
    {
        CurrentData.totalCatches++;
        CurrentData.totalGold += caughtFish.fishSize * 10; // 比如：1级鱼卖10金币，3级卖30金币

        // 检查图鉴里有没有这种鱼
        FishRecord existingFish = CurrentData.collection.Find(f => f.fishName == caughtFish.fishName);

        if (existingFish != null)
        {
            existingFish.count++; // 钓到过，数量+1
        }
        else
        {
            // 第一次钓到，加进图鉴
            CurrentData.collection.Add(new FishRecord(caughtFish.fishName, caughtFish.fishSize));
        }

        SaveGame(); // 立刻写入存档
    }
}