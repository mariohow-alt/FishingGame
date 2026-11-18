using UnityEngine;

[CreateAssetMenu(fileName = "NewFish", menuName = "Fishing/FishData")]
public class FishData : ScriptableObject
{
    public string fishName = "新鱼种";
    public Sprite fishSprite; // 你的16x16像素图
    public int fishSize = 1;  // 大小(1=小鱼, 2=中鱼, 3=大鱼) -> 决定难度
    public GameObject miniGamePrefab; // 这条鱼对应的专属小游戏界面Prefab
}
