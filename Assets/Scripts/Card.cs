using UnityEngine;
using UnityEngine.EventSystems;

public class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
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
    private Vector3 originalPosition;  // 记录原始位置
    private Transform originalParent;  // 记录原始父对象

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>(); 
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 记录原始位置和父对象
        originalPosition = transform.position;
        originalParent = transform.parent;
        
        canvasGroup.blocksRaycasts = false;
        // Debug.Log("Begin Drag");
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        // Debug.Log("End Drag");
        
        // 检查是否成功放置到目标区域或目标卡牌
        // 如果没有有效的放置目标，则回到原始位置
        bool droppedOnValidTarget = false;
        
        if (eventData.pointerCurrentRaycast.gameObject != null)
        {
            // 检查是否放置到 CardPlayArea
            if (eventData.pointerCurrentRaycast.gameObject.GetComponent<CardPlayArea>() != null)
            {
                droppedOnValidTarget = true;
            }
            // 检查是否放置到其他卡牌（包括敌人卡牌）
            else if (eventData.pointerCurrentRaycast.gameObject.GetComponent<Card>() != null)
            {
                droppedOnValidTarget = true;
            }
        }
        
        if (!droppedOnValidTarget)
        {
            ReturnToOriginalPosition();
        }
    }

    /// <summary>
    /// 当其他卡牌被拖拽并放置到这张卡牌上时触发
    /// </summary>
    public void OnDrop(PointerEventData eventData)
    {
        // 获取拖拽的源卡牌
        Card draggedCard = eventData.pointerDrag?.GetComponent<Card>();
        
        if (draggedCard == null)
        {
            return;
        }
        
        if (draggedCard == this)
        {
            return;
        }
        
        // 查找 CardInteractionManager
        CardInteractionManager interactionManager = FindObjectOfType<CardInteractionManager>();
        if (interactionManager == null)
        {
            Debug.LogError("[Card.OnDrop] 未找到 CardInteractionManager 实例！");
            return;
        }
        
        // 委托给 CardInteractionManager 处理交互
        bool result = interactionManager.ProcessInteraction(draggedCard, this);
        
        if (result)
        {
            // 交互成功，销毁拖拽的卡牌
            Destroy(draggedCard.gameObject);
        }
        else
        {
            // 交互失败，返回原位
            draggedCard.ReturnToOriginalPosition();
        }
    }

    /// <summary>
    /// 回到拖拽开始时的原始位置
    /// </summary>
    public void ReturnToOriginalPosition()
    {
        if (originalParent != null)
        {
            transform.SetParent(originalParent);
        }
        transform.position = originalPosition;
        Debug.Log("回到原始位置");
    }
}