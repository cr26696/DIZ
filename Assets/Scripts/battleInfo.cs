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
    /// 更新所有文本显示（从 GameManager 读取数据）
    /// </summary>
    public void UpdateAllText()
    {
        if (GameManager.Instance == null) return;
        
        if (HpText != null) 
            HpText.text = $"HP: {GameManager.Instance.playerHP}/{GameManager.Instance.playerMaxHP}";
        if (ApText != null) 
            ApText.text = $"AP: {GameManager.Instance.playerAP}/{GameManager.Instance.maxPlayerAP}";
        if (EnemyHPText != null) 
            EnemyHPText.text = $"Enemy HP: {GameManager.Instance.enemyHP}/{GameManager.Instance.enemyMaxHP}";
    }

    /// <summary>
    /// 更新玩家 HP 显示
    /// </summary>
    public void UpdateHPText()
    {
        if (GameManager.Instance == null || HpText == null) return;
        HpText.text = $"HP: {GameManager.Instance.playerHP}/{GameManager.Instance.playerMaxHP}";
    }

    /// <summary>
    /// 更新玩家 AP 显示
    /// </summary>
    public void UpdateAPText()
    {
        if (GameManager.Instance == null || ApText == null) return;
        ApText.text = $"AP: {GameManager.Instance.playerAP}/{GameManager.Instance.maxPlayerAP}";
    }

    /// <summary>
    /// 更新敌人 HP 显示
    /// </summary>
    public void UpdateEnemyHPText()
    {
        if (GameManager.Instance == null || EnemyHPText == null) return;
        EnemyHPText.text = $"Enemy HP: {GameManager.Instance.enemyHP}/{GameManager.Instance.enemyMaxHP}";
    }

    // 获取单例实例（方便其他脚本调用）
    public static battleInfo Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }
}