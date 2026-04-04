using UnityEngine;
using System;

/// <summary>
/// 游戏管理器 - 负责管理游戏回合、玩家状态等核心逻辑
/// </summary>
public class GameManager : MonoBehaviour
{
    /// <summary>
    /// 游戏状态枚举
    /// </summary>
    public enum GameState
    {
        None,           // 无状态
        PlayerTurn,     // 玩家回合
        EnemyTurn,      // 敌人回合
        GameOver        // 游戏结束
    }

    /// <summary>
    /// 战斗结果枚举
    /// </summary>
    public enum BattleResult
    {
        None,       // 无结果
        Victory,    // 玩家获胜
        Defeat      // 玩家失败（敌人获胜）
    }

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
    
    [Header("Current Game State")]
    public GameState currentGameState = GameState.PlayerTurn;  // 当前游戏状态
    
    [Header("Battle Data")]
    // 玩家数据
    public int playerHP = 10;
    public int playerMaxHP = 10;
    public int playerAP = 3;
    
    // 敌人数据
    public int enemyHP = 20;
    public int enemyMaxHP = 20;

    /// <summary>
    /// 战斗结束事件
    /// </summary>
    public event Action<BattleResult> OnBattleEnded;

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

    #region Player Data Methods
    
    /// <summary>
    /// 更新玩家 HP（带边界检查）
    /// </summary>
    /// <param name="amount">变化量（正数增加，负数减少）</param>
    public void UpdatePlayerHP(int amount)
    {
        int oldHP = playerHP;
        playerHP = Mathf.Clamp(playerHP + amount, 0, playerMaxHP);
        Debug.Log($"玩家 HP 变更：{amount:+#;-#;0}, 当前 HP: {playerHP}/{playerMaxHP}");
        
        // 检测玩家是否战败
        if (playerHP == 0 && oldHP > 0)
        {
            Debug.Log("玩家 HP 归零，战斗失败！");
            TriggerBattleEnd(BattleResult.Defeat);
        }
    }
    
    /// <summary>
    /// 更新玩家 AP（带边界检查）
    /// </summary>
    /// <param name="amount">变化量（正数增加，负数减少）</param>
    public void UpdatePlayerAP(int amount)
    {
        playerAP = Mathf.Clamp(playerAP + amount, 0, maxPlayerAP);
        Debug.Log($"玩家 AP 变更：{amount:+#;-#;0}, 当前 AP: {playerAP}/{maxPlayerAP}");
    }
    
    /// <summary>
    /// 设置玩家 HP 为指定值（带边界检查）
    /// </summary>
    public void SetPlayerHP(int value)
    {
        playerHP = Mathf.Clamp(value, 0, playerMaxHP);
    }
    
    /// <summary>
    /// 设置玩家 AP 为指定值（带边界检查）
    /// </summary>
    public void SetPlayerAP(int value)
    {
        playerAP = Mathf.Clamp(value, 0, maxPlayerAP);
    }
    
    #endregion
    
    #region Enemy Data Methods
    
    /// <summary>
    /// 更新敌人 HP（带边界检查）
    /// </summary>
    /// <param name="amount">变化量（正数增加，负数减少）</param>
    public void UpdateEnemyHP(int amount)
    {
        int oldHP = enemyHP;
        enemyHP = Mathf.Clamp(enemyHP + amount, 0, enemyMaxHP);
        Debug.Log($"敌人 HP 变更：{amount:+#;-#;0}, 当前 HP: {enemyHP}/{enemyMaxHP}");
        
        // 检测敌人是否被击败
        if (enemyHP == 0 && oldHP > 0)
        {
            Debug.Log("敌人 HP 归零，战斗胜利！");
            TriggerBattleEnd(BattleResult.Victory);
        }
    }
    
    /// <summary>
    /// 设置敌人 HP 为指定值（带边界检查）
    /// </summary>
    public void SetEnemyHP(int value)
    {
        enemyHP = Mathf.Clamp(value, 0, enemyMaxHP);
    }
    
    #endregion

