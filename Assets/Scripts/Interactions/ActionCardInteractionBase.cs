using UnityEngine;

/// <summary>
/// Action 卡交互基类：收拢通用校验、AP 持有者与效果执行流程。
/// </summary>
public abstract class ActionCardInteractionBase : ICardInteraction
{
    protected bool TryGetActionCard(Card sourceCard, out ActionCard actionCard)
    {
        actionCard = sourceCard as ActionCard;
        if (actionCard == null)
        {
            Debug.LogWarning($"[{GetType().Name}] 源卡牌不是行动卡");
            return false;
        }

        if (actionCard.Data == null)
        {
            Debug.LogWarning($"[{GetType().Name}] 行动卡数据为空");
            return false;
        }

        return true;
    }

    protected bool TryGetActionCard(Card sourceCard, ActionType expectedType, out ActionCard actionCard)
    {
        if (!TryGetActionCard(sourceCard, out actionCard))
        {
            return false;
        }

        if (actionCard.Data.ActionType != expectedType)
        {
            Debug.LogWarning($"[{GetType().Name}] 行动卡类型不匹配: {actionCard.Data.ActionType} != {expectedType}");
            return false;
        }

        return true;
    }

    protected bool HasPlayerAp(GameManager gameManager, int apCost)
    {
        if (gameManager == null || gameManager.PlayerCard == null)
        {
            return false;
        }

        var apPool = gameManager.PlayerCard as IActionPointPool;
        if (apPool != null)
        {
            return apPool.CurrentAp >= apCost;
        }

        return false;
    }

    protected bool TryBuildActionContext(
        Card sourceCard,
        Card targetCard,
        ActionType expectedType,
        out ActionCard actionCard,
        out GameManager gameManager,
        out CardUseContext context,
        Card apOwnerCard = null,
        int? overrideDamageValue = null)
    {
        actionCard = null;
        gameManager = null;
        context = null;

        if (!TryGetActionCard(sourceCard, expectedType, out actionCard))
        {
            return false;
        }

        gameManager = GameManager.Instance;
        if (gameManager == null)
        {
            Debug.LogError($"[{GetType().Name}] GameManager 未找到");
            return false;
        }

        context = new CardUseContext(sourceCard, targetCard, gameManager, apOwnerCard ?? gameManager.PlayerCard, overrideDamageValue);
        return true;
    }

    protected bool ExecuteEffects(CardUseContext context, params ICardEffect[] effects)
    {
        if (!EffectPipeline.Execute(effects, context))
        {
            Debug.LogWarning($"[{GetType().Name}] 效果执行失败");
            return false;
        }

        return true;
    }

    /// <summary>
    /// 检查两个卡牌之间是否可以进行交互（包含所有验证，如AP检查）
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>是否可以交互</returns>
    public abstract bool ValidateInteract(Card sourceCard, Card targetCard = null);

    /// <summary>
    /// 执行卡牌交互（假设已通过CanInteract验证）
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>是否执行成功</returns>
    public abstract bool ExecuteInteraction(Card sourceCard, Card targetCard = null);
}
