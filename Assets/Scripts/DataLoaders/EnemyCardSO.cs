using UnityEngine;

/// <summary>
/// 敌人卡牌 ScriptableObject 包装类
/// 用于在 Editor 中可视化配置 EnemyData
/// </summary>
[CreateAssetMenu(fileName = "NewEnemyCard", menuName = "Card Data/Enemy Card")]
public class EnemyCardSO : ScriptableObject
{
    [SerializeField] private EnemyData data;
    
    /// <summary>
    /// 卡牌数据访问器（只读）
    /// </summary>
    public EnemyData Data => data;
}
