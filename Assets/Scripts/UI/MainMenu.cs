using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    // 开始游戏按钮点击事件
    public void OnStartGameButtonClicked()
    {
        // 加载游戏场景
        SceneManager.LoadScene("testScene");
        SceneManager.UnloadSceneAsync("mainMenu");
    }
    // 退出游戏按钮点击事件
    public void OnLoadGameButtonClicked()
    {
        Debug.Log("加载游戏功能尚未实现，敬请期待！");
    }
    // 退出游戏按钮点击事件
    public void OnGameSettingButtonClicked()
    {
        Debug.Log("游戏设置功能尚未实现，敬请期待！");
    }
    // 退出游戏按钮点击事件
    public void OnQuitGameButtonClicked()
    {
        // 退出游戏
        Application.Quit();
    }
}