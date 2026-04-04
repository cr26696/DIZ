using UnityEngine;

/// <summary>
/// 卡牌大类枚举（第一层分类）
/// </summary>
public enum CardCategory
{
    Enemy,      // 敌人卡
    Action,     // 行动卡
    Scene       // 场景卡
}

/// <summary>
/// 行动卡子类型枚举（第二层分类，仅 Action 类别使用）
/// </summary>
public enum ActionType
{
    Attack,     // 攻击型行动
    Move,       // 移动型行动
    Equip,      // 装备型行动
    Heal        // 治疗型行动
}

/// <summary>
/// 卡牌数据基类 - 纯数据载体，支持 JSON 序列化
/// 所有具体卡牌数据类型应继承此类
/// </summary>
[System.Serializable]
public abstract class CardData
{
    [SerializeField] private string cardId;             // 卡牌唯一标识符（用于配置加载）
    [SerializeField] private string cardName;           // 卡牌显示名称
    [SerializeField] private CardCategory category;     // 卡牌大类
    [SerializeField] private Sprite cardImage;          // 卡牌图片资源（可选，后期可从 Resources 动态加载）
    
    /// <summary>
    /// 卡牌唯一标识符
    /// </summary>
    public string CardId 
    { 
        get => cardId; 
        set => cardId = value; 
    }
    
    /// <summary>
    /// 卡牌显示名称
    /// </summary>
    public string CardName 
    { 
        get => cardName; 
        set => cardName = value; 
    }
    
    /// <summary>
    /// 卡牌大类（Enemy/Action/Scene）
    /// </summary>
    public CardCategory Category 
    { 
        get => category; 
        set => category = value; 
    }
    
    /// <summary>
    /// 卡牌图片资源
    /// </summary>
    public Sprite CardImage 
    { 
        get => cardImage; 
        set => cardImage = value; 
    }
    
    /// <summary>
    /// 构造函数 - 子类应在构造时设置默认 category
    /// </summary>
    protected CardData()
    {
        cardId = string.Empty;
        cardName = "未命名卡牌";
        category = CardCategory.Action; // 默认值，子类应覆盖
        cardImage = null;
    }
    
    /// <summary>
    /// 验证数据完整性（可选，用于调试和运行时检查）
    /// </summary>
    public virtual bool ValidateData(out string errorMessage)
    {
        if (string.IsNullOrEmpty(cardId))
        {
            errorMessage = "CardId 不能为空";
            return false;
        }
        
        if (string.IsNullOrEmpty(cardName))
        {
            errorMessage = "CardName 不能为空";
            return false;
        }
        
        errorMessage = string.Empty;
        return true;
    }
}
