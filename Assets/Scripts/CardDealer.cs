using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 发牌管理器 - 负责在每回合向手牌区域发放卡牌
/// </summary>
public class CardDealer : MonoBehaviour
{
    [Header("References")]
    [Tooltip("手牌区域的父节点（BottomPanel_HandAreat）")]
    public Transform handAreaParent;
    
    [Header("Data Source Configuration")]
    [Tooltip("数据源实例（自动查找或手动指定）")]
    public ICardDataSource dataSource;
    
    private CardFactory _cardFactory;
    
    /// <summary>
    /// 单例实例
    /// </summary>
    private static CardDealer _instance;
    public static CardDealer Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<CardDealer>();
                if (_instance == null)
                {
                    Debug.LogError("CardDealer 未找到！请确保场景中存在 CardDealer 对象。");
                }
            }
            return _instance;
        }
    }

    void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        
        _instance = this;
    }

    void Start()
    {
        // 初始化数据源和工厂
        InitializeDataSource();
        
        // 游戏开始时发一次牌
        DealCardsForTurn();
    }
    
    /// <summary>
    /// 初始化数据源和卡牌工厂
    /// </summary>
    private void InitializeDataSource()
    {
        // 1. 如果未手动指定数据源，创建默认的 SO 数据源
        if (dataSource == null)
        {
            var soDataSource = new ScriptableObjectDataSource();
            soDataSource.PreloadAll();
            dataSource = soDataSource;
            Debug.Log("[CardDealer] 使用默认 ScriptableObjectDataSource");
        }
        
        // 2. 创建卡牌工厂
        _cardFactory = new CardFactory(dataSource);
        Debug.Log("[CardDealer] 卡牌工厂初始化完成");
    }

    /// <summary>
    /// 为当前回合发放卡牌（调用此方法会先清空手牌）
    /// </summary>
    public void DealCardsForTurn()
    {
        if (handAreaParent == null)
        {
            Debug.LogError("Hand Area Parent 未设置！请在 Inspector 中指定 BottomPanel_HandAreat 节点。");
            return;
        }
        
        if (_cardFactory == null)
        {
            Debug.LogError("CardFactory 未初始化！");
            return;
        }
        
        // 1. 清空现有手牌
        ClearHandArea();
        
        // 2. 从数据源加载并发放卡牌（示例：发放所有 Action 类型卡牌）
        var actionCards = dataSource.LoadAllCardsByCategory<ActionData>(CardCategory.Action);
        
        Debug.Log($"[CardDealer] 找到 {actionCards.Count} 张 Action 卡牌数据");
        
        if (actionCards.Count == 0)
        {
            Debug.LogWarning("[CardDealer] 未找到任何 Action 卡牌数据，使用测试数据");
            // TODO: 临时fallback，后期移除
            SpawnTestCards();
            return;
        }
        
        // 3. 根据数据创建卡牌对象
        int spawnedCount = 0;
        int failedCount = 0;
        foreach (var cardData in actionCards)
        {
            string spriteName = cardData.CardImage != null ? cardData.CardImage.name : "null";
            Debug.Log($"[CardDealer] 尝试创建卡牌: {cardData.CardId} - {cardData.CardName}, Sprite={spriteName}");
            var card = _cardFactory.CreateCard(cardData.CardId, handAreaParent);
            if (card != null)
            {
                spawnedCount++;
                var img = card.GetComponent<UnityEngine.UI.Image>();
                string finalSprite = img?.sprite != null ? img.sprite.name : "null";
                Debug.Log($"[CardDealer] ✓ 成功创建: {cardData.CardId}, Image.sprite={finalSprite}");
            }
            else
            {
                failedCount++;
                Debug.LogError($"[CardDealer] ✗ 创建失败: {cardData.CardId}");
            }
        }
        
        Debug.Log($"[CardDealer] 发牌完成 - 成功: {spawnedCount}, 失败: {failedCount}");

    }
    
    /// <summary>
    /// 生成测试卡牌（临时方案，后期移除）
    /// </summary>
    private void SpawnTestCards()
    {
        // TODO: 这里应该从预制体创建卡牌，但由于子类 Start() 被注释，暂时跳过
        Debug.LogWarning("[CardDealer] 测试卡牌功能暂未实现，等待阶段二.5 修复子类");
    }

    /// <summary>
    /// 清空手牌区域
    /// </summary>
    private void ClearHandArea()
    {
        if (handAreaParent == null) return;
        
        // 销毁所有子对象
        for (int i = handAreaParent.childCount - 1; i >= 0; i--)
        {
            Destroy(handAreaParent.GetChild(i).gameObject);
        }
        
        Debug.Log("[CardDealer] 手牌区域已清空");
    }
}
