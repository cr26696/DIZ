using UnityEngine;

/// <summary>
/// 自我治疗交互 - 处理支援卡的自我治疗逻辑
/// </summary>
/// //TODO 自动读取外部配置文件中的治疗数值和AP消耗
public class HealSelfInteraction : ICardInteraction, ICardValidator
{
    public bool CanInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为支援卡
        if (sourceCard.cardType != Card.CardType.Support)
        {
            return false;
        }

        // 检查目标卡牌是否为空（自我治疗不需要目标）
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
            Debug.LogError("尝试执行无效的治疗交互！");
            return;
        }

        Debug.Log($"【支援牌】恢复 {sourceCard.healValue} 点 HP！");
        
        // 消耗 AP 并恢复玩家 HP（使用 GameManager）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-sourceCard.apCost);
            GameManager.Instance.UpdatePlayerHP(sourceCard.healValue);
            
            // 立即刷新 UI 显示
            if (battleInfo.Instance != null)
            {
                battleInfo.Instance.UpdateAllText();
            }
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Support Card, restored {sourceCard.healValue} HP!");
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