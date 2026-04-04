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
        
        // 初始化时列出所有注册的策略（调试用）
        CardInteractionStrategyFactory.ListRegisteredStrategies();
    }

    /// <summary>
    /// 处理卡牌之间的交互
    /// </summary>
    /// <param name="sourceCard">源卡牌</param>
    /// <param name="targetCard">目标卡牌（可能为空）</param>
    /// <returns>交互是否成功</returns>
    public bool ProcessInteraction(Card sourceCard, Card targetCard = null)
    {
        // 通过策略工厂获取合适的交互处理器
        ICardInteraction interaction = CardInteractionStrategyFactory.GetStrategy(sourceCard, targetCard);
        
        if (interaction == null)
        {
            Debug.LogWarning($"[CardInteractionManager] 未找到适合的交互处理器 - 源卡牌: {sourceCard.CardName} ({sourceCard.Category})");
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
            Debug.LogWarning($"[CardInteractionManager] 交互验证失败 - 源卡牌: {sourceCard.CardName}");
        }
        
        return false;
    }
}