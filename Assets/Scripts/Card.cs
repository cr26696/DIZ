using UnityEngine;
using UnityEngine.EventSystems;

// 引用 Data 命名空间中的类型
// CardCategory, CardData 定义在 Assets/Scripts/Data/CardData.cs

/// <summary>
/// 卡牌非泛型基类 - 提供统一的类型识别和交互入口
/// 所有具体卡牌类型应继承 Card<TData>
/// </summary>
public abstract class Card : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    /// <summary>
    /// 获取卡牌数据类别（用于策略工厂匹配）
    /// </summary>
    public abstract CardCategory Category { get; }
    
    /// <summary>
    /// 获取卡牌唯一标识
    /// </summary>
    public abstract string CardId { get; }
    
    /// <summary>
    /// 获取卡牌显示名称
    /// </summary>
    public abstract string CardName { get; }
    
    private CanvasGroup canvasGroup;
    private Vector3 originalPosition;   // 记录原始位置
    private Transform originalParent;   // 记录原始父对象

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>(); 
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
        InitializeCard();
    }
    
    /// <summary>
    /// 初始化卡牌（由子类实现）
    /// </summary>
    protected abstract void InitializeCard();

    public void OnBeginDrag(PointerEventData eventData)
    {
        // 记录原始位置和父对象
        originalPosition = transform.position;
        originalParent = transform.parent;
        
        if (canvasGroup == null)
            return;

        canvasGroup.blocksRaycasts = false;
        // Debug.Log("Begin Drag");
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (canvasGroup != null)
            canvasGroup.blocksRaycasts = true;

        if (eventData == null)
        {
            ReturnToOriginalPosition();
            return;
        }

        // Debug.Log("End Drag");
        
        // 检查是否成功放置到目标区域或目标卡牌
        // 如果没有有效的放置目标，则回到原始位置
        bool droppedOnValidTarget = false;
        
        var targetObject = eventData.pointerCurrentRaycast.gameObject;
        if (targetObject == null)
            targetObject = eventData.pointerEnter;

        if (targetObject != null)
        {
            if (targetObject.GetComponent<CardPlayArea>() != null)
                droppedOnValidTarget = true;
            else if (targetObject.GetComponent<Card>() != null)
                droppedOnValidTarget = true;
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
        
        if (draggedCard == null) return;
        
        if (draggedCard == this) return;
        
        // 查找 CardInteractionManager
        CardInteractionManager interactionManager = FindAnyObjectByType<CardInteractionManager>();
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
            transform.SetParent(originalParent);

        transform.position = originalPosition;
        Debug.Log("回到原始位置");
    }
}
//OPT 无法作为可获取的卡牌基类。在cardView需要时无法满足
/// <summary>
/// 卡牌泛型实现类 - 持有具体类型的 CardData
/// TData: 卡牌数据类型，必须继承自 CardData
/// </summary>
public abstract class Card<TData> : Card where TData : CardData
{
    [SerializeField] private TData data;  // 卡牌数据（私有字段，通过方法注入）
    
    /// <summary>
    /// 卡牌数据访问器（只读）
    /// </summary>
    public TData Data 
    { 
        get 
        {
            if (data == null)
                Debug.LogWarning($"[Card<{typeof(TData).Name}>] 数据未初始化，gameObject: {gameObject.name}");

            return data; 
        }
    }
    
    public override CardCategory Category => data != null ? data.Category : CardCategory.Action;
    public override string CardId => data != null ? data.CardId : "unknown";
    public override string CardName => data != null ? data.CardName : "未命名卡牌";
    
    /// <summary>
    /// 通过外部注入的数据初始化卡牌（推荐方式）
    /// </summary>
    /// <param name="data">已加载的卡牌数据</param>
    public void InitializeWithData(TData data)
    {
        if (data == null)
        {
            Debug.LogError($"[Card<{typeof(TData).Name}>] 尝试初始化空数据");
            return;
        }
        
        this.data = data;
        InitializeCard();  // 触发子类初始化逻辑
        SyncComponentsFromData();
        OnDataInitialized();
    }

    /// <summary>
    /// 将注入的 CardData 同步到挂载的能力组件
    /// </summary>
    protected virtual void SyncComponentsFromData()
    {
        var components = GetComponents<MonoBehaviour>();
        foreach (var component in components)
        {
            if (component is IComponentDataBridge bridge)
            {
                bridge.SyncFromCardData(data);
            }
        }
    }

    /// <summary>
    /// 数据注入完成后回调，供子类触发变更事件
    /// </summary>
    protected virtual void OnDataInitialized()
    {
    }
    
    protected override void InitializeCard()
    {
        // 兜底：若未通过 InitializeWithData 注入定义数据，则创建默认实例用于调试。
        if (data == null)
        {
            Debug.LogWarning($"[Card<{typeof(TData).Name}>] 未通过 InitializeWithData 初始化，使用默认数据（仅用于编辑器调试）");
            data = System.Activator.CreateInstance<TData>();
        }
        
        // 注意：UI 刷新逻辑已迁移至 CardView，此处不再处理显示相关逻辑
    }
}
