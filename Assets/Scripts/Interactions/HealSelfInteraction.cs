using UnityEngine;

/// <summary>
/// 自我治疗交互 - 处理治疗型行动卡的自我治疗逻辑
/// </summary>
public class HealSelfInteraction : ICardInteraction, ICardValidator
{
    public bool CanInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为行动卡且类型为治疗
        if (!(sourceCard is ActionCard actionCard))
            return false;
        
        if (actionCard.Data.ActionType != ActionType.Heal)
            return false;

        // 检查目标卡牌是否为空（自我治疗不需要目标）
        if (targetCard != null)
            return false;

        // 检查玩家AP是否足够
        if (GameManager.Instance == null || GameManager.Instance.playerAP < actionCard.Data.ApCost)
            return false;

        // 验证通过
        return Validate(sourceCard, targetCard);
    }

    public void ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!CanInteract(sourceCard, targetCard))
        {
            Debug.LogError("[HealSelfInteraction] 尝试执行无效的治疗交互！");
            return;
        }

        var actionCard = sourceCard as ActionCard;

        Debug.Log($"[HealSelfInteraction] 恢复 {actionCard.Data.HealValue} 点 HP！");
        
        // 消耗 AP 并恢复玩家 HP（使用 GameManager）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-actionCard.Data.ApCost);
            GameManager.Instance.UpdatePlayerHP(actionCard.Data.HealValue);
            
            // 立即刷新 UI 显示
            if (battleInfo.Instance != null)
            {
                battleInfo.Instance.UpdateAllText();
            }
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used {actionCard.Data.CardName}, restored {actionCard.Data.HealValue} HP!");
        }
    }

    public bool Validate(Card sourceCard, Card targetCard = null)
    {
        if (!(sourceCard is ActionCard actionCard))
            return false;
        
        // 检查AP是否足够
        if (GameManager.Instance != null)
        {
            return GameManager.Instance.playerAP >= actionCard.Data.ApCost;
        }
        return false;
    }

    public string GetValidationErrorMessage(Card card = null)
    {
        int currentAP = GameManager.Instance != null ? GameManager.Instance.playerAP : 0;
        int apCost = (card is ActionCard actionCard) ? actionCard.Data.ApCost : 0;
        return $"Not enough AP! Need {apCost}, but only have {currentAP}.";
    }
}