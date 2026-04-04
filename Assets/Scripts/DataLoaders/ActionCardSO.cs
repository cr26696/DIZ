using UnityEngine;

/// <summary>
/// 行动卡牌 ScriptableObject 包装类
/// 用于在 Editor 中可视化配置 ActionData
/// </summary>
[CreateAssetMenu(fileName = "NewActionCard", menuName = "Card Data/Action Card")]
public class ActionCardSO : ScriptableObject
{
    [SerializeField] private ActionData data;
    
    /// <summary>
    /// 卡牌数据访问器（只读）
    /// </summary>
    public ActionData Data => data;
}
