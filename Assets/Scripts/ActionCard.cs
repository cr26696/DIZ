using UnityEngine;

/// <summary>
/// 行动卡牌 - 继承自 Card<ActionData>，持有行动专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class ActionCard : Card<ActionData>
{
    void Start()
    {
        // 如果未通过 Factory 注入数据，使用默认数据（兼容旧逻辑）
        if (Data == null)
        {
            var defaultData = new ActionData();
            defaultData.CardId = "action_default";
            defaultData.CardName = "默认行动";
            defaultData.ActionType = ActionType.Attack;
            defaultData.ApCost = 1;
            defaultData.DamageValue = 5;
            InitializeWithData(defaultData);
        }
        
        // Debug.Log($"[ActionCard] 初始化: {Data.CardName}, 类型={Data.ActionType}, AP消耗={Data.ApCost}");
    }
}
