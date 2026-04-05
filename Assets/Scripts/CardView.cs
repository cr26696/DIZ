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

    private PlayerCard _playerCard;
    private EnemyCard _enemyCard;
    private ActionCard _actionCard;
    private IHealthComponent _healthComponent;

    void Awake()
    {
        // 优先使用 Inspector 关联的引用，若为空则尝试精确查找
        if (cardImage == null)
            cardImage = transform.Find("CardImage")?.GetComponent<Image>();
        
        if (nameText == null)
            nameText = transform.Find("NameText")?.GetComponent<TextMeshProUGUI>();
            
        if (descriptionText == null)
            descriptionText = transform.Find("DescriptionText")?.GetComponent<TextMeshProUGUI>();

        _playerCard = GetComponent<PlayerCard>();
        _enemyCard = GetComponent<EnemyCard>();
        _actionCard = GetComponent<ActionCard>();
        _healthComponent = GetComponent<IHealthComponent>();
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
        if (_playerCard != null)
        {
            _playerCard.CardNameChanged += HandleCardNameChanged;
            _playerCard.DescriptionChanged += HandleDescriptionChanged;
            _playerCard.CardImageChanged += HandleCardImageChanged;
            _playerCard.ApChanged += HandleApChanged;
            _playerCard.MaxApChanged += HandleMaxApChanged;
            _playerCard.AttackChanged += HandleAttackChanged;
            _playerCard.DefenseChanged += HandleDefenseChanged;
        }

        if (_enemyCard != null)
        {
            _enemyCard.CardNameChanged += HandleCardNameChanged;
            _enemyCard.DescriptionChanged += HandleDescriptionChanged;
            _enemyCard.CardImageChanged += HandleCardImageChanged;
            _enemyCard.AttackChanged += HandleAttackChanged;
            _enemyCard.DefenseChanged += HandleDefenseChanged;
        }

        if (_healthComponent != null)
        {
            _healthComponent.HpChanged += HandleHpChanged;
            _healthComponent.MaxHpChanged += HandleMaxHpChanged;
        }

        if (_actionCard != null)
        {
            _actionCard.CardNameChanged += HandleCardNameChanged;
            _actionCard.DescriptionChanged += HandleDescriptionChanged;
            _actionCard.CardImageChanged += HandleCardImageChanged;
            _actionCard.ApCostChanged += HandleApCostChanged;
            _actionCard.DamageValueChanged += HandleDamageValueChanged;
            _actionCard.HealValueChanged += HandleHealValueChanged;
        }
    }

    private void UnbindCardEvents()
    {
        if (_playerCard != null)
        {
            _playerCard.CardNameChanged -= HandleCardNameChanged;
            _playerCard.DescriptionChanged -= HandleDescriptionChanged;
            _playerCard.CardImageChanged -= HandleCardImageChanged;
            _playerCard.ApChanged -= HandleApChanged;
            _playerCard.MaxApChanged -= HandleMaxApChanged;
            _playerCard.AttackChanged -= HandleAttackChanged;
            _playerCard.DefenseChanged -= HandleDefenseChanged;
        }

        if (_enemyCard != null)
        {
            _enemyCard.CardNameChanged -= HandleCardNameChanged;
            _enemyCard.DescriptionChanged -= HandleDescriptionChanged;
            _enemyCard.CardImageChanged -= HandleCardImageChanged;
            _enemyCard.AttackChanged -= HandleAttackChanged;
            _enemyCard.DefenseChanged -= HandleDefenseChanged;
        }

        if (_healthComponent != null)
        {
            _healthComponent.HpChanged -= HandleHpChanged;
            _healthComponent.MaxHpChanged -= HandleMaxHpChanged;
        }

        if (_actionCard != null)
        {
            _actionCard.CardNameChanged -= HandleCardNameChanged;
            _actionCard.DescriptionChanged -= HandleDescriptionChanged;
            _actionCard.CardImageChanged -= HandleCardImageChanged;
            _actionCard.ApCostChanged -= HandleApCostChanged;
            _actionCard.DamageValueChanged -= HandleDamageValueChanged;
            _actionCard.HealValueChanged -= HandleHealValueChanged;
        }
    }

    private void HandleCardNameChanged(string newName)
    {
        if (nameText != null)
            nameText.text = newName;
    }

    private void HandleDescriptionChanged(string newDescription)
    {
        if (descriptionText != null)
            descriptionText.text = newDescription;
    }

    private void HandleCardImageChanged(Sprite newSprite)
    {
        if (cardImage != null)
        {
            cardImage.sprite = newSprite;
            cardImage.enabled = (newSprite != null);
        }
    }

    private void HandleHpChanged(int _)
    {
        if (_healthComponent == null)
            return;

        if (_playerCard != null && playerHpText != null)
            playerHpText.text = $"{_healthComponent.CurrentHp}/{_healthComponent.MaxHp}";

        if (_enemyCard != null && enemyHealthText != null)
            enemyHealthText.text = _healthComponent.CurrentHp.ToString();
    }

    private void HandleMaxHpChanged(int _)
    {
        HandleHpChanged(_);
    }

    private void HandleApChanged(int _)
    {
        if (_playerCard != null && _playerCard.Data != null && playerApText != null)
            playerApText.text = $"{_playerCard.Data.CurrentAp}/{_playerCard.Data.MaxAp}";
    }

    private void HandleMaxApChanged(int _)
    {
        HandleApChanged(_);
    }

    private void HandleAttackChanged(int _)
    {
        if (_enemyCard != null && _enemyCard.Data != null && enemyAttackText != null)
            enemyAttackText.text = _enemyCard.Data.Attack.ToString();
    }

    private void HandleDefenseChanged(int _)
    {
    }

    private void HandleApCostChanged(int _)
    {
        if (_actionCard != null && _actionCard.Data != null && actionCostText != null)
            actionCostText.text = $"Cost: {_actionCard.Data.ApCost}";
    }

    private void HandleDamageValueChanged(int _)
    {
    }

    private void HandleHealValueChanged(int _)
    {
    }

    private void SyncCurrentData()
    {
        if (_playerCard != null && _playerCard.Data != null)
        {
            Refresh(_playerCard.Data);
            return;
        }

        if (_enemyCard != null && _enemyCard.Data != null)
        {
            Refresh(_enemyCard.Data);
            return;
        }

        if (_actionCard != null && _actionCard.Data != null)
        {
            Refresh(_actionCard.Data);
        }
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
