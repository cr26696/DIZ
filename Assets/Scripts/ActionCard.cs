using UnityEngine;
using System;

/// <summary>
/// 行动卡牌 - 继承自 Card<ActionData>，持有行动专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class ActionCard : Card<ActionData>, ICardPresentationSource, IActionCostPresentationSource
{
    private bool hasPublishedInitialData;

    public event Action<int> ApCostChanged;
    public event Action<int> DamageValueChanged;
    public event Action<int> HealValueChanged;
    public event Action<string> CardNameChanged;
    public event Action<string> DescriptionChanged;
    public event Action<Sprite> CardImageChanged;

    public CardData CurrentData => Data;
    public int ApCost => Data?.ApCost ?? 0;

    void Start()
    {
        // 若未注入定义数据，则使用默认定义完成初始化。
        if (Data == null)
        {
            InitializeWithData(CreateDefaultData());
        }

        if (!hasPublishedInitialData)
        {
            PublishAllChangedEvents();
        }
        
        // Debug.Log($"[ActionCard] 初始化: {Data.CardName}, 类型={Data.ActionType}, AP消耗={Data.ApCost}");
    }

    protected override void OnDataInitialized()
    {
        hasPublishedInitialData = true;
        PublishAllChangedEvents();
    }

    private void PublishAllChangedEvents()
    {
        if (Data == null) return;

        OnCardNameChanged(Data.CardName);
        OnDescriptionChanged(Data.Description);
        OnCardImageChanged(Data.GetSprite());
        OnApCostChanged(Data.ApCost);
        OnDamageValueChanged(Data.DamageValue);
        OnHealValueChanged(Data.HealValue);
    }

    private static ActionData CreateDefaultData()
    {
        return new ActionData
        {
            CardId = "action_default",
            CardName = "默认行动",
            ActionType = ActionType.Attack,
            ApCost = 1,
            DamageValue = 5
        };
    }

    public void SetApCost(int value)
    {
        if (Data == null) return;

        Data.ApCost = value;
        OnApCostChanged(Data.ApCost);
    }

    public void SetDamageValue(int value)
    {
        if (Data == null) return;

        Data.DamageValue = value;
        OnDamageValueChanged(Data.DamageValue);
    }

    public void SetHealValue(int value)
    {
        if (Data == null) return;

        Data.HealValue = value;
        OnHealValueChanged(Data.HealValue);
    }

    public void SetCardName(string value)
    {
        if (Data == null) return;

        Data.CardName = value;
        OnCardNameChanged(Data.CardName);
    }

    public void SetDescription(string value)
    {
        if (Data == null) return;

        Data.Description = value;
        OnDescriptionChanged(Data.Description);
    }

    public void SetCardImage(Sprite value)
    {
        if (Data == null) return;

        Data.CardImage = value;
        OnCardImageChanged(Data.GetSprite());
    }

    public void OnApCostChanged(int value) => ApCostChanged?.Invoke(value);
    public void OnDamageValueChanged(int value) => DamageValueChanged?.Invoke(value);
    public void OnHealValueChanged(int value) => HealValueChanged?.Invoke(value);
    public void OnCardNameChanged(string value) => CardNameChanged?.Invoke(value);
    public void OnDescriptionChanged(string value) => DescriptionChanged?.Invoke(value);
    public void OnCardImageChanged(Sprite value) => CardImageChanged?.Invoke(value);
}
