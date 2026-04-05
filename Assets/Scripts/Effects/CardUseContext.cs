using UnityEngine;

/// <summary>
/// 卡牌使用上下文：承载一次交互结算所需的运行时数据。
/// </summary>
public sealed class CardUseContext
{
    public Card SourceCard { get; }
    public Card TargetCard { get; }
    public Card ApOwnerCard { get; }
    public ActionCard ActionCard { get; }
    public GameManager GameManager { get; }
    public int? OverrideDamageValue { get; }
    public string ActionName { get; }

    public int ApCost => ActionCard?.Data?.ApCost ?? 0;
    public int DamageValue => OverrideDamageValue ?? ActionCard?.Data?.DamageValue ?? 0;

    public string SourceName => SourceCard?.CardName ?? "Unknown Source";
    public string TargetName => TargetCard?.CardName ?? "Unknown Target";

    public CardUseContext(Card sourceCard, Card targetCard, GameManager gameManager, Card apOwnerCard = null, int? overrideDamageValue = null)
    {
        SourceCard = sourceCard;
        TargetCard = targetCard;
        ApOwnerCard = apOwnerCard;
        ActionCard = sourceCard as ActionCard;
        GameManager = gameManager;
        OverrideDamageValue = overrideDamageValue;
        ActionName = ActionCard?.Data?.CardName ?? sourceCard?.CardName ?? "Unknown Action";
    }
}
