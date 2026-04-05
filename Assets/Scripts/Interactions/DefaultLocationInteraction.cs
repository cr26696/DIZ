using UnityEngine;

/// <summary>
/// 默认场景卡交互策略（占位符，可根据需求扩展）
/// </summary>
public class DefaultLocationInteraction : ICardInteraction
{
    public bool ValidateInteract(Card sourceCard, Card targetCard = null)
    {
        // 场景卡通常作为目标或独立使用
        Debug.LogWarning("[DefaultLocationInteraction] 场景卡交互逻辑待实现");
        return false;
    }
    
    public bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        Debug.LogError("[DefaultLocationInteraction] 尝试执行无效的场景卡交互");
        return false;
    }
}
