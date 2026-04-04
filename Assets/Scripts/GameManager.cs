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
    public int maxPlayerAP = 3;  // 玩家最大 AP（仅作为默认值，实际从 PlayerCard.Data.MaxAp 读取）
    
    [Header("Current Game State")]
    public GameState currentGameState = GameState.PlayerTurn;  // 当前游戏状态
    
    [Header("Battle Data")]
    // 敌人数据（待迁移至 EnemyCard）
    public int enemyHP = 20;
    public int enemyMaxHP = 20;
    
    [Header("Player Card Reference")]
    [Tooltip("玩家卡牌引用（自动查找或手动指定）")]
    private PlayerCard playerCard;

    /// <summary>
    /// 获取玩家卡牌实例
    /// </summary>
    public PlayerCard PlayerCard => playerCard;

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
    
    void Start()
    {
        // 查找玩家卡牌
        InitializePlayerCard();
    }
    
    /// <summary>
    /// 初始化玩家卡牌引用
    /// </summary>
    private void InitializePlayerCard()
    {
        playerCard = FindObjectOfType<PlayerCard>();
        
        if (playerCard == null)
        {
            Debug.LogWarning("[GameManager] 未找到 PlayerCard 实例，将使用旧的全局变量管理玩家数据");
        }
        else
        {
            Debug.Log($"[GameManager] 找到 PlayerCard: {playerCard.Data.CardName}, HP={playerCard.Data.CurrentHp}/{playerCard.Data.MaxHp}");
        }
    }

    #region Player Data Methods
    
    /// <summary>
    /// 更新玩家 HP（带边界检查）
    /// </summary>
    /// <param name="amount">变化量（正数增加，负数减少）</param>
    public void UpdatePlayerHP(int amount)
    {
        if (playerCard != null && playerCard.Data != null)
        {
            int oldHP = playerCard.Data.CurrentHp;
            playerCard.Data.CurrentHp += amount;
            
            Debug.Log($"玩家 HP 变更：{amount:+#;-#;0}, 当前 HP: {playerCard.Data.CurrentHp}/{playerCard.Data.MaxHp}");
            
            // 检测玩家是否战败
            if (playerCard.Data.CurrentHp == 0 && oldHP > 0)
            {
                Debug.Log("玩家 HP 归零，战斗失败！");
                TriggerBattleEnd(BattleResult.Defeat);
            }
            
            // 刷新UI（如果有CardView）
            CardView playerCardView = playerCard.GetComponent<CardView>();
            if (playerCardView != null)
            {
                playerCardView.Refresh(playerCard.Data);
            }
        }
        else
        {
            Debug.LogWarning("[GameManager] 未找到 PlayerCard，无法更新玩家 HP");
        }
    }
    
    /// <summary>
    /// 更新玩家 AP（带边界检查）
    /// </summary>
    /// <param name="amount">变化量（正数增加，负数减少）</param>
    public void UpdatePlayerAP(int amount)
    {
        if (playerCard != null && playerCard.Data != null)
        {
            playerCard.Data.CurrentAp += amount;
            Debug.Log($"玩家 AP 变更：{amount:+#;-#;0}, 当前 AP: {playerCard.Data.CurrentAp}/{playerCard.Data.MaxAp}");
        }
        else
        {
            Debug.LogWarning("[GameManager] 未找到 PlayerCard，无法更新玩家 AP");
        }
    }
    
    /// <summary>
    /// 设置玩家 HP 为指定值（带边界检查）
    /// </summary>
    public void SetPlayerHP(int value)
    {
        if (playerCard != null && playerCard.Data != null)
        {
            playerCard.Data.CurrentHp = value;
        }
        else
        {
            Debug.LogWarning("[GameManager] 未找到 PlayerCard，无法设置玩家 HP");
        }
    }
    
    /// <summary>
    /// 设置玩家 AP 为指定值（带边界检查）
    /// </summary>
    public void SetPlayerAP(int value)
    {
        if (playerCard != null && playerCard.Data != null)
        {
            playerCard.Data.CurrentAp = value;
        }
        else
        {
            Debug.LogWarning("[GameManager] 未找到 PlayerCard，无法设置玩家 AP");
        }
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
        //恢复玩家 AP 至最大值（使用 Clamp 确保数值合法）
        SetPlayerAP(maxPlayerAP);
        Debug.Log($"玩家 AP 已恢复至 {maxPlayerAP}");
        
        
        //切换游戏状态到敌人回合
        SetGameState(GameState.EnemyTurn);
        
        //更新 UI 显示
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdateAllText();
        }
        
        //添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry("回合结束");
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
        
        // 查找场景中所有敌人卡牌
        EnemyCard[] enemies = FindObjectsByType<EnemyCard>(FindObjectsSortMode.None);
        
        if (enemies == null || enemies.Length == 0)
        {
            Debug.LogWarning("[GameManager] 未找到任何敌人卡牌");
            
            if (BattleLogPanel.Instance != null)
            {
                BattleLogPanel.Instance.AddLogEntry("No enemies found.");
            }
            
            EndEnemyTurn();
            return;
        }
        
        Debug.Log($"[GameManager] 共 {enemies.Length} 个敌人，开始执行攻击");
        
        // 每个敌人对玩家进行攻击
        int totalDamage = 0;
        foreach (var enemy in enemies)
        {
            if (enemy != null && enemy.Data != null)
            {
                int damage = enemy.Data.Attack;
                totalDamage += damage;
                
                Debug.Log($"[GameManager] 敌人 {enemy.Data.CardName} 造成 {damage} 点伤害");
                
                // 添加战斗日志
                if (BattleLogPanel.Instance != null)
                {
                    BattleLogPanel.Instance.AddLogEntry($"{enemy.Data.CardName} 攻击 玩家 造成 {damage} 伤害!");
                }
            }
        }
        
        // 对所有敌人的总伤害进行处理
        if (totalDamage > 0)
        {
            UpdatePlayerHP(-totalDamage);
            
            if (BattleLogPanel.Instance != null)
            {
                BattleLogPanel.Instance.AddLogEntry($"Total damage taken: {totalDamage}");
            }
        }
        
        // 更新 UI
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdateAllText();
        }
        
        // 延迟后结束敌人回合
        Invoke(nameof(EndEnemyTurn), 0.5f);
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