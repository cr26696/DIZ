using UnityEngine;
using System;

/// <summary>
/// 玩家卡牌 - 代表玩家角色，继承Card基类获得交互能力
/// 为装备、移动、进食等系统预留扩展空间
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class PlayerCard : Card<PlayerData>
{
    private bool _hasPublishedInitialData;
    private IHealthComponent _healthComponent;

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
        _healthComponent = GetComponent<IHealthComponent>();
        if (_healthComponent != null)
        {
            _healthComponent.HpChanged += OnHpChanged;
            _healthComponent.MaxHpChanged += OnMaxHpChanged;
        }
    }

    void Start()
    {
        // 如果未通过 Factory 注入数据，使用默认数据（兼容旧逻辑）
        if (Data == null)
        {
            var defaultData = new PlayerData();
            defaultData.CardId = "player_default";
            defaultData.CardName = "玩家";
            defaultData.MaxHp = 100;
            defaultData.CurrentHp = 100;
            defaultData.MaxAp = 3;
            defaultData.CurrentAp = 3;
            defaultData.Attack = 10;
            defaultData.Defense = 5;
            InitializeWithData(defaultData);
        }
        else if (!_hasPublishedInitialData)
        {
            PublishAllChangedEvents();
        }
        
        Debug.Log($"[PlayerCard] 初始化: {Data.CardName}, HP={Data.CurrentHp}/{Data.MaxHp}, AP={Data.CurrentAp}/{Data.MaxAp}");
    }

    void OnDestroy()
    {
        if (_healthComponent != null)
        {
            _healthComponent.HpChanged -= OnHpChanged;
            _healthComponent.MaxHpChanged -= OnMaxHpChanged;
        }
    }
    
    #region 扩展系统预留方法
    protected override void OnDataInitialized()
    {
        _hasPublishedInitialData = true;
        PublishAllChangedEvents();
    }

    private void PublishAllChangedEvents()
    {
        if (Data == null) return;

        OnCardNameChanged(Data.CardName);
        OnDescriptionChanged(Data.Description);
        OnCardImageChanged(Data.GetSprite());
        if (_healthComponent == null)
        {
            OnMaxHpChanged(Data.MaxHp);
            OnHpChanged(Data.CurrentHp);
        }
        OnMaxApChanged(Data.MaxAp);
        OnApChanged(Data.CurrentAp);
        OnAttackChanged(Data.Attack);
        OnDefenseChanged(Data.Defense);
    }
    
    public void changeHP(int amount)
    {
        if (_healthComponent != null)
        {
            _healthComponent.ChangeHp(amount);
            SyncHealthToData();
        }
        else if (Data != null)
        {
            Data.CurrentHp += amount;
            OnHpChanged(Data.CurrentHp);
        }
        // Debug.Log($"[PlayerCard] HP 变更: {amount:+#;-#;0}, 当前HP: {Data.CurrentHp}/{Data.MaxHp}");
    }

    public void SetCurrentHp(int value)
    {
        if (_healthComponent != null)
        {
            _healthComponent.SetCurrentHp(value);
            SyncHealthToData();
            return;
        }

        if (Data == null) return;
        Data.CurrentHp = value;
        OnHpChanged(Data.CurrentHp);
    }

    public void SetMaxHp(int value)
    {
        if (_healthComponent != null)
        {
            _healthComponent.SetMaxHp(value);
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
        if (Data == null || _healthComponent == null) return;

        _healthComponent.SyncToCardData(Data);
    }

    public void changeAP(int amount)
    {
        if (Data != null)
        {
            SetCurrentAp(Data.CurrentAp + amount);
            // Debug.Log($"[PlayerCard] AP 变更: {amount:+#;-#;0}, 当前 AP: {Data.CurrentAp}/{Data.MaxAp}");
        }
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

    public void restoreAP()
    {
        if (Data != null)
        {
            SetCurrentAp(Data.MaxAp);
        }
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
        if (Data != null)
        {
            Data.EquipItem(slotName, equipmentData);
        }
    }
    
    /// <summary>
    /// 卸下装备
    /// TODO: 未来实现具体卸甲逻辑
    /// </summary>
    public object UnequipItem(string slotName)
    {
        if (Data != null)
        {
            return Data.UnequipItem(slotName);
        }
        return null;
    }
    
    /// <summary>
    /// 移动到目标位置
    /// TODO: 未来实现具体移动逻辑
    /// </summary>
    public void MoveTo(Vector2Int targetPosition)
    {
        if (Data != null)
        {
            Data.MoveTo(targetPosition);
        }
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
        if (Data != null)
        {
            Data.ApplyStatusEffect(effectData);
        }
    }
    
    #endregion
}
