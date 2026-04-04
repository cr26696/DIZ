using UnityEngine;

/// <summary>
/// 通用单卡交互 - 处理行动卡的通用逻辑（兜底策略）
/// </summary>
public class GenericSingleCardInteraction : ICardInteraction, ICardValidator
{
    public bool CanInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为行动卡
        if (!(sourceCard is ActionCard actionCard))
            return false;

        // 检查目标卡牌是否为空（行动卡不需要目标）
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
            Debug.LogError("[GenericSingleCardInteraction] 尝试执行无效的行动交互！");
            return;
        }

        var actionCard = sourceCard as ActionCard;

        Debug.Log($"[GenericSingleCardInteraction] 消耗 {actionCard.Data.ApCost} AP，执行行动效果: {actionCard.Data.CardName}");
        
        // 消耗 AP（使用 GameManager）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-actionCard.Data.ApCost);
            
            // 立即刷新 UI 显示
            if (battleInfo.Instance != null)
            {
                battleInfo.Instance.UpdateAPText();
            }
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used {actionCard.Data.CardName}, consumed {actionCard.Data.ApCost} AP!");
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
