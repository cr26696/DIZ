using UnityEngine;

/// <summary>
/// 自我治疗交互 - 处理治疗型行动卡的自我治疗逻辑
/// </summary>
public class HealSelfInteraction : ICardInteraction
{
    public bool validateInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为行动卡且类型为治疗
        if (!(sourceCard is ActionCard actionCard))
            return false;
        
        if (actionCard.Data.ActionType != ActionType.Heal)
            return false;

        // 检查目标卡牌：允许为空或目标为玩家卡牌
        if (targetCard != null && !(targetCard is PlayerCard))
            return false;

        // 检查玩家AP是否足够
        if (GameManager.Instance == null || GameManager.Instance.PlayerCard == null)
            return false;
        
        if (GameManager.Instance.PlayerCard.Data.CurrentAp < actionCard.Data.ApCost)
            return false;

        return true;
    }

    public bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        // 前置校验：确保交互合法
        if (!validateInteract(sourceCard, targetCard))
        {
            Debug.LogError("[HealSelfInteraction] 尝试执行无效的治疗交互！");
            return false;
        }

        var actionCard = sourceCard as ActionCard;

        Debug.Log($"[HealSelfInteraction] 恢复 {actionCard.Data.HealValue} 点 HP！");
        
        // 消耗 AP 并恢复玩家 HP（使用 GameManager）
        GameManager.Instance.UpdatePlayerAP(-actionCard.Data.ApCost);
        GameManager.Instance.UpdatePlayerHP(actionCard.Data.HealValue);
        
        // 立即刷新 UI 显示
        // if (battleInfo.Instance != null)
        // {
        //     battleInfo.Instance.UpdateAllText();
        // }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used {actionCard.Data.CardName}, restored {actionCard.Data.HealValue} HP!");
        }
        
        return true;
    }
}