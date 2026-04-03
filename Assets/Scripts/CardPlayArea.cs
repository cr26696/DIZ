using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CardPlayArea : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        // 获取拖拽的卡牌对象
        Card draggedCard = eventData.pointerDrag.GetComponent<Card>();
        
        if (draggedCard == null)
        {
            Debug.Log("拖拽的对象不是卡牌");
            return;
        }

        // 检测玩家当前 AP 是否足够
        if (battleInfo.Instance != null && battleInfo.Instance.playerAP < draggedCard.apCost)
        {
            Debug.Log($"AP 不足！需要 {draggedCard.apCost}，当前只有 {battleInfo.Instance.playerAP}");
            
            // 在战斗日志中提示（英文）
            if (BattleLogPanel.Instance != null)
            {
                BattleLogPanel.Instance.AddLogEntry($"Not enough AP! Need {draggedCard.apCost}, but only have {battleInfo.Instance.playerAP}.");
            }
            return;
        }

        // 根据卡牌类型调用对应效果
        switch (draggedCard.cardType)
        {
            case Card.CardType.Attack:
                OnAttackCardPlayed(draggedCard);
                break;
            case Card.CardType.Action:
                OnActionCardPlayed(draggedCard);
                break;
            case Card.CardType.Support:
                OnSupportCardPlayed(draggedCard);
                break;
            default:
                Debug.Log("未知的卡牌类型");
                break;
        }
        
        // 卡牌效果执行成功后，销毁卡牌对象
        Destroy(eventData.pointerDrag.gameObject);
        Debug.Log("卡牌已使用并销毁");
    }

    /// <summary>
    /// 结束当前回合，恢复玩家 AP 至最大值
    /// 可通过 Unity UI Button 的 OnClick 事件调用
    /// </summary>
    public void EndTurn()
    {
        // 委托给 GameManager 处理回合结束逻辑
        if (GameManager.Instance != null)
        {
            GameManager.Instance.EndTurn();
        }
        else
        {
            Debug.LogError("GameManager 未找到，无法结束回合！");
        }
    }

    // 攻击牌效果
    private void OnAttackCardPlayed(Card card)
    {
        Debug.Log($"【攻击牌】对敌人造成 {card.damageValue} 点伤害！");
        // 消耗 AP 并对敌人造成伤害
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdatePlayerAP(-card.apCost);
            battleInfo.Instance.UpdateEnemyHP(-card.damageValue);
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Attack Card, dealt {card.damageValue} damage to enemy!");
        }
    }

    // 行动牌效果
    private void OnActionCardPlayed(Card card)
    {
        Debug.Log($"【行动牌】消耗 {card.apCost} AP，执行行动效果！");
        // 消耗 AP
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdatePlayerAP(-card.apCost);
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Action Card, consumed {card.apCost} AP!");
        }
    }

    // 支援牌效果
    private void OnSupportCardPlayed(Card card)
    {
        Debug.Log($"【支援牌】恢复 {card.healValue} 点 HP！");
        // 消耗 AP 并恢复玩家 HP
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdatePlayerAP(-card.apCost);
            battleInfo.Instance.UpdatePlayerHP(card.healValue);
        }
        
        // 添加战斗日志
        if (BattleLogPanel.Instance != null)
        {
            BattleLogPanel.Instance.AddLogEntry($"Player used Support Card, restored {card.healValue} HP!");
        }
    }
}