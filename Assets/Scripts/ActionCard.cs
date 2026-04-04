using UnityEngine;

/// <summary>
/// 行动卡牌 - 继承自 Card<ActionData>，持有行动专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class ActionCard : Card<ActionData>
{
    void Start()
    {
        // 如果 Inspector 中没有赋值数据，创建默认数据
        if (data == null)
        {
            data = new ActionData();
            data.CardId = "action_default";
            data.CardName = "默认行动";
            data.ActionType = ActionType.Attack;
            data.ApCost = 1;
            data.DamageValue = 5;
        }
        
        Debug.Log($"[ActionCard] 初始化: {data.CardName}, 类型={data.ActionType}, AP消耗={data.ApCost}");
    }
}
