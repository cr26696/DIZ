using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 场景卡牌数据 - 包含场景信息和掉落池配置
/// </summary>
[System.Serializable]
public class SceneData : CardData
{
    [SerializeField] private string sceneName;                    // 场景名称
    [SerializeField] private List<string> dropPoolIds;           // 掉落池ID列表
    [SerializeField] private int visitCost;                      // 访问消耗（如AP或其他资源）
    [SerializeField] private bool isExplored;                    // 是否已探索
    
    /// <summary>
    /// 场景名称
    /// </summary>
    public string SceneName 
    { 
        get => sceneName; 
        set => sceneName = value ?? string.Empty; 
    }
    
    /// <summary>
    /// 掉落池ID列表（用于从配置中查找掉落物品）
    /// </summary>
    public List<string> DropPoolIds 
    { 
        get => dropPoolIds; 
        set => dropPoolIds = value ?? new List<string>(); 
    }
    
    /// <summary>
    /// 访问消耗
    /// </summary>
    public int VisitCost 
    { 
        get => visitCost; 
        set => visitCost = Mathf.Max(0, value); 
    }
    
    /// <summary>
    /// 是否已探索
    /// </summary>
    public bool IsExplored 
    { 
        get => isExplored; 
        set => isExplored = value; 
    }
    
    public SceneData()
    {
        Category = CardCategory.Location;
        sceneName = "未命名场景";
        dropPoolIds = new List<string>();
        visitCost = 0;
        isExplored = false;
    }
    
    public override bool ValidateData(out string errorMessage)
    {
        if (!base.ValidateData(out errorMessage))
            return false;
        
        if (string.IsNullOrEmpty(sceneName))
        {
            errorMessage = "SceneName 不能为空";
            return false;
        }
        
        if (dropPoolIds == null)
        {
            errorMessage = "DropPoolIds 不能为 null";
            return false;
        }
        
        errorMessage = string.Empty;
        return true;
    }
}
