using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 卡牌视图组件 - 负责卡牌的 UI 表现与数据刷新
/// </summary>
public class CardView : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("卡牌主图片")]
    public Image cardImage;
    
    [Tooltip("卡牌名称文本")]
    public TextMeshProUGUI nameText;
    
    [Tooltip("卡牌描述文本")]
    public TextMeshProUGUI descriptionText;

    [Header("Specific Stats (Optional)")]
    [Tooltip("行动卡消耗值")]
    public TextMeshProUGUI actionCostText;
    
    [Tooltip("敌人卡攻击力")]
    public TextMeshProUGUI enemyAttackText;
    
    [Tooltip("敌人卡生命值")]
    public TextMeshProUGUI enemyHealthText;

    void Awake()
    {
        // 优先使用 Inspector 关联的引用，若为空则尝试精确查找
        if (cardImage == null)
            cardImage = transform.Find("CardImage")?.GetComponent<Image>();
        
        if (nameText == null)
            nameText = transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            
        if (descriptionText == null)
            descriptionText = transform.Find("DescriptionText")?.GetComponent<TextMeshProUGUI>();
    }

    /// <summary>
    /// 根据卡牌数据刷新 UI 显示
    /// </summary>
    public void Refresh(CardData data)
    {
        if (data == null) return;

        // 1. 刷新通用信息
        if (cardImage != null)
        {
            Sprite sprite = data.GetSprite();
            cardImage.sprite = sprite;
            cardImage.enabled = (sprite != null);
        }

        if (nameText != null)
            nameText.text = data.CardName;

        if (descriptionText != null)
            descriptionText.text = data.Description;
        
        //TODO 添加新类型特殊属性刷新
        // 2. 刷新特有属性（根据数据类型判断）
        if (data is ActionData actionData && actionCostText != null)
        {
            actionCostText.text = $"Cost: {actionData.ApCost}";
        }
        else if (data is EnemyData enemyData)
        {
            if (enemyAttackText != null) enemyAttackText.text = enemyData.Attack.ToString();
            if (enemyHealthText != null) enemyHealthText.text = enemyData.CurrentHp.ToString();
        }

    }
}
