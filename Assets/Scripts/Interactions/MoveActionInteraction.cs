using UnityEngine;

/// <summary>
/// 移动行动交互策略。
/// </summary>
public class MoveActionInteraction : ActionCardInteractionBase
{
    public override bool ValidateInteract(Card sourceCard, Card targetCard = null)
    {
        if (!TryGetActionCard(sourceCard, ActionType.Move, out var actionCard))
        {
            return false;
        }

        if (!HasPlayerAp(GameManager.Instance, actionCard.Data.ApCost))
        {
            return false;
        }

        return true;
    }

    public override bool ExecuteInteraction(Card sourceCard, Card targetCard = null)
    {
        if (!ValidateInteract(sourceCard, targetCard))
        {
            return false;
        }

        if (!TryGetActionCard(sourceCard, ActionType.Move, out var actionCard))
        {
            return false;
        }

        var gameManager = GameManager.Instance;
        var context = new CardUseContext(sourceCard, targetCard, gameManager, gameManager.PlayerCard);
        if (!ExecuteEffects(context, new SpendActionPointsEffect(), new LogActionUseEffect("Player used Move Card")))
        {
            return false;
        }

        return true;
    }
}
