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

        if (healthComponent != null)
        {
            healthComponent.HpChanged += HandleHpChanged;
            healthComponent.MaxHpChanged += HandleMaxHpChanged;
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

        if (healthComponent != null)
        {
            healthComponent.HpChanged -= HandleHpChanged;
            healthComponent.MaxHpChanged -= HandleMaxHpChanged;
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
        if (_playerCard != null && _playerCard.Data != null && PlayerApText != null)
            PlayerApText.text = $"{_playerCard.Data.CurrentAp}/{_playerCard.Data.MaxAp}";
    }

    private void HandleMaxApChanged(int _)
    {
        HandleApChanged(_);
    }

    private void HandleAttackChanged(int _)
    {
        if (_enemyCard != null && _enemyCard.Data != null && EnemyAttackText != null)
            EnemyAttackText.text = _enemyCard.Data.Attack.ToString();
    }

    private void HandleDefenseChanged(int _)
    {
    }

    private void HandleApCostChanged(int _)
    {
        if (_actionCard != null && _actionCard.Data != null && ActionCostText != null)
            ActionCostText.text = $"Cost: {_actionCard.Data.ApCost}";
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
        
        //TODO 添加新类型特殊属性刷新

        // 2. 玩家属性刷新
        if (data is PlayerData playerData)
        {   
            if (PlayerApText != null)
                PlayerApText.text = $"{playerData.CurrentAp}/{playerData.MaxAp}";

            if (PlayerHpText != null)
                PlayerHpText.text = $"{playerData.CurrentHp}/{playerData.MaxHp}";
        }
        // 3. 敌人属性刷新
        else if (data is EnemyData enemyData)
        {
            if (EnemyAttackText != null)
                EnemyAttackText.text = enemyData.Attack.ToString();

            if (EnemyHealthText != null)
                EnemyHealthText.text = enemyData.CurrentHp.ToString();
        }
        else if (data is ActionData actionData)
        {
            if (ActionCostText != null)
                ActionCostText.text = $"Cost: {actionData.ApCost}";
        }
    }
}
