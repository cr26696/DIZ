using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 卡牌交互策略工厂 - 通过扁平化字典映射实现 O(1) 查找
/// Key 格式："大类" 或 "大类_子类"（如 "Action_Attack"）
/// </summary>
public static class CardInteractionStrategyFactory
{
    // 扁平化策略表：Key = "大类_子类" 或 "大类"
    private static Dictionary<string, ICardInteraction> strategyMap;
    
    static CardInteractionStrategyFactory()
    {
        InitializeStrategies();
    }
    
    /// <summary>
    /// 初始化策略映射表
    /// </summary>
    private static void InitializeStrategies()
    {
        strategyMap = new Dictionary<string, ICardInteraction>
        {
            // ========== 第一层：大类默认策略 ==========
            { "Enemy", new DefaultEnemyInteraction() },
            { "Location", new DefaultLocationInteraction() },
            
            // ========== 第二层：ActionCard 细分策略 ==========
            { "Action_Attack", new AttackOnEnemyInteraction() },
            { "Action_Heal", new HealSelfInteraction() },
            { "Action_Move", new MoveActionInteraction() },
            { "Action_Equip", new EquipActionInteraction() },
        };
        
        Debug.Log($"[StrategyFactory] 已注册 {strategyMap.Count} 个交互策略");
    }
    
    /// <summary>
    /// 根据卡牌类型获取对应的交互策略
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可选）</param>
    /// <returns>匹配的交互策略，未找到返回 null</returns>
    public static ICardInteraction GetStrategy(Card sourceCard, Card targetCard = null)
    {
        if (sourceCard == null)
        {
            Debug.LogWarning("[StrategyFactory] 源卡牌为 null");
            return null;
        }
        
        // 构建策略 Key（优先使用细分类型）
        string key = BuildStrategyKey(sourceCard, targetCard);
        
        // 尝试精确匹配
        if (strategyMap.TryGetValue(key, out var strategy))
        {
            return strategy;
        }
        
        // 降级：尝试大类默认策略
        string fallbackKey = GetFallbackKey(sourceCard);
        if (strategyMap.TryGetValue(fallbackKey, out var fallbackStrategy))
        {
            Debug.Log($"[StrategyFactory] 未找到精确策略 '{key}'，使用降级策略 '{fallbackKey}'");
            return fallbackStrategy;
        }
        
        Debug.LogWarning($"[StrategyFactory] 未找到任何匹配的策略 - Key: {key}, 卡牌: {sourceCard.CardName}");
        return null;
    }
    
    /// <summary>
    /// 构建策略 Key（优先使用细分类型）
    /// </summary>
    private static string BuildStrategyKey(Card sourceCard, Card targetCard)
    {
        // 如果源卡牌是 ActionCard，使用 "Action_子类型" 格式
        if (sourceCard is ActionCard actionCard)
        {
            return $"Action_{actionCard.Data.ActionType}";
        }
        
        // 否则使用大类名称
        return sourceCard.Category.ToString();
    }
    
    /// <summary>
    /// 获取降级 Key（仅大类）
    /// </summary>
    private static string GetFallbackKey(Card card)
    {
        return card.Category.ToString();
    }
    
    /// <summary>
    /// （调试用）列出所有已注册的策略
    /// </summary>
    public static void ListRegisteredStrategies()
    {
        Debug.Log("===== 已注册的交互策略如下 =====");
        foreach (var kvp in strategyMap)
        {
            Debug.Log($"  Key: {kvp.Key,-20} => Strategy: {kvp.Value.GetType().Name}");
        }
        // Debug.Log("===========================");
    }
}
