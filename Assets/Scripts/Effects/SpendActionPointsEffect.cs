using UnityEngine;

/// <summary>
/// 扣除行动点的通用效果。
/// 从上下文提供的 AP 持有者扣除。
/// </summary>
public sealed class SpendActionPointsEffect : ICardEffect
{
    public bool Apply(CardUseContext context)
    {
        if (context == null)
        {
            Debug.LogError("[SpendActionPointsEffect] 结算上下文无效");
            return false;
        }

        if (context.ApCost <= 0)
        {
            return true;
        }

        var apOwner = context.ApOwnerCard as IActionPointPool;
        if (apOwner != null)
        {
            if (!apOwner.TrySpendAp(context.ApCost))
            {
                Debug.LogWarning($"[SpendActionPointsEffect] AP不足，需求: {context.ApCost}, 当前: {apOwner.CurrentAp}");
                return false;
            }

            return true;
        }

        Debug.LogError("[SpendActionPointsEffect] 未提供 IActionPointPool，无法扣除 AP");
        return false;
    }
}
