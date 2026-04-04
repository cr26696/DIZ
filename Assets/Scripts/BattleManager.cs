using UnityEngine;

/// <summary>
/// 战斗管理器 - 监听战斗事件并处理战斗逻辑
/// </summary>
public class BattleManager : MonoBehaviour
{
    private void OnEnable()
    {
        // 订阅战斗结束事件
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnBattleEnded += HandleBattleEnded;
        }
    }

    private void OnDisable()
    {
        // 取消订阅，防止内存泄漏
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnBattleEnded -= HandleBattleEnded;
        }
    }

    /// <summary>
    /// 处理战斗结束事件
    /// </summary>
    private void HandleBattleEnded(GameManager.BattleResult result)
    {
        Debug.Log($"[战斗管理器] 收到战斗结束事件：{result}");
        
        switch (result)
        {
            case GameManager.BattleResult.Victory:
                OnVictory();
                break;
            case GameManager.BattleResult.Defeat:
                OnDefeat();
                break;
        }
    }

    /// <summary>
    /// 玩家获胜时的处理逻辑
    /// </summary>
    private void OnVictory()
    {
        Debug.Log("🎉 恭喜获胜！执行胜利逻辑...");
        
        // TODO: 在这里添加胜利后的逻辑
        // 例如：
        // 1. 显示胜利界面
        // 2. 发放奖励
        // 3. 进入下一关
        // 4. 播放胜利动画/音乐
        
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("胜利！获得奖励：金币 x100");
        }
    }

    /// <summary>
    /// 玩家失败时的处理逻辑
    /// </summary>
    private void OnDefeat()
    {
        Debug.Log("💀 战斗失败，执行失败逻辑...");
        
        // TODO: 在这里添加失败后的逻辑
        // 例如：
        // 1. 显示失败界面
        // 2. 扣除资源
        // 3. 返回主菜单
        // 4. 播放失败动画/音乐
        
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("失败！生命已耗尽...");
        }
    }
}