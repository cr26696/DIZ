using UnityEngine;

/// <summary>
/// 敌人卡牌数据 - 包含敌人属性信息
/// </summary>
[System.Serializable]
public class EnemyData : CardData
{
    [SerializeField] private int maxHp;           // 最大生命值
    [SerializeField] private int currentHp;       // 当前生命值
    [SerializeField] private int attack;          // 攻击力
    [SerializeField] private int defense;         // 防御力
    
    /// <summary>
    /// 最大生命值
    /// </summary>
    public int MaxHp 
    { 
        get => maxHp; 
        set => maxHp = Mathf.Max(0, value); 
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
    
    public EnemyData()
    {
        Category = CardCategory.Enemy;
        maxHp = 100;
        currentHp = 100;
        attack = 10;
        defense = 5;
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
        
        errorMessage = string.Empty;
        return true;
    }
}
