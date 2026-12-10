using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("要加载的游戏场景名称")]
    public string gameSceneName = "FishingGame"; // 👈 一定要改成你实际的游戏场景名字

    public void StartGame()
    {
        // 确保时间正常（防止从暂停状态返回主菜单时卡死）
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void QuitGame()
    {
        Debug.Log("游戏退出！");
#if UNITY_EDITOR
        // 在编辑器里运行这段代码来停止播放
        UnityEditor.EditorApplication.isPlaying = false;
#else
        // 打包后的游戏里运行这段代码退出
        Application.Quit();
#endif
    }
}