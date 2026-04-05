using UnityEngine;
using System;

/// <summary>
/// 敌人卡牌 - 继承自 Card<EnemyData>，持有敌人专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
[RequireComponent(typeof(HealthComponent))]
public class EnemyCard : Card<EnemyData>
{
    private bool hasPublishedInitialData;
    private IHealthComponent healthComponent;

    public event Action<int> HpChanged;
    public event Action<int> MaxHpChanged;
    public event Action<int> AttackChanged;
    public event Action<int> DefenseChanged;
    public event Action<string> CardNameChanged;
    public event Action<string> DescriptionChanged;
    public event Action<Sprite> CardImageChanged;

    void Awake()
    {
        healthComponent = GetComponent<IHealthComponent>();
        if (healthComponent == null) return;

        healthComponent.HpChanged += OnHpChanged;
        healthComponent.MaxHpChanged += OnMaxHpChanged;
    }

    void Start()
    {
        // 如果未通过 Factory 注入数据，使用默认数据（兼容旧逻辑）
        if (Data == null)
        {
            InitializeWithData(CreateDefaultEnemyData());
        }

        healthComponent.SyncFromCardData(Data);

        if (!hasPublishedInitialData)
        {
            PublishAllChangedEvents();
        }
        
        Debug.Log($"[EnemyCard] 初始化: {Data.CardName}, HP={Data.CurrentHp}/{Data.MaxHp}, 攻击力={Data.Attack}");
    }

    void OnDestroy()
    {
        if (healthComponent == null) return;

        healthComponent.HpChanged -= OnHpChanged;
        healthComponent.MaxHpChanged -= OnMaxHpChanged;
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
        if (healthComponent == null)
        {
            OnMaxHpChanged(Data.MaxHp);
            OnHpChanged(Data.CurrentHp);
        }
        OnAttackChanged(Data.Attack);
        OnDefenseChanged(Data.Defense);
    }

    private static EnemyData CreateDefaultEnemyData()
    {
        return new EnemyData
        {
            CardId = "enemy_default",
            CardName = "默认敌人",
            MaxHp = 100,
            CurrentHp = 100,
            Attack = 10,
            Defense = 5
        };
    }

    public void ChangeHp(int amount)
    {
        if (healthComponent != null)
        {
            healthComponent.ChangeHp(amount);
            SyncHealthToData();
            return;
        }

        if (Data == null) return;
        Data.CurrentHp += amount;
        OnHpChanged(Data.CurrentHp);
    }

    public void SetCurrentHp(int value)
    {
        if (healthComponent != null)
        {
            healthComponent.SetCurrentHp(value);
            SyncHealthToData();
            return;
        }

        if (Data == null) return;
        Data.CurrentHp = value;
        OnHpChanged(Data.CurrentHp);
    }

    public void SetMaxHp(int value)
    {
        if (healthComponent != null)
        {
            healthComponent.SetMaxHp(value);
            SyncHealthToData();
            return;
        }

        if (Data == null) return;
        Data.MaxHp = value;
        OnMaxHpChanged(Data.MaxHp);
        OnHpChanged(Data.CurrentHp);
    }

    private void SyncHealthToData()
    {
        if (Data == null || healthComponent == null) return;

        healthComponent.SyncToCardData(Data);
    }

    public void SetAttack(int value)
    {
        if (Data == null) return;

        Data.Attack = value;
        OnAttackChanged(Data.Attack);
    }

    public void SetDefense(int value)
    {
        if (Data == null) return;

        Data.Defense = value;
        OnDefenseChanged(Data.Defense);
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

    public void OnHpChanged(int value) => HpChanged?.Invoke(value);
    public void OnMaxHpChanged(int value) => MaxHpChanged?.Invoke(value);
    public void OnAttackChanged(int value) => AttackChanged?.Invoke(value);
    public void OnDefenseChanged(int value) => DefenseChanged?.Invoke(value);
    public void OnCardNameChanged(string value) => CardNameChanged?.Invoke(value);
    public void OnDescriptionChanged(string value) => DescriptionChanged?.Invoke(value);
    public void OnCardImageChanged(Sprite value) => CardImageChanged?.Invoke(value);

    /// <summary>
    /// 检查是否为敌人卡牌（用于类型判断）
    /// </summary>
    public bool IsEnemyCard()
        => true;
}
