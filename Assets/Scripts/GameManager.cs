using UnityEngine;

/// <summary>
/// 游戏管理器 - 负责管理游戏回合、玩家状态等核心逻辑
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    
    /// <summary>
    /// 单例实例
    /// </summary>
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                    Debug.LogError("GameManager 未找到！请确保场景中存在 GameManager 对象。");
                }
            }
            return _instance;
        }
    }

    [Header("Game Settings")]
    public int maxPlayerAP = 3;  // 玩家最大 AP
    
    void Awake()
    {
        // 单例模式：确保场景中只有一个 GameManager 实例
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
        // 可选：跨场景保持（如果需要的话）
        // DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 结束当前回合
    /// 恢复玩家 AP 至最大值，并触发相关事件
    /// </summary>
    public void EndTurn()
    {
        Debug.Log("【回合结束】正在处理回合结束逻辑...");
        
        // 1. 恢复玩家 AP 至最大值（使用 Clamp 确保数值合法）
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.playerAP = Mathf.Clamp(maxPlayerAP, 0, maxPlayerAP);
            battleInfo.Instance.UpdateAllText();
            Debug.Log($"玩家 AP 已恢复至 {maxPlayerAP}");
        }
        
        // 2. 回合结束时扣除 2 点 HP（边界检查确保不小于 0）
        if (battleInfo.Instance != null)
        {
            int hpDamage = 2;
            battleInfo.Instance.UpdatePlayerHP(-hpDamage);
            Debug.Log($"回合结束，玩家受到 {hpDamage} 点伤害，当前 HP: {battleInfo.Instance.playerHP}");
        }
        
        // 3. 添加战斗日志（英文）
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("Turn ended. Player AP restored to 3. Took 2 damage.");
        }
        
        // 4. 可以在这里添加其他回合结束逻辑
        // 例如：敌人行动、回合计数增加等
        OnTurnEnded();
    }

    /// <summary>
    /// 回合结束后的额外逻辑（可扩展）
    /// </summary>
    protected virtual void OnTurnEnded()
    {
        // 预留扩展点，子类可以重写此方法添加自定义逻辑
        Debug.Log("回合结束处理完成。");
    }
}