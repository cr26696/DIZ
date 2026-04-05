using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 卡牌信息查看器 - 处理鼠标点击卡牌时显示详细信息
/// </summary>
public class CardInfoViewer : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        // 只响应鼠标左键点击
        if (eventData.button != PointerEventData.InputButton.Left)
            return;
        
        // 获取被点击的卡牌
        Card clickedCard = GetComponent<Card>();
        if (clickedCard == null)
            return;
        
        // 根据卡牌类型显示不同信息
        DisplayCardInfo(clickedCard);
    }
    
    /// <summary>
    /// 显示卡牌详细信息到日志
    /// </summary>
    private void DisplayCardInfo(Card card)
    {
        switch (card)
        {
            case ActionCard actionCard:
                LogActionCardInfo(actionCard);
                break;
            
            case EnemyCard enemyCard:
                LogEnemyCardInfo(enemyCard);
                break;
            
            case LocationCard locationCard:
                // TODO: 场景卡信息显示待实现
                Debug.Log($"[CardInfo] 场景卡: {locationCard.Data.CardName} (详情待实现)");
                break;
            
            default:
                Debug.LogWarning($"[CardInfo] 未知的卡牌类型: {card.GetType().Name}");
                break;
        }
    }
    
    /// <summary>
    /// 记录行动卡信息
    /// </summary>
    private void LogActionCardInfo(ActionCard actionCard)
    {
        var data = actionCard.Data;
        
        string info = $"【行动卡】{data.CardName} | AP消耗: {data.ApCost}";
        
        // 根据行动类型显示对应属性
        switch (data.ActionType)
        {
            case ActionType.Attack:
                info += $" | 攻击力: {data.DamageValue}";
                break;
            case ActionType.Heal:
                info += $" | 恢复值: {data.HealValue}";
                break;
            case ActionType.Move:
                info += $" | 移动距离: {data.MoveRange}";
                break;
            case ActionType.Equip:
                info += $" | 装备ID: {data.EquipmentId}";
                break;
        }
        
        Debug.Log(info);
    }
    
    /// <summary>
    /// 记录敌人卡信息
    /// </summary>
    private void LogEnemyCardInfo(EnemyCard enemyCard)
    {
        var health = enemyCard.GetComponent<IHealthComponent>();
        var attack = enemyCard.GetComponent<IAttackPresentationSource>();

        string hpText = health != null ? $"{health.CurrentHp}/{health.MaxHp}" : "N/A";
        int attackValue = attack != null ? attack.Attack : 0;
        string info = $"【敌人卡】{enemyCard.CardName} | HP: {hpText} | 攻击力: {attackValue}";
        
        Debug.Log(info);
    }
}
