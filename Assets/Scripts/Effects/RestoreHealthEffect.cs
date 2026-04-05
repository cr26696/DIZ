using UnityEngine;

/// <summary>
/// 为目标恢复生命值的通用效果。
/// </summary>
public sealed class RestoreHealthEffect : ICardEffect
{
    public bool Apply(CardUseContext context)
    {
        if (context?.TargetCard == null)
        {
            Debug.LogError("[RestoreHealthEffect] 未提供有效目标");
            return false;
        }

        var healthComponent = context.TargetCard.GetComponent<IHealthComponent>();
        if (healthComponent == null)
        {
            Debug.LogError("[RestoreHealthEffect] 目标缺少 IHealthComponent，无法执行回血结算");
            return false;
        }

        int healValue = context.DamageValue;
        if (healValue < 0)
        {
            Debug.LogWarning($"[RestoreHealthEffect] 回复值为负数，按绝对值处理: {healValue}");
            healValue = Mathf.Abs(healValue);
        }

        healthComponent.ChangeHp(healValue);
        Debug.Log($"[RestoreHealthEffect] 回血结算: {context.SourceName} -> {context.TargetName}, 回复: {healValue}, 当前HP: {healthComponent.CurrentHp}/{healthComponent.MaxHp}");
        return true;
    }
}
