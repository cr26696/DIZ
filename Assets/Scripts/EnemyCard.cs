using UnityEngine;

/// <summary>
/// 敌人卡牌 - 继承自 Card<EnemyData>，持有敌人专属数据
/// </summary>
[RequireComponent(typeof(CardInfoViewer))]
public class EnemyCard : Card<EnemyData>
{
    void Start()
    {
        // 如果 Inspector 中没有赋值数据，创建默认数据
        if (data == null)
        {
            data = new EnemyData();
            data.CardId = "enemy_default";
            data.CardName = "默认敌人";
            data.MaxHp = 100;
            data.CurrentHp = 100;
            data.Attack = 10;
            data.Defense = 5;
        }
        
        Debug.Log($"[EnemyCard] 初始化: {data.CardName}, HP={data.CurrentHp}/{data.MaxHp}, 攻击力={data.Attack}");
    }
    
    /// <summary>
    /// 检查是否为敌人卡牌（用于类型判断）
    /// </summary>
    public bool IsEnemyCard()
    {
        return true;
    }
}
