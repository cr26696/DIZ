using UnityEngine;
using UnityEngine.EventSystems;

public class CardPlayArea : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        // 获取拖拽的卡牌对象
        Card draggedCard = eventData.pointerDrag.GetComponent<Card>();
        
        if (draggedCard == null) return;

        // 检查 AP 是否足够
        if (battleInfo.Instance != null && battleInfo.Instance.playerAP < draggedCard.apCost)
        {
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
        }
    }

    // 攻击牌效果
    private void OnAttackCardPlayed(Card card)
    {
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdatePlayerAP(-card.apCost);
            battleInfo.Instance.UpdateEnemyHP(-card.damageValue);
        }
    }

    // 行动牌效果
    private void OnActionCardPlayed(Card card)
    {
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdatePlayerAP(-card.apCost);
        }
    }

    // 支援牌效果
    private void OnSupportCardPlayed(Card card)
    {
        if (battleInfo.Instance != null)
        {
            battleInfo.Instance.UpdatePlayerAP(-card.apCost);
            battleInfo.Instance.UpdatePlayerHP(card.healValue);
        }
    }
}