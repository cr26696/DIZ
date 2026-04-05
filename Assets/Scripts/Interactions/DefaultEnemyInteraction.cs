using UnityEngine;

/// <summary>
/// 默认敌人卡交互策略（占位符，可根据需求扩展）
/// </summary>
public class DefaultEnemyInteraction : ICardInteraction
{
    public bool ValidateInteract(Card sourceCard, Card targetCard = null)
    {
        // 敌人卡通常作为目标，不作为源卡牌主动交互
        Debug.LogWarning("[DefaultEnemyInteraction] 敌人卡不应作为源卡牌发起交互");
        return false;
    }
    
    public bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        Debug.LogError("[DefaultEnemyInteraction] 尝试执行无效的敌人卡交互");
        return false;
    }
}
