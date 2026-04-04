using UnityEngine;

/// <summary>
/// 敌人卡牌 - 继承自 Card<EnemyData>，持有敌人专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class EnemyCard : Card<EnemyData>
{
    void Start()
    {
        // 如果未通过 Factory 注入数据，使用默认数据（兼容旧逻辑）
        if (Data == null)
        {
            var defaultData = new EnemyData();
            defaultData.CardId = "enemy_default";
            defaultData.CardName = "默认敌人";
            defaultData.MaxHp = 100;
            defaultData.CurrentHp = 100;
            defaultData.Attack = 10;
            defaultData.Defense = 5;
            InitializeWithData(defaultData);
        }
        
        Debug.Log($"[EnemyCard] 初始化: {Data.CardName}, HP={Data.CurrentHp}/{Data.MaxHp}, 攻击力={Data.Attack}");
    }

    /// <summary>
    /// 检查是否为敌人卡牌（用于类型判断）
    /// </summary>
    public bool IsEnemyCard()
    {
        return true;
    }
}
