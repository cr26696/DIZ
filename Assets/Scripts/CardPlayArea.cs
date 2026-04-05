using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 卡牌放置区域 - 仅处理"无目标"场景（单卡使用）
/// 所有业务逻辑（AP验证、交互执行）已委托给 CardInteractionManager
/// </summary>
public class CardPlayArea : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        // 获取拖拽的卡牌对象
        Card draggedCard = eventData.pointerDrag?.GetComponent<Card>();
        
        if (draggedCard == null)
        {
            return;
        }
        
        // 查找 CardInteractionManager
        CardInteractionManager interactionManager = FindAnyObjectByType<CardInteractionManager>();
        if (interactionManager == null)
        {
            Debug.LogError("[CardPlayArea] 未找到 CardInteractionManager 实例！");
            return;
        }
        
        // 委托给 CardInteractionManager 处理交互（targetCard = null 表示无目标）
        bool result = interactionManager.ProcessInteraction(draggedCard, null);
        
        if (result)
        {
            // 交互成功，销毁卡牌
            Destroy(draggedCard.gameObject);
        }
        else
        {
            // 交互失败，返回原位
            draggedCard.ReturnToOriginalPosition();
        }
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
}