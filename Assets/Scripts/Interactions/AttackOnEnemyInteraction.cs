using UnityEngine;

/// <summary>
/// 攻击敌人交互 - 处理攻击卡对敌人的攻击逻辑
/// </summary>
public class AttackOnEnemyInteraction : ICardInteraction, ICardValidator
{
    public bool CanInteract(Card sourceCard, Card targetCard = null)
    {
        // 检查源卡牌是否为行动卡且类型为攻击
        if (!(sourceCard is ActionCard actionCard))
            return false;
        
        if (actionCard.Data.ActionType != ActionType.Attack)
            return false;

        // 检查目标卡牌是否为敌人
        if (targetCard == null || !(targetCard is EnemyCard))
            return false;

        // 检查玩家AP是否足够
        if (GameManager.Instance == null)
        {
            Debug.LogError("[AttackOnEnemyInteraction] GameManager.Instance为null");
            return false;
        }
        
        if (GameManager.Instance.playerAP < actionCard.Data.ApCost)
        {
            Debug.LogWarning($"[AttackOnEnemyInteraction] AP不足 (需要: {actionCard.Data.ApCost}, 当前: {GameManager.Instance.playerAP})");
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

        var actionCard = sourceCard as ActionCard;
        var enemyCard = targetCard as EnemyCard;

        // 消耗 AP 并对敌人造成伤害（使用 GameManager）
        if (GameManager.Instance != null)
        {
            GameManager.Instance.UpdatePlayerAP(-actionCard.Data.ApCost);
            GameManager.Instance.UpdateEnemyHP(-actionCard.Data.DamageValue);
            
            // 立即刷新 UI 显示
            if (battleInfo.Instance != null)
            {
                battleInfo.Instance.UpdateAllText();
            }
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used {actionCard.Data.CardName}, dealt {actionCard.Data.DamageValue} damage to {enemyCard.Data.CardName}!");
        }
        
        Debug.Log($"[AttackOnEnemyInteraction] 攻击成功: {actionCard.Data.CardName} -> {enemyCard.Data.CardName}, 伤害: {actionCard.Data.DamageValue}");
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
