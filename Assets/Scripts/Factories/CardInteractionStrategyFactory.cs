using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 卡牌交互策略工厂 - 通过扁平化字典映射实现 O(1) 查找
/// Key 格式："大类" 或 "大类_子类"（如 "Action_Attack"）
/// </summary>
public static class CardInteractionStrategyFactory
{
    private static readonly Dictionary<string, ICardInteraction> strategyMap = new Dictionary<string, ICardInteraction>
    {
        { "Action_Attack", new AttackOnEnemyInteraction() },
        { "Action_Heal", new HealSelfInteraction() },
        { "Action_Move", new ActionUseOnlyInteraction(ActionType.Move, "Player used Move Card") },
        { "Action_Equip", new ActionUseOnlyInteraction(ActionType.Equip, "Player used Equip Card") },
    };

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

        string key = BuildStrategyKey(sourceCard);
        if (strategyMap.TryGetValue(key, out var strategy))
        {
            return strategy;
        }

        Debug.LogWarning($"[StrategyFactory] 未找到任何匹配的策略 - Key: {key}, 卡牌: {sourceCard.CardName}");
        return null;
    }
    
    /// <summary>
    /// 构建策略 Key（优先使用细分类型）
    /// </summary>
    private static string BuildStrategyKey(Card sourceCard)
    {
        if (sourceCard is ActionCard actionCard)
        {
            return $"Action_{actionCard.Data.ActionType}";
        }

        return sourceCard.Category.ToString();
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
