using UnityEngine;
using System;

/// <summary>
/// 玩家卡牌 - 代表玩家角色，继承Card基类获得交互能力
/// 为装备、移动、进食等系统预留扩展空间
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class PlayerCard : Card<PlayerData>
{
    private bool hasPublishedInitialData;
    private IHealthComponent healthComponent;

    public event Action<int> HpChanged;
    public event Action<int> MaxHpChanged;
    public event Action<int> ApChanged;
    public event Action<int> MaxApChanged;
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
            InitializeWithData(CreateDefaultPlayerData());
        }

        if (!hasPublishedInitialData)
        {
            PublishAllChangedEvents();
        }

        healthComponent.SyncFromCardData(Data);
        
        Debug.Log($"[PlayerCard] 初始化: {Data.CardName}, HP={Data.CurrentHp}/{Data.MaxHp}, AP={Data.CurrentAp}/{Data.MaxAp}");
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
        OnMaxApChanged(Data.MaxAp);
        OnApChanged(Data.CurrentAp);
        OnAttackChanged(Data.Attack);
        OnDefenseChanged(Data.Defense);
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
        if (healthComponent != null)
        {
            healthComponent.ChangeHp(amount);
            SyncHealthToData();
            return;
        }

        if (Data == null) return;

        Data.CurrentHp += amount;
        OnHpChanged(Data.CurrentHp);
        // Debug.Log($"[PlayerCard] HP 变更: {amount:+#;-#;0}, 当前HP: {Data.CurrentHp}/{Data.MaxHp}");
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

    public void ChangeAp(int amount)
    {
        if (Data == null) return;

        SetCurrentAp(Data.CurrentAp + amount);
        // Debug.Log($"[PlayerCard] AP 变更: {amount:+#;-#;0}, 当前 AP: {Data.CurrentAp}/{Data.MaxAp}");
    }

    public void SetCurrentAp(int value)
    {
        if (Data == null) return;

        Data.CurrentAp = value;
        OnApChanged(Data.CurrentAp);
    }

    public void SetMaxAp(int value)
    {
        if (Data == null) return;

        Data.MaxAp = value;
        OnMaxApChanged(Data.MaxAp);
        OnApChanged(Data.CurrentAp);
    }

    public void RestoreAp()
    {
        if (Data == null) return;

        SetCurrentAp(Data.MaxAp);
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
