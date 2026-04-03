using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    // 卡牌类型枚举
    public enum CardType
    {
        Attack,     // 攻击牌
        Action,     // 行动牌
        Support     // 支援牌
    }

    // 卡牌数据字段
    public CardType cardType;      // 卡牌类型
    public int apCost = 1;         // AP消耗
    public int damageValue = 2;    // 伤害值（仅攻击牌使用）
    public int healValue = 2;      // 治疗值（仅支援牌使用）

    private CanvasGroup canvasGroup;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>(); 
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
        Debug.Log("Begin Drag");
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        Debug.Log("End Drag");
    }
}