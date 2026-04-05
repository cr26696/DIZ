using UnityEngine;

/// <summary>
/// 自我治疗交互 - 处理治疗型行动卡的自我治疗逻辑
/// </summary>
public class HealSelfInteraction : ActionCardInteractionBase
{
    public override bool ValidateInteract(Card sourceCard, Card targetCard = null)
    {
        if (!TryBuildActionContext(sourceCard, targetCard, ActionType.Heal, out var actionCard, out var gameManager, out _))
        {
            return false;
        }

        // 检查目标卡牌：允许为空或目标为玩家卡牌
        if (targetCard != null && !(targetCard is PlayerCard))
            return false;

        if (!HasPlayerAp(gameManager, actionCard.Data.ApCost))
        {
            return false;
        }

        return true;
    }

    public override bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!TryBuildActionContext(sourceCard, targetCard, ActionType.Heal, out var actionCard, out var gameManager, out _))
        {
            return false;
        }

        if (targetCard != null && !(targetCard is PlayerCard))
        {
            return false;
        }

        if (!HasPlayerAp(gameManager, actionCard.Data.ApCost))
        {
            return false;
        }

        var targetPlayerCard = targetCard as PlayerCard ?? gameManager.PlayerCard;

        var context = new CardUseContext(sourceCard, targetPlayerCard, gameManager, gameManager.PlayerCard, actionCard.Data.HealValue);
        if (!ExecuteEffects(context, new SpendActionPointsEffect(), new RestoreHealthEffect()))
        {
            return false;
        }

        return true;
    }
}