using UnityEngine;

/// <summary>
/// 场景卡牌 - 继承自 Card<SceneData>，持有场景专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class LocationCard : Card<SceneData>
{
    void Start()
    {
        // 如果未通过 Factory 注入数据，使用默认数据（兼容旧逻辑）
        if (Data == null)
        {
            var defaultData = new SceneData();
            defaultData.CardId = "location_default";
            defaultData.CardName = "默认场景";
            defaultData.SceneName = "未知地点";
            defaultData.VisitCost = 0;
            InitializeWithData(defaultData);
        }
        
        Debug.Log($"[LocationCard] 初始化: {Data.CardName}, 场景={Data.SceneName}");
    }
}
