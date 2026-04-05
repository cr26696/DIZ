using UnityEngine;

/// <summary>
/// 仅消耗 AP 并记录使用日志的通用行动交互。
/// 用于 Move/Equip 等尚未接入具体效果的行动类型。
/// </summary>
public sealed class ActionUseOnlyInteraction : ActionCardInteractionBase
{
    private readonly ActionType expectedType;
    private readonly string logMessagePrefix;

    public ActionUseOnlyInteraction(ActionType expectedType, string logMessagePrefix)
    {
        this.expectedType = expectedType;
        this.logMessagePrefix = string.IsNullOrWhiteSpace(logMessagePrefix) ? "Player used Action Card" : logMessagePrefix;
    }

    public override bool ValidateInteract(Card sourceCard, Card targetCard = null)
    {
        if (!TryBuildActionContext(sourceCard, targetCard, expectedType, out var actionCard, out var gameManager, out _))
        {
            return false;
        }

        if (!HasPlayerAp(gameManager, actionCard.Data.ApCost))
        {
            return false;
        }

        return true;
    }

    public override bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!TryBuildActionContext(sourceCard, targetCard, expectedType, out var actionCard, out var gameManager, out var context))
        {
            return false;
        }

        if (!HasPlayerAp(gameManager, actionCard.Data.ApCost))
        {
            return false;
        }

        return ExecuteEffects(context, new SpendActionPointsEffect(), new LogActionUseEffect(logMessagePrefix));
    }
}
