using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;

/// <summary>
/// 卡牌视图组件 - 负责卡牌的 UI 表现与数据刷新
/// </summary>
public class CardView : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("卡牌主图片")]
    [FormerlySerializedAs("cardImage")]
    public Image CardImage;
    
    [Tooltip("卡牌名称文本")]
    [FormerlySerializedAs("nameText")]
    public TextMeshProUGUI NameText;
    
    [Tooltip("卡牌描述文本")]
    [FormerlySerializedAs("descriptionText")]
    public TextMeshProUGUI DescriptionText;
    [Header("玩家卡特有属性")]
    // HP AP buff 体力 装备 位置等
    [FormerlySerializedAs("playerHpText")]
    public TextMeshProUGUI PlayerHpText;
    [FormerlySerializedAs("playerApText")]
    public TextMeshProUGUI PlayerApText;
    [Header("行动卡特有属性")]
    [Tooltip("行动卡消耗值")]
    [FormerlySerializedAs("actionCostText")]
    public TextMeshProUGUI ActionCostText;
    [Header("敌人卡特有属性")]
    [Tooltip("敌人卡攻击力")]
    [FormerlySerializedAs("enemyAttackText")]
    public TextMeshProUGUI EnemyAttackText;
    
    [Tooltip("敌人卡生命值")]
    [FormerlySerializedAs("enemyHealthText")]
    public TextMeshProUGUI EnemyHealthText;

    private PlayerCard _playerCard;
    private EnemyCard _enemyCard;
    private ActionCard _actionCard;
    private ICardPresentationSource presentationSource;
    private IApPresentationSource apSource;
    private IAttackPresentationSource attackSource;
    private IActionCostPresentationSource actionCostSource;
    private IHealthComponent healthComponent;

    void Awake()
    {
        // 优先使用 Inspector 关联的引用，若为空则尝试精确查找
        if (CardImage == null)
            CardImage = transform.Find("CardImage")?.GetComponent<Image>();
        
        if (NameText == null)
            NameText = transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            
        if (DescriptionText == null)
            DescriptionText = transform.Find("DescriptionText")?.GetComponent<TextMeshProUGUI>();

        _playerCard = GetComponent<PlayerCard>();
        _enemyCard = GetComponent<EnemyCard>();
        _actionCard = GetComponent<ActionCard>();
        presentationSource = GetComponent<ICardPresentationSource>();
        apSource = GetComponent<IApPresentationSource>();
        attackSource = GetComponent<IAttackPresentationSource>();
        actionCostSource = GetComponent<IActionCostPresentationSource>();
        healthComponent = GetComponent<IHealthComponent>();
    }

    void OnEnable()
    {
        BindCardEvents();
        SyncCurrentData();
    }

    void OnDisable()
    {
        UnbindCardEvents();
    }

    private void BindCardEvents()
    {
        if (presentationSource != null)
        {
            presentationSource.CardNameChanged += HandleCardNameChanged;
            presentationSource.DescriptionChanged += HandleDescriptionChanged;
            presentationSource.CardImageChanged += HandleCardImageChanged;
        }

        if (apSource != null)
        {
            apSource.ApChanged += HandleApChanged;
            apSource.MaxApChanged += HandleMaxApChanged;
        }

        if (attackSource != null)
        {
            attackSource.AttackChanged += HandleAttackChanged;
        }

        if (healthComponent != null)
        {
            healthComponent.HpChanged += HandleHpChanged;
            healthComponent.MaxHpChanged += HandleMaxHpChanged;
        }

        if (_actionCard != null)
        {
            _actionCard.DamageValueChanged += HandleDamageValueChanged;
            _actionCard.HealValueChanged += HandleHealValueChanged;
        }

        if (actionCostSource != null)
        {
            actionCostSource.ApCostChanged += HandleApCostChanged;
        }
    }

    private void UnbindCardEvents()
    {
        if (presentationSource != null)
        {
            presentationSource.CardNameChanged -= HandleCardNameChanged;
            presentationSource.DescriptionChanged -= HandleDescriptionChanged;
            presentationSource.CardImageChanged -= HandleCardImageChanged;
        }

        if (apSource != null)
        {
            apSource.ApChanged -= HandleApChanged;
            apSource.MaxApChanged -= HandleMaxApChanged;
        }

        if (attackSource != null)
        {
            attackSource.AttackChanged -= HandleAttackChanged;
        }

        if (healthComponent != null)
        {
            healthComponent.HpChanged -= HandleHpChanged;
            healthComponent.MaxHpChanged -= HandleMaxHpChanged;
        }

        if (_actionCard != null)
        {
            _actionCard.DamageValueChanged -= HandleDamageValueChanged;
            _actionCard.HealValueChanged -= HandleHealValueChanged;
        }

        if (actionCostSource != null)
        {
            actionCostSource.ApCostChanged -= HandleApCostChanged;
        }
    }

    private void HandleCardNameChanged(string newName)
    {
        if (NameText != null)
            NameText.text = newName;
    }

    private void HandleDescriptionChanged(string newDescription)
    {
        if (DescriptionText != null)
            DescriptionText.text = newDescription;
    }

    private void HandleCardImageChanged(Sprite newSprite)
    {
        if (CardImage == null) return;

        CardImage.sprite = newSprite;
        CardImage.enabled = newSprite != null;
    }

    private void HandleHpChanged(int _)
    {
        if (healthComponent == null)
            return;

        if (_playerCard != null && PlayerHpText != null)
            PlayerHpText.text = $"{healthComponent.CurrentHp}/{healthComponent.MaxHp}";

        if (_enemyCard != null && EnemyHealthText != null)
            EnemyHealthText.text = healthComponent.CurrentHp.ToString();
    }

    private void HandleMaxHpChanged(int _)
    {
        HandleHpChanged(_);
    }

    private void HandleApChanged(int _)
    {
        if (apSource != null && PlayerApText != null)
            PlayerApText.text = $"{apSource.CurrentAp}/{apSource.MaxAp}";
    }

    private void HandleMaxApChanged(int _)
    {
        HandleApChanged(_);
    }

    private void HandleAttackChanged(int _)
    {
        if (attackSource != null && EnemyAttackText != null)
            EnemyAttackText.text = attackSource.Attack.ToString();
    }

    private void HandleApCostChanged(int _)
    {
        if (actionCostSource != null && ActionCostText != null)
            ActionCostText.text = $"Cost: {actionCostSource.ApCost}";
    }

    private void HandleDamageValueChanged(int _)
    {
    }

    private void HandleHealValueChanged(int _)
    {
    }

    private void SyncCurrentData()
    {
        if (presentationSource?.CurrentData == null)
            return;

        Refresh(presentationSource.CurrentData);
    }

    /// <summary>
    /// 根据卡牌数据刷新 UI 显示
    /// </summary>
    public void Refresh(CardData data)
    {
        if (data == null) return;

        // 1. 刷新通用信息
        if (CardImage != null)
        {
            Sprite sprite = data.GetSprite();
            CardImage.sprite = sprite;
            CardImage.enabled = sprite != null;
        }

        if (NameText != null)
            NameText.text = data.CardName;

        if (DescriptionText != null)
            DescriptionText.text = data.Description;
        
        // 2. 特殊属性刷新（通过展示接口读取，避免依赖具体业务类型）
        if (apSource != null && PlayerApText != null)
            PlayerApText.text = $"{apSource.CurrentAp}/{apSource.MaxAp}";

        if (healthComponent != null)
        {
            if (_playerCard != null && PlayerHpText != null)
                PlayerHpText.text = $"{healthComponent.CurrentHp}/{healthComponent.MaxHp}";

            if (_enemyCard != null && EnemyHealthText != null)
                EnemyHealthText.text = healthComponent.CurrentHp.ToString();
        }

        if (attackSource != null && EnemyAttackText != null)
            EnemyAttackText.text = attackSource.Attack.ToString();

        if (actionCostSource != null && ActionCostText != null)
            ActionCostText.text = $"Cost: {actionCostSource.ApCost}";
    }
}
