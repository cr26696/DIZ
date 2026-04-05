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
    [Header("玩家卡特有属性")]
    // HP AP buff 体力 装备 位置等
    public TextMeshProUGUI playerHpText;
    public TextMeshProUGUI playerApText;
    [Header("行动卡特有属性")]
    [Tooltip("行动卡消耗值")]
    public TextMeshProUGUI actionCostText;
    [Header("敌人卡特有属性")]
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

        // 2. 玩家属性刷新
        if (data is PlayerData playerData)
        {   
            if (playerApText != null) playerApText.text = $"{playerData.CurrentAp}/{playerData.MaxAp}";
            if (playerHpText != null) playerHpText.text = $"{playerData.CurrentHp}/{playerData.MaxHp}";
        }
        // 3. 敌人属性刷新
        else if (data is EnemyData enemyData)
        {
            if (enemyAttackText != null) enemyAttackText.text = enemyData.Attack.ToString();
            if (enemyHealthText != null) enemyHealthText.text = enemyData.CurrentHp.ToString();
        }
        else if (data is ActionData actionData)
        {
            if (actionCostText != null) actionCostText.text = $"Cost: {actionData.ApCost}";
        }


    }
}
