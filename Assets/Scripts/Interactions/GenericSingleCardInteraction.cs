using UnityEngine;

/// <summary>
/// 通用单卡交互 - 处理行动卡的通用逻辑
/// </summary>
public class GenericSingleCardInteraction : ICardInteraction, ICardValidator
{
    public bool CanInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为行动卡
        if (sourceCard.cardType != Card.CardType.Action)
        {
            return false;
        }

        // 检查目标卡牌是否为空（行动卡不需要目标）
        if (targetCard != null)
        {
            return false;
        }

        // 检查玩家AP是否足够
        if (GameManager.Instance == null || GameManager.Instance.playerAP < sourceCard.apCost)
        {
            return false;
        }

        // 验证通过
        return Validate(sourceCard, targetCard);
    }

    public void ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!CanInteract(sourceCard, targetCard))
        {
            Debug.LogError("尝试执行无效的行动交互！");
            return;
        }

        Debug.Log($"【行动牌】消耗 {sourceCard.apCost} AP，执行行动效果！");
        
        // 消耗 AP（使用 GameManager）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-sourceCard.apCost);
            
            // 立即刷新 UI 显示
            if (battleInfo.Instance != null)
            {
                battleInfo.Instance.UpdateAPText();
            }
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Action Card, consumed {sourceCard.apCost} AP!");
        }
    }

    public bool Validate(Card sourceCard, Card targetCard = null)
    {
        // 检查AP是否足够
        if (GameManager.Instance != null)
        {
            return GameManager.Instance.playerAP >= sourceCard.apCost;
        }
        return false;
    }

    public string GetValidationErrorMessage(Card card = null)
    {
        int currentAP = GameManager.Instance != null ? GameManager.Instance.playerAP : 0;
        int apCost = card != null ? card.apCost : 0;
        return $"Not enough AP! Need {apCost}, but only have {currentAP}.";
    }
}