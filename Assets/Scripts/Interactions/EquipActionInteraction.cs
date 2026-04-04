using UnityEngine;

/// <summary>
/// 装备行动交互策略（占位符，可根据需求扩展）
/// </summary>
public class EquipActionInteraction : ICardInteraction
{
    public bool validateInteract(Card sourceCard, Card targetCard = null)
    {
        if (!(sourceCard is ActionCard actionCard))
            return false;
        
        if (actionCard.Data.ActionType != ActionType.Equip)
            return false;
        
        // TODO: 添加装备逻辑的验证条件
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
        
        // TODO: 执行装备逻辑
        
        Debug.Log($"[EquipActionInteraction] 执行装备行动: {actionCard.Data.CardName}, 装备ID: {actionCard.Data.EquipmentId}");
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Equip Card: {actionCard.Data.CardName}");
        }
        
        return true;
    }
}
