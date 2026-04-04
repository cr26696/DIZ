using UnityEngine;

/// <summary>
/// 移动行动交互策略（占位符，可根据需求扩展）
/// </summary>
public class MoveActionInteraction : ICardInteraction
{
    public bool validateInteract(Card sourceCard, Card targetCard = null)
    {
        if (!(sourceCard is ActionCard actionCard))
            return false;
        
        if (actionCard.Data.ActionType != ActionType.Move)
            return false;
        
        // TODO: 添加移动逻辑的验证条件
        return true;
    }
    
    public bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        var actionCard = sourceCard as ActionCard;
        
        // 消耗 AP
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-actionCard.Data.ApCost);
        }
        
        // TODO: 执行移动逻辑
        
        Debug.Log($"[MoveActionInteraction] 执行移动行动: {actionCard.Data.CardName}");
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Move Card: {actionCard.Data.CardName}");
        }
        
        return true;
    }
}
