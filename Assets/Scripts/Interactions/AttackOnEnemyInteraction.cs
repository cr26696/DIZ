using UnityEngine;

/// <summary>
/// 攻击敌人交互 - 处理攻击卡对敌人的攻击逻辑
/// </summary>
public class AttackOnEnemyInteraction : ActionCardInteractionBase
{
    public override bool ValidateInteract(Card sourceCard, Card targetCard = null)
    {
        if (!TryBuildActionContext(sourceCard, targetCard, ActionType.Attack, out var actionCard, out var gameManager, out _))
        {
            return false;
        }

        // 检查目标卡牌是否为敌人
        if (targetCard == null || !(targetCard is EnemyCard))
        {
            Debug.LogWarning("[AttackOnEnemyInteraction] 目标卡牌不是敌人卡");
            return false;
        }

        if (!HasPlayerAp(gameManager, actionCard.Data.ApCost))
        {
            Debug.LogWarning($"[AttackOnEnemyInteraction] AP不足！需要 {actionCard.Data.ApCost}");
            return false;
        }

        return true;
    }

    public override bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!TryBuildActionContext(sourceCard, targetCard, ActionType.Attack, out var actionCard, out var gameManager, out var context))
        {
            return false;
        }

        if (targetCard == null || !(targetCard is EnemyCard))
        {
            Debug.LogWarning("[AttackOnEnemyInteraction] 目标卡牌不是敌人卡");
            return false;
        }

        if (!HasPlayerAp(gameManager, actionCard.Data.ApCost))
        {
            Debug.LogWarning($"[AttackOnEnemyInteraction] AP不足！需要 {actionCard.Data.ApCost}");
            return false;
        }

        var enemyCard = targetCard as EnemyCard;
        if (enemyCard == null)
        {
            Debug.LogError("[AttackOnEnemyInteraction] enemyCard 为 null！");
            return false;
        }

        if (!ExecuteEffects(context, new SpendActionPointsEffect(), new DealDamageEffect()))
        {
            return false;
        }

        var healthComponent = enemyCard.GetComponent<IHealthComponent>();
        if (healthComponent != null)
        {
            Debug.Log($"[AttackOnEnemyInteraction] 攻击成功: {actionCard.Data.CardName} -> {enemyCard.CardName}, 伤害: {actionCard.Data.DamageValue}, 剩余HP: {healthComponent.CurrentHp}/{healthComponent.MaxHp}");
        }

        return true;
    }
}