    /// <summary>
    /// 触发战斗结束事件
    /// </summary>
    private void TriggerBattleEnd(BattleResult result)
    {
        // 如果游戏已经结束，不再重复触发
        if (currentGameState == GameState.GameOver)
        {
            return;
        }
        
        // 切换到游戏结束状态
        SetGameState(GameState.GameOver);
        
        // 触发事件
        OnBattleEnded?.Invoke(result);
        
        // 记录战斗日志
        string logMessage = result switch
        {
            BattleResult.Victory => "🎉 战斗胜利！你击败了敌人！",
            BattleResult.Defeat => "💀 战斗失败！你被打倒了...",
            _ => "战斗结束"
        };
        
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry(logMessage);
        }
    }

    /// <summary>
    /// 结束当前回合
    /// 恢复玩家 AP 至最大值，并触发相关事件
    /// </summary>
    public void EndTurn()
    {
        Debug.Log("【回合结束】正在处理回合结束逻辑...");
        
        // 1. 恢复玩家 AP 至最大值（使用 Clamp 确保数值合法）
        SetPlayerAP(maxPlayerAP);
        Debug.Log($"玩家 AP 已恢复至 {maxPlayerAP}");
        
        // 2. 回合结束时扣除 2 点 HP（边界检查确保不小于 0）
        UpdatePlayerHP(-2);
        Debug.Log($"回合结束，玩家受到 2 点伤害，当前 HP: {playerHP}");
        
        // 3. 切换游戏状态到敌人回合
        SetGameState(GameState.EnemyTurn);
        
        // 4. 更新 UI 显示
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdateAllText();
        }
        
        // 5. 添加战斗日志（英文）
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("Turn ended. Player AP restored to 3. Took 2 damage.");
        }
        
        // 6. 可以在这里添加其他回合结束逻辑
        // 例如：敌人行动、回合计数增加等
        OnTurnEnded();
    }

    /// <summary>
    /// 设置游戏状态
    /// </summary>
    /// <param name="newState">新的游戏状态</param>
    public void SetGameState(GameState newState)
    {
        GameState oldState = currentGameState;
        currentGameState = newState;
        
        Debug.Log($"游戏状态变更：{oldState} → {newState}");
        
        // 根据新状态触发相应逻辑
        switch (newState)
        {
            case GameState.PlayerTurn:
                OnPlayerTurnStart();
                break;
            case GameState.EnemyTurn:
                OnEnemyTurnStart();
                break;
            case GameState.GameOver:
                OnGameOver();
                break;
        }
    }

    /// <summary>
    /// 玩家回合开始时调用
    /// </summary>
    protected virtual void OnPlayerTurnStart()
    {
        Debug.Log("玩家回合开始");
        
        // 1. 恢复玩家 AP
        SetPlayerAP(maxPlayerAP);
        
        // 2. 发牌（每回合 3 张牌）
        if (CardDealer.Instance != null)
        {
            CardDealer.Instance.DealCardsForTurn();
        }
        else
        {
            Debug.LogWarning("CardDealer 未找到，无法发牌！");
        }
        
        // 3. 更新 UI
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdateAllText();
        }
        
        // 4. 添加战斗日志（英文）
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("Player turn started. Drew 3 cards.");
        }
    }

    /// <summary>
    /// 敌人回合开始时调用
    /// </summary>
    protected virtual void OnEnemyTurnStart()
    {
        Debug.Log("敌人回合开始");
        
        // TODO: 在这里添加敌人 AI 逻辑
        
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("Enemy turn started.");
        }
        
        // 模拟敌人回合结束（暂时用固定时间延迟，后续改为实际 AI 逻辑）
        Invoke(nameof(EndEnemyTurn), 0.2f);
    }

    /// <summary>
    /// 结束敌人回合，切换回玩家回合
    /// </summary>
    private void EndEnemyTurn()
    {
        Debug.Log("敌人回合结束，切换回玩家回合");
        
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("Enemy turn ended.");
        }
        
        // 切换回玩家回合（会触发 OnPlayerTurnStart 自动发牌）
        SetGameState(GameState.PlayerTurn);
    }

    /// <summary>
    /// 游戏结束时调用
    /// </summary>
    protected virtual void OnGameOver()
    {
        Debug.Log("游戏结束");
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("Game Over!");
        }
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