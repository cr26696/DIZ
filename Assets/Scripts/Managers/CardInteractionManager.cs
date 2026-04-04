using UnityEngine;

/// <summary>
/// 卡牌交互管理器 - 统一处理卡牌交互逻辑
/// </summary>
public class CardInteractionManager : MonoBehaviour
{
    private static CardInteractionManager _instance;
    
    public static CardInteractionManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<CardInteractionManager>();
                if (_instance == null)
                {
                    Debug.LogError("CardInteractionManager 未找到！请确保场景中存在 CardInteractionManager 对象。");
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
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// 处理卡牌之间的交互
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>交互是否成功</returns>
    public bool ProcessInteraction(Card sourceCard, Card targetCard = null)
    {
        // 根据卡牌类型和目标卡牌类型，选择合适的交互处理器
        ICardInteraction interaction = GetInteractionForCards(sourceCard, targetCard);
        
        if (interaction == null)
        {
            Debug.LogWarning($"[CardInteractionManager] 未找到适合的交互处理器 - 源卡牌: {sourceCard.name} ({sourceCard.cardType}), 目标卡牌: {(targetCard != null ? targetCard.name : "无")}");
            return false;
        }
        
        // 检查是否可以交互
        bool canInteract = interaction.CanInteract(sourceCard, targetCard);
        
        if (canInteract)
        {
            // 执行交互
            interaction.ExecuteInteraction(sourceCard, targetCard);
            return true;
        }
        else
        {
            Debug.LogWarning($"[CardInteractionManager] 交互验证失败 - 源卡牌: {sourceCard.name}");
        }
        
        return false;
    }

    /// <summary>
    /// 获取适用于两个卡牌的交互处理器
    /// </summary>
    private ICardInteraction GetInteractionForCards(Card sourceCard, Card targetCard)
    {
        // 如果目标卡牌是敌人卡牌，且源卡牌是攻击卡，则返回攻击交互处理器
        if (targetCard != null && IsEnemyCard(targetCard) && sourceCard.cardType == Card.CardType.Attack)
        {
            return new AttackOnEnemyInteraction();
        }
        // 如果目标为空，且源卡牌是支援卡，则返回自我治疗交互处理器
        else if (targetCard == null && sourceCard.cardType == Card.CardType.Support)
        {
            return new HealSelfInteraction();
        }
        // 如果目标为空，且源卡牌是行动卡，则返回通用单卡交互处理器
        else if (targetCard == null && sourceCard.cardType == Card.CardType.Action)
        {
            return new GenericSingleCardInteraction();
        }
        
        // 默认返回null
        return null;
    }
    
    /// <summary>
    /// 检查目标卡牌是否为敌人卡牌
    /// </summary>
    private bool IsEnemyCard(Card card)
    {
        if (card == null)
        {
            return false;
        }
        
        EnemyCard enemyCard = card.GetComponent<EnemyCard>();
        return enemyCard != null;
    }
}