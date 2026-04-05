using UnityEngine;
using System;

/// <summary>
/// 敌人卡牌 - 继承自 Card<EnemyData>，持有敌人专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
[RequireComponent(typeof(HealthComponent))]
public class EnemyCard : Card<EnemyData>, ICardPresentationSource, IAttackPresentationSource
{
    private bool hasPublishedInitialData;
    private IHealthComponent healthComponent;
    private EnemyCardInstance runtimeState;

    public event Action<int> HpChanged;
    public event Action<int> MaxHpChanged;
    public event Action<int> AttackChanged;
    public event Action<int> DefenseChanged;
    public event Action<string> CardNameChanged;
    public event Action<string> DescriptionChanged;
    public event Action<Sprite> CardImageChanged;

    public CardData CurrentData => Data;
    public int Attack => runtimeState != null ? runtimeState.Attack : 0;

    void Awake()
    {
        healthComponent = GetComponent<IHealthComponent>();
        if (healthComponent == null) return;

        healthComponent.HpChanged += OnHpChanged;
        healthComponent.MaxHpChanged += OnMaxHpChanged;
    }

    void Start()
    {
        // 若未注入定义数据，则使用默认定义完成初始化。
        if (Data == null)
        {
            InitializeWithData(CreateDefaultEnemyData());
        }

        InitializeRuntimeState();
        if (healthComponent is IComponentDataBridge healthBridge)
        {
            healthBridge.SyncFromCardData(Data);
        }

        if (!hasPublishedInitialData)
        {
            PublishAllChangedEvents();
        }
        
        string hpText = healthComponent != null ? $"{healthComponent.CurrentHp}/{healthComponent.MaxHp}" : "N/A";
        Debug.Log($"[EnemyCard] 初始化: {Data.CardName}, HP={hpText}, 攻击力={Attack}");
    }

    void OnDestroy()
    {
        if (healthComponent == null) return;

        healthComponent.HpChanged -= OnHpChanged;
        healthComponent.MaxHpChanged -= OnMaxHpChanged;
    }

    protected override void OnDataInitialized()
    {
        InitializeRuntimeState();
        hasPublishedInitialData = true;
        PublishAllChangedEvents();
    }

    private void InitializeRuntimeState()
    {
        if (Data == null)
        {
            return;
        }

        runtimeState ??= new EnemyCardInstance();
        runtimeState.Initialize(Data.Attack, Data.Defense);
    }

    private void PublishAllChangedEvents()
    {
        if (Data == null) return;

        OnCardNameChanged(Data.CardName);
        OnDescriptionChanged(Data.Description);
        OnCardImageChanged(Data.GetSprite());
        if (healthComponent != null)
        {
            OnMaxHpChanged(healthComponent.MaxHp);
            OnHpChanged(healthComponent.CurrentHp);
        }
        OnAttackChanged(Attack);
        OnDefenseChanged(runtimeState != null ? runtimeState.Defense : 0);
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
        if (healthComponent == null)
        {
            Debug.LogError("[EnemyCard] 缺少 IHealthComponent，无法修改 HP");
            return;
        }

        healthComponent.ChangeHp(amount);
    }

    public void SetCurrentHp(int value)
    {
        if (healthComponent == null)
        {
            Debug.LogError("[EnemyCard] 缺少 IHealthComponent，无法设置 CurrentHp");
            return;
        }

        healthComponent.SetCurrentHp(value);
    }

    public void SetMaxHp(int value)
    {
        if (healthComponent == null)
        {
            Debug.LogError("[EnemyCard] 缺少 IHealthComponent，无法设置 MaxHp");
            return;
        }

        healthComponent.SetMaxHp(value);
    }

    public void SetAttack(int value)
    {
        if (runtimeState != null)
        {
            if (runtimeState.SetAttack(value))
            {
                OnAttackChanged(runtimeState.Attack);
            }
            return;
        }

        Debug.LogWarning("[EnemyCard] 运行时实例未初始化，忽略 Attack 修改");
    }

    public void SetDefense(int value)
    {
        if (runtimeState != null)
        {
            if (runtimeState.SetDefense(value))
            {
                OnDefenseChanged(runtimeState.Defense);
            }
            return;
        }

        Debug.LogWarning("[EnemyCard] 运行时实例未初始化，忽略 Defense 修改");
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
