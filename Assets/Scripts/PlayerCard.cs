using UnityEngine;
using System;

/// <summary>
/// 玩家卡牌 - 代表玩家角色，继承Card基类获得交互能力
/// 为装备、移动、进食等系统预留扩展空间
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class PlayerCard : Card<PlayerData>, ICardPresentationSource, IApPresentationSource, IAttackPresentationSource, IActionPointPool
{
    private bool hasPublishedInitialData;
    private IHealthComponent healthComponent;
    private PlayerCardInstance runtimeState;

    public event Action<int> HpChanged;
    public event Action<int> MaxHpChanged;
    public event Action<int> ApChanged;
    public event Action<int> MaxApChanged;
    public event Action<int> AttackChanged;
    public event Action<int> DefenseChanged;
    public event Action<string> CardNameChanged;
    public event Action<string> DescriptionChanged;
    public event Action<Sprite> CardImageChanged;

    public CardData CurrentData => Data;
    public int CurrentAp => runtimeState != null ? runtimeState.CurrentAp : 0;
    public int MaxAp => runtimeState != null ? runtimeState.MaxAp : 0;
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
            InitializeWithData(CreateDefaultPlayerData());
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
        Debug.Log($"[PlayerCard] 初始化: {Data.CardName}, HP={hpText}, AP={CurrentAp}/{MaxAp}");
    }

    void OnDestroy()
    {
        if (healthComponent == null) return;

        healthComponent.HpChanged -= OnHpChanged;
        healthComponent.MaxHpChanged -= OnMaxHpChanged;
    }
    
    #region 扩展系统预留方法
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

        runtimeState ??= new PlayerCardInstance();
        runtimeState.Initialize(Data.MaxAp, Data.CurrentAp, Data.Attack, Data.Defense);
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
        OnMaxApChanged(MaxAp);
        OnApChanged(CurrentAp);
        OnAttackChanged(Attack);
        OnDefenseChanged(runtimeState != null ? runtimeState.Defense : 0);
    }

    private static PlayerData CreateDefaultPlayerData()
    {
        return new PlayerData
        {
            CardId = "player_default",
            CardName = "玩家",
            MaxHp = 100,
            CurrentHp = 100,
            MaxAp = 3,
            CurrentAp = 3,
            Attack = 10,
            Defense = 5
        };
    }
    
    public void ChangeHp(int amount)
    {
        if (healthComponent == null)
        {
            Debug.LogError("[PlayerCard] 缺少 IHealthComponent，无法修改 HP");
            return;
        }

        healthComponent.ChangeHp(amount);
    }

    public void SetCurrentHp(int value)
    {
        if (healthComponent == null)
        {
            Debug.LogError("[PlayerCard] 缺少 IHealthComponent，无法设置 CurrentHp");
            return;
        }

        healthComponent.SetCurrentHp(value);
    }

    public void SetMaxHp(int value)
    {
        if (healthComponent == null)
        {
            Debug.LogError("[PlayerCard] 缺少 IHealthComponent，无法设置 MaxHp");
            return;
        }

        healthComponent.SetMaxHp(value);
    }

    public void ChangeAp(int amount)
    {
        SetCurrentAp(CurrentAp + amount);
    }

    public void SetCurrentAp(int value)
    {
        if (runtimeState != null)
        {
            if (runtimeState.SetCurrentAp(value))
            {
                OnApChanged(runtimeState.CurrentAp);
            }
            return;
        }

        Debug.LogWarning("[PlayerCard] 运行时实例未初始化，忽略 AP 修改");
    }

    public void SetMaxAp(int value)
    {
        if (runtimeState != null)
        {
            bool changed = runtimeState.SetMaxAp(value);
            if (changed)
            {
                OnMaxApChanged(runtimeState.MaxAp);
                OnApChanged(runtimeState.CurrentAp);
            }
            return;
        }

        Debug.LogWarning("[PlayerCard] 运行时实例未初始化，忽略 Max AP 修改");
    }

    public void RestoreAp()
    {
        SetCurrentAp(MaxAp);
    }

    public bool TrySpendAp(int amount)
    {
        if (amount <= 0)
            return true;

        if (CurrentAp < amount)
            return false;

        ChangeAp(-amount);
        return true;
    }

    public void GainAp(int amount)
    {
        if (amount <= 0)
            return;

        ChangeAp(amount);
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

        Debug.LogWarning("[PlayerCard] 运行时实例未初始化，忽略 Attack 修改");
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

        Debug.LogWarning("[PlayerCard] 运行时实例未初始化，忽略 Defense 修改");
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
    public void OnApChanged(int value) => ApChanged?.Invoke(value);
    public void OnMaxApChanged(int value) => MaxApChanged?.Invoke(value);
    public void OnAttackChanged(int value) => AttackChanged?.Invoke(value);
    public void OnDefenseChanged(int value) => DefenseChanged?.Invoke(value);
    public void OnCardNameChanged(string value) => CardNameChanged?.Invoke(value);
    public void OnDescriptionChanged(string value) => DescriptionChanged?.Invoke(value);
    public void OnCardImageChanged(Sprite value) => CardImageChanged?.Invoke(value);
    /// <summary>
    /// 装备物品（委托给Data处理）
    /// TODO: 未来实现具体装备逻辑
    /// </summary>
    public void EquipItem(string slotName, object equipmentData)
    {
        if (Data == null) return;

        Data.EquipItem(slotName, equipmentData);
    }
    
    /// <summary>
    /// 卸下装备
    /// TODO: 未来实现具体卸甲逻辑
    /// </summary>
    public object UnequipItem(string slotName)
    {
        if (Data == null) return null;

        return Data.UnequipItem(slotName);
    }
    
    /// <summary>
    /// 移动到目标位置
    /// TODO: 未来实现具体移动逻辑
    /// </summary>
    public void MoveTo(Vector2Int targetPosition)
    {
        if (Data == null) return;

        Data.MoveTo(targetPosition);
    }
    
    /// <summary>
    /// 进食/消耗物品
    /// TODO: 未来实现具体进食逻辑
    /// </summary>
    public void ConsumeItem(object itemData)
    {
        // 预留接口：未来实现进食/道具使用逻辑
        Debug.LogWarning("[PlayerCard.ConsumeItem] 进食系统尚未实现");
    }
    
    /// <summary>
    /// 应用状态效果
    /// TODO: 未来实现具体状态逻辑
    /// </summary>
    public void ApplyStatusEffect(object effectData)
    {
        if (Data == null) return;

        Data.ApplyStatusEffect(effectData);
    }
    
    #endregion
}
