using UnityEngine;

/// <summary>
/// 场景卡牌 ScriptableObject 包装类
/// 用于在 Editor 中可视化配置 SceneData
/// </summary>
[CreateAssetMenu(fileName = "NewSceneCard", menuName = "Card Data/Scene Card")]
public class SceneCardSO : ScriptableObject
{
    [SerializeField] private SceneData data;
    
    /// <summary>
    /// 卡牌数据访问器（只读）
    /// </summary>
    public SceneData Data => data;
}
