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
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        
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

/// <summary>
/// 卡牌泛型实现类 - 持有具体类型的 CardData
/// TData: 卡牌数据类型，必须继承自 CardData
/// </summary>
public abstract class Card<TData> : Card where TData : CardData
{
    [SerializeField] private TData _data;  // 卡牌数据（私有字段，通过方法注入）
    
    /// <summary>
    /// 卡牌数据访问器（只读）
    /// </summary>
    public TData Data 
    { 
        get 
        {
            if (_data == null)
            {
                Debug.LogWarning($"[Card<{typeof(TData).Name}>] 数据未初始化，卡牌ID: {gameObject.name}");
            }
            return _data; 
        }
    }
    
    public override CardCategory Category => _data != null ? _data.Category : CardCategory.Action;
    public override string CardId => _data != null ? _data.CardId : "unknown";
    public override string CardName => _data != null ? _data.CardName : "未命名卡牌";
    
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
        
        _data = data;
        InitializeCard();  // 触发子类初始化逻辑
    }
    
    protected override void InitializeCard()
    {
        // 如果数据未赋值，创建默认实例（兼容旧代码，标记为过时）
        if (_data == null)
        {
            Debug.LogWarning($"[Card<{typeof(TData).Name}>] 未通过 InitializeWithData 初始化，使用默认数据（仅用于编辑器调试）");
            _data = System.Activator.CreateInstance<TData>();
        }
        
        // 加载并设置卡牌图片
        LoadAndSetCardImage();
    }
    
    /// <summary>
    /// 从数据源加载卡牌图片并设置到 UI Image 组件
    /// </summary>
    protected void LoadAndSetCardImage()
    {
        var imageComponent = GetComponent<UnityEngine.UI.Image>();
        if (imageComponent == null)
        {
            Debug.LogWarning($"[Card] 缺少 Image 组件，无法设置图片: {name}");
            return;
        }
        
        var sprite = Data.GetSprite();
        if (sprite != null)
        {
            imageComponent.sprite = sprite;
            Debug.Log($"[Card] 成功加载图片: {Data.CardId} -> {sprite.name}");
        }
        else
        {
            Debug.LogWarning($"[Card] 未找到图片资源: {Data.CardId}, IconKey={Data.IconKey}");
            // 可选：设置默认占位图
            // imageComponent.sprite = Resources.Load<Sprite>("Sprites/Cards/placeholder");
        }
    }
}
