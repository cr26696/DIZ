using UnityEngine;

/// <summary>
/// 玩家卡牌 - 代表玩家角色，继承Card基类获得交互能力
/// 为装备、移动、进食等系统预留扩展空间
/// </summary>
public class PlayerCard : Card<PlayerData>
{
    private CardView _cardView;
    void Awake()
    {
        _cardView = GetComponent<CardView>();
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
        
        Debug.Log($"[PlayerCard] 初始化: {Data.CardName}, HP={Data.CurrentHp}/{Data.MaxHp}, AP={Data.CurrentAp}/{Data.MaxAp}");
    }
    
    #region 扩展系统预留方法
    public void refreshCardVisual()
    {
        if (_cardView != null)
        {
            _cardView.Refresh(Data);
        }
    }
    
    public void changeHP(int amount)
    {
        if (Data != null)
        {
            Data.CurrentHp += amount;
            // Debug.Log($"[PlayerCard] HP 变更: {amount:+#;-#;0}, 当前HP: {Data.CurrentHp}/{Data.MaxHp}");
            // 刷新UI显示
            refreshCardVisual();
        }
    }
    public void changeAP(int amount)
    {
        if (Data != null)
        {
            Data.CurrentAp += amount;
            // Debug.Log($"[PlayerCard] AP 变更: {amount:+#;-#;0}, 当前 AP: {Data.CurrentAp}/{Data.MaxAp}");
            // 刷新UI显示
            refreshCardVisual();
        }
    }
    public void restoreAP()
    {
        if (Data != null)
        {
            Data.CurrentAp = Data.MaxAp;
            // 刷新UI显示
            refreshCardVisual();
        }
    }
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
