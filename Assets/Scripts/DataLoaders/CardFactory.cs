using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 卡牌工厂 - 负责根据 cardId 从数据源加载数据并实例化卡牌对象
/// </summary>
public class CardFactory
{
    private readonly ICardDataSource dataSource;
    private readonly Dictionary<CardCategory, GameObject> prefabCache = new Dictionary<CardCategory, GameObject>();
    
    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="dataSource">数据源实例</param>
    public CardFactory(ICardDataSource dataSource)
    {
        this.dataSource = dataSource;
        InitializePrefabCache();
    }
    
    /// <summary>
    /// 初始化预制体缓存
    /// </summary>
    private void InitializePrefabCache()
    {
        // TODO: 预制体路径待配置，当前使用占位路径
        // 实际使用时需确保预制体存在于 Resources/Prefabs/Cards/ 目录
        prefabCache[CardCategory.Action] = Resources.Load<GameObject>("Prefabs/Cards/ActionCard");
        prefabCache[CardCategory.Enemy] = Resources.Load<GameObject>("Prefabs/Cards/EnemyCard");
        prefabCache[CardCategory.Location] = Resources.Load<GameObject>("Prefabs/Cards/LocationCard");
        
        // 验证预制体是否加载成功
        foreach (var kvp in prefabCache)
        {
            if (kvp.Value == null)
            {
                Debug.LogWarning($"[CardFactory] 未找到预制体: Prefabs/Cards/{kvp.Key}Card");
            }
        }
    }
    
    /// <summary>
    /// 根据 cardId 创建卡牌对象
    /// </summary>
    /// <param name="cardId">卡牌唯一标识符</param>
    /// <param name="parent">父节点（可选）</param>
    /// <returns>创建的卡牌对象，失败返回 null</returns>
    public Card CreateCard(string cardId, Transform parent = null)
    {
        if (!dataSource.HasCardData(cardId))
        {
            Debug.LogError($"[CardFactory] 卡牌数据不存在: {cardId}");
            return null;
        }
        
        // 1. 确定卡牌类别（通过 ID 前缀或查询数据）
        var category = DetermineCategory(cardId);
        
        // 2. 获取对应预制体
        if (!prefabCache.ContainsKey(category) || prefabCache[category] == null)
        {
            Debug.LogError($"[CardFactory] 预制体未配置: {category}");
            return null;
        }
        
        var prefab = prefabCache[category];
        
        // 3. 实例化预制体
        var instance = Object.Instantiate(prefab, parent);
        instance.name = $"{cardId}_Instance";
        
        // 4. 重置 Transform
        instance.transform.localPosition = Vector3.zero;
        instance.transform.localRotation = Quaternion.identity;
        instance.transform.localScale = Vector3.one;
        
        // 5. 根据类别加载数据并初始化
        var card = instance.GetComponent<Card>();
        if (card == null)
        {
            Debug.LogError($"[CardFactory] 预制体缺少 Card 组件: {prefab.name}");
            Object.Destroy(instance);
            return null;
        }
        
        InitializeCardWithData(card, cardId, category);
        
        return card;
    }
    
    /// <summary>
    /// 根据 cardId 前缀确定卡牌类别
    /// </summary>
    private CardCategory DetermineCategory(string cardId)
    {
        if (cardId.StartsWith("action_"))
            return CardCategory.Action;

        if (cardId.StartsWith("enemy_"))
            return CardCategory.Enemy;

        if (cardId.StartsWith("scene_") || cardId.StartsWith("location_"))
            return CardCategory.Location;
        
        // 默认尝试从数据源查询
        Debug.LogWarning($"[CardFactory] 无法从 ID 判断类别: {cardId}，默认为 Action");
        return CardCategory.Action;
    }
    
    /// <summary>
    /// 根据类别初始化卡牌数据
    /// </summary>
    private void InitializeCardWithData(Card card, string cardId, CardCategory category)
    {
        switch (category)
        {
            case CardCategory.Action:
                InitializeActionCard(card, cardId);
                break;
                
            case CardCategory.Enemy:
                InitializeEnemyCard(card, cardId);
                break;
                
            case CardCategory.Location:
                InitializeLocationCard(card, cardId);
                break;
        }
    }

    private void InitializeActionCard(Card card, string cardId)
    {
        if (card is not ActionCard actionCard) return;

        var data = dataSource.LoadCardData<ActionData>(cardId);
        if (data == null) return;

        actionCard.InitializeWithData(data);
    }

    private void InitializeEnemyCard(Card card, string cardId)
    {
        if (card is not EnemyCard enemyCard) return;

        var data = dataSource.LoadCardData<EnemyData>(cardId);
        if (data == null) return;

        enemyCard.InitializeWithData(data);
    }

    private void InitializeLocationCard(Card card, string cardId)
    {
        if (card is not LocationCard locationCard) return;

        var data = dataSource.LoadCardData<SceneData>(cardId);
        if (data == null) return;

        locationCard.InitializeWithData(data);
    }
}
