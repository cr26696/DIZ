using UnityEngine;

/// <summary>
/// 行动卡牌数据 - 包含行动类型和行动相关属性
/// </summary>
[System.Serializable]
public class ActionData : CardData
{
    [SerializeField] private ActionType actionType;   // 行动子类型
    [SerializeField] private int apCost;              // AP消耗
    [SerializeField] private int damageValue;         // 伤害值（攻击型行动使用）
    [SerializeField] private int healValue;           // 治疗值（治疗型行动使用）
    [SerializeField] private int moveRange;           // 移动范围（移动型行动使用）
    [SerializeField] private string equipmentId;      // 装备ID（装备型行动使用）
    
    /// <summary>
    /// 行动子类型（Attack/Move/Equip/Heal）
    /// </summary>
    public ActionType ActionType 
    { 
        get => actionType; 
        set => actionType = value; 
    }
    
    /// <summary>
    /// AP消耗
    /// </summary>
    public int ApCost 
    { 
        get => apCost; 
        set => apCost = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 伤害值（仅 Attack 类型有效）
    /// </summary>
    public int DamageValue 
    { 
        get => damageValue; 
        set => damageValue = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 治疗值（仅 Heal 类型有效）
    /// </summary>
    public int HealValue 
    { 
        get => healValue; 
        set => healValue = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 移动范围（仅 Move 类型有效）
    /// </summary>
    public int MoveRange 
    { 
        get => moveRange; 
        set => moveRange = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 装备ID（仅 Equip 类型有效）
    /// </summary>
    public string EquipmentId 
    { 
        get => equipmentId; 
        set => equipmentId = value ?? string.Empty; 
    }
    
    public ActionData()
    {
        Category = CardCategory.Action;
        actionType = ActionType.Attack;
        apCost = 1;
        damageValue = 5;
        healValue = 0;
        moveRange = 0;
        equipmentId = string.Empty;
    }
    
    public override bool ValidateData(out string errorMessage)
    {
        if (!base.ValidateData(out errorMessage))
            return false;
        
        if (apCost < 0)
        {
            errorMessage = "ApCost 不能为负数";
            return false;
        }
        
        // 根据行动类型验证特定字段
        switch (actionType)
        {
            case ActionType.Attack:
                if (damageValue <= 0)
                {
                    errorMessage = "Attack 类型的 DamageValue 必须大于 0";
                    return false;
                }
                break;
                
            case ActionType.Heal:
                if (healValue <= 0)
                {
                    errorMessage = "Heal 类型的 HealValue 必须大于 0";
                    return false;
                }
                break;
                
            case ActionType.Move:
                if (moveRange <= 0)
                {
                    errorMessage = "Move 类型的 MoveRange 必须大于 0";
                    return false;
                }
                break;
                
            case ActionType.Equip:
                if (string.IsNullOrEmpty(equipmentId))
                {
                    errorMessage = "Equip 类型的 EquipmentId 不能为空";
                    return false;
                }
                break;
        }
        
        errorMessage = string.Empty;
        return true;
    }
}
