using UnityEngine;

/// <summary>
/// 对目标造成伤害的通用效果。
/// </summary>
public sealed class DealDamageEffect : ICardEffect
{
    public bool Apply(CardUseContext context)
    {
        if (context?.TargetCard == null)
        {
            Debug.LogError("[DealDamageEffect] 未提供有效目标");
            return false;
        }

        var healthComponent = context.TargetCard.GetComponent<IHealthComponent>();
        if (healthComponent == null)
        {
            Debug.LogError("[DealDamageEffect] 目标缺少 IHealthComponent，无法执行伤害结算");
            return false;
        }

        int damage = context.DamageValue;
        if (damage < 0)
        {
            Debug.LogWarning($"[DealDamageEffect] 伤害值为负数，按绝对值处理: {damage}");
            damage = Mathf.Abs(damage);
        }

        healthComponent.ChangeHp(-damage);

        int currentHp = healthComponent.CurrentHp;
        Debug.Log($"[DealDamageEffect] 伤害结算: {context.SourceName} -> {context.TargetName}, 伤害: {damage}, 剩余HP: {currentHp}/{healthComponent.MaxHp}");

        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"{context.SourceName} dealt {damage} damage to {context.TargetName}!");
        }

        if (currentHp > 0)
        {
            return true;
        }

        Debug.Log($"目标 {context.TargetName} 被击败！");
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"{context.TargetName} has been defeated!");
        }

        return true;
    }
}
