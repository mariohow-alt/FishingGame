using System.Collections.Generic;
using UnityEngine;

// 1. 记录单条鱼的信息
[System.Serializable]
public class FishRecord
{
    public string fishName;
    public int fishSize;
    public int count; // 这种鱼钓到了几条

    public FishRecord(string name, int size)
    {
        fishName = name;
        fishSize = size;
        count = 1;
    }
}

// 2. 总的游戏存档
[System.Serializable]
public class GameSaveData
{
    public int totalGold = 0;
    public int totalCatches = 0; // 总共钓了多少条
    public List<FishRecord> collection = new List<FishRecord>();
}