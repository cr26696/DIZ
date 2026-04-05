using UnityEngine;
using TMPro;

/// <summary>
/// 战斗信息显示 - 仅负责从 GameManager 读取数据并更新 UI 显示
/// </summary>
public class battleInfo : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI HpText;           // 玩家 HP 显示
    public TextMeshProUGUI ApText;           // 玩家 AP 显示
    public TextMeshProUGUI EnemyHPText;      // 敌人 HP 显示

    void Start()
    {
        // 初始化显示
        UpdateAllText();
    }

    /// <summary>
    /// 更新所有文本显示（优先读取运行时组件/接口）
    /// </summary>
    public void UpdateAllText()
    {
        UpdateHPText();
        UpdateAPText();
        UpdateEnemyHPText();
    }

    /// <summary>
    /// 更新玩家 HP 显示
    /// </summary>
    public void UpdateHPText()
    {
        if (GameManager.Instance == null || HpText == null)
        {
            return;
        }

        var playerCard = GameManager.Instance.PlayerCard;
        if (playerCard == null)
        {
            return;
        }

        var health = playerCard.GetComponent<IHealthComponent>();
        if (health != null)
        {
            HpText.text = $"HP: {health.CurrentHp}/{health.MaxHp}";
        }
    }

    /// <summary>
    /// 更新玩家 AP 显示
    /// </summary>
    public void UpdateAPText()
    {
        if (GameManager.Instance == null || ApText == null)
        {
            return;
        }

        var playerCard = GameManager.Instance.PlayerCard;
        if (playerCard == null)
        {
            return;
        }

        var apPool = playerCard as IActionPointPool;
        if (apPool != null)
        {
            ApText.text = $"AP: {apPool.CurrentAp}/{apPool.MaxAp}";
            return;
        }
    }

    /// <summary>
    /// 更新敌人 HP 显示
    /// </summary>
    public void UpdateEnemyHPText()
    {
        if (GameManager.Instance == null || EnemyHPText == null)
        {
            return;
        }

        var enemyCard = FindAnyObjectByType<EnemyCard>();
        if (enemyCard != null)
        {
            var health = enemyCard.GetComponent<IHealthComponent>();
            if (health != null)
            {
                EnemyHPText.text = $"Enemy HP: {health.CurrentHp}/{health.MaxHp}";
                return;
            }
        }
    }
}