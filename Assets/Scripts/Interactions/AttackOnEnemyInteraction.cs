using UnityEngine;

/// <summary>
/// 攻击敌人交互 - 处理攻击卡对敌人的攻击逻辑
/// </summary>
public class AttackOnEnemyInteraction : ICardInteraction, ICardValidator
{
    public bool CanInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为攻击卡
        if (sourceCard.cardType != Card.CardType.Attack)
        {
            return false;
        }

        // 检查目标卡牌是否为敌人
        if (targetCard == null || !IsEnemyCard(targetCard))
        {
            return false;
        }

        // 检查玩家AP是否足够
        if (GameManager.Instance == null)
        {
            Debug.LogError("[AttackOnEnemyInteraction] GameManager.Instance为null");
            return false;
        }
        
        if (GameManager.Instance.playerAP < sourceCard.apCost)
        {
            Debug.LogWarning($"[AttackOnEnemyInteraction] AP不足 (需要: {sourceCard.apCost}, 当前: {GameManager.Instance.playerAP})");
            return false;
        }

        // 验证通过
        return Validate(sourceCard, targetCard);
    }

    public void ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!CanInteract(sourceCard, targetCard))
        {
            Debug.LogError("[AttackOnEnemyInteraction] 尝试执行无效的攻击交互！");
            return;
        }

        // 消耗 AP 并对敌人造成伤害（使用 GameManager）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-sourceCard.apCost);
            GameManager.Instance.UpdateEnemyHP(-sourceCard.damageValue);
            
            // 立即刷新 UI 显示
            if (battleInfo.Instance != null)
            {
                battleInfo.Instance.UpdateAllText();
            }
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Attack Card, dealt {sourceCard.damageValue} damage to enemy!");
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
    
    /// <summary>
    /// 检查目标卡牌是否为敌人卡牌
    /// </summary>
    private bool IsEnemyCard(Card card)
    {
        return card.GetComponent<EnemyCard>() != null;
    }
}