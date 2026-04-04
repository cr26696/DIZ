using UnityEngine;

/// <summary>
/// 场景卡牌 - 继承自 Card<SceneData>，持有场景专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class LocationCard : Card<SceneData>
{
    void Start()
    {
        // 如果 Inspector 中没有赋值数据，创建默认数据
        if (data == null)
        {
            data = new SceneData();
            data.CardId = "location_default";
            data.CardName = "默认场景";
            data.SceneName = "未知地点";
            data.VisitCost = 0;
        }
        
        Debug.Log($"[LocationCard] 初始化: {data.CardName}, 场景={data.SceneName}");
    }
}
