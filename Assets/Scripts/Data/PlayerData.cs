using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 玩家卡牌数据 - 包含玩家属性及扩展系统预留字段
/// </summary>
[System.Serializable]
public class PlayerData : CardData
{
    #region 基础属性
    
    [SerializeField] private int maxHp;           // 最大生命值
    [SerializeField] private int currentHp;       // 当前生命值
    [SerializeField] private int maxAp;           // 最大行动点
    [SerializeField] private int currentAp;       // 当前行动点
    [SerializeField] private int attack;          // 攻击力
    [SerializeField] private int defense;         // 防御力
    
    #endregion
    
    #region 扩展系统预留字段
    
    // 装备系统: 键为装备槽位枚举，值为装备数据
    // 示例: equipmentSlots[EquipmentSlot.Weapon] = swordData
    [SerializeField] private Dictionary<string, object> equipmentSlots = new Dictionary<string, object>();
    
    // 位置系统: 玩家在地图/场景中的坐标（用于移动、传送等）
    [SerializeField] private Vector2Int currentPosition = Vector2Int.zero;
    
    // 状态系统: 活跃的buff/debuff/特殊状态列表
    // 示例: 中毒、饥饿、增益效果等
    [SerializeField] private List<object> activeEffects = new List<object>();
    
    // 背包系统预留: 玩家持有的物品列表（可选）
    // [SerializeField] private List<object> inventory = new List<object>();
    
    #endregion
    
    #region 属性访问器
    
    /// <summary>
    /// 最大生命值
    /// </summary>
    public int MaxHp 
    { 
        get => maxHp; 
        set => maxHp = Mathf.Max(1, value); 
    }
    
    /// <summary>
    /// 当前生命值
    /// </summary>
    public int CurrentHp 
    { 
        get => currentHp; 
        set => currentHp = Mathf.Clamp(value, 0, maxHp); 
    }
    
    /// <summary>
    /// 最大行动点
    /// </summary>
    public int MaxAp 
    { 
        get => maxAp; 
        set => maxAp = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 当前行动点
    /// </summary>
    public int CurrentAp 
    { 
        get => currentAp; 
        set => currentAp = Mathf.Clamp(value, 0, maxAp); 
    }
    
    /// <summary>
    /// 攻击力
    /// </summary>
    public int Attack 
    { 
        get => attack; 
        set => attack = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 防御力
    /// </summary>
    public int Defense 
    { 
        get => defense; 
        set => defense = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 当前位置（用于移动系统）
    /// </summary>
    public Vector2Int CurrentPosition 
    { 
        get => currentPosition; 
        set => currentPosition = value; 
    }
    
    /// <summary>
    /// 装备槽位字典（用于装备系统）
    /// </summary>
    public Dictionary<string, object> EquipmentSlots => equipmentSlots;
    
    /// <summary>
    /// 活跃状态列表（用于buff/debuff系统）
    /// </summary>
    public List<object> ActiveEffects => activeEffects;
    
    #endregion
    
    public PlayerData()
    {
        Category = CardCategory.Player;
        maxHp = 100;
        currentHp = 100;
        maxAp = 3;
        currentAp = 3;
        attack = 10;
        defense = 5;
        currentPosition = Vector2Int.zero;
    }
    
    public override bool ValidateData(out string errorMessage)
    {
        if (!base.ValidateData(out errorMessage))
            return false;
        
        if (maxHp <= 0)
        {
            errorMessage = "MaxHp 必须大于 0";
            return false;
        }
        
        if (currentHp < 0 || currentHp > maxHp)
        {
            errorMessage = $"CurrentHp ({currentHp}) 超出范围 [0, {maxHp}]";
            return false;
        }
        
        if (maxAp < 0)
        {
            errorMessage = "MaxAp 不能为负数";
            return false;
        }
        
        if (currentAp < 0 || currentAp > maxAp)
        {
            errorMessage = $"CurrentAp ({currentAp}) 超出范围 [0, {maxAp}]";
            return false;
        }
        
        errorMessage = string.Empty;
        return true;
    }
    
    #region 扩展系统预留方法（暂不实现）
    
    /// <summary>
    /// 装备物品到指定槽位
    /// TODO: 实现装备系统逻辑
    /// </summary>
    public void EquipItem(string slotName, object equipmentData)
    {
        // 预留接口：未来实现装备逻辑
        // equipmentSlots[slotName] = equipmentData;
        Debug.LogWarning("[PlayerData.EquipItem] 装备系统尚未实现");
    }
    
    /// <summary>
    /// 卸下指定槽位的装备
    /// TODO: 实现卸甲系统逻辑
    /// </summary>
    public object UnequipItem(string slotName)
    {
        // 预留接口：未来实现卸甲逻辑
        Debug.LogWarning("[PlayerData.UnequipItem] 装备系统尚未实现");
        return null;
    }
    
    /// <summary>
    /// 移动到目标位置
    /// TODO: 实现移动/地图系统逻辑
    /// </summary>
    public void MoveTo(Vector2Int targetPosition)
    {
        // 预留接口：未来实现移动逻辑
        // currentPosition = targetPosition;
        Debug.LogWarning("[PlayerData.MoveTo] 移动系统尚未实现");
    }
    
    /// <summary>
    /// 应用状态效果（buff/debuff）
    /// TODO: 实现状态系统逻辑
    /// </summary>
    public void ApplyStatusEffect(object effectData)
    {
        // 预留接口：未来实现状态效果逻辑
        // activeEffects.Add(effectData);
        Debug.LogWarning("[PlayerData.ApplyStatusEffect] 状态系统尚未实现");
    }
    
    /// <summary>
    /// 移除状态效果
    /// TODO: 实现状态移除逻辑
    /// </summary>
    public void RemoveStatusEffect(object effectData)
    {
        // 预留接口：未来实现状态移除逻辑
        Debug.LogWarning("[PlayerData.RemoveStatusEffect] 状态系统尚未实现");
    }
    
    #endregion
}
