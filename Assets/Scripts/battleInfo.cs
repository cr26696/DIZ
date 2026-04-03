using UnityEngine;
using TMPro;

public class battleInfo : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI HpText;           // 玩家 HP 显示
    public TextMeshProUGUI ApText;           // 玩家 AP 显示
    public TextMeshProUGUI EnemyHPText;      // 敌人 HP 显示

    [Header("Battle Stats")]
    public int playerHP = 10;     // 玩家当前 HP
    public int playerMaxHP = 10;  // 玩家最大 HP
    public int playerAP = 3;      // 玩家当前 AP
    public int playerMaxAP = 3;   // 玩家最大 AP
    public int enemyHP = 20;      // 敌人当前 HP
    public int enemyMaxHP = 20;   // 敌人最大 HP

    void Start()
    {
        // 初始化显示
        UpdateAllText();
    }

    // 更新所有文本显示
    public void UpdateAllText()
    {
        if (HpText != null) HpText.text = $"HP: {playerHP}/{playerMaxHP}";
        if (ApText != null) ApText.text = $"AP: {playerAP}/{playerMaxAP}";
        if (EnemyHPText != null) EnemyHPText.text = $"Enemy HP: {enemyHP}/{enemyMaxHP}";
    }

    // 更新玩家 HP
    public void UpdatePlayerHP(int amount)
    {
        playerHP = Mathf.Clamp(playerHP + amount, 0, playerMaxHP);
        if (HpText != null) HpText.text = $"HP: {playerHP}/{playerMaxHP}";
    }

    // 更新玩家 AP
    public void UpdatePlayerAP(int amount)
    {
        playerAP = Mathf.Clamp(playerAP + amount, 0, playerMaxAP);
        if (ApText != null) ApText.text = $"AP: {playerAP}/{playerMaxAP}";
    }

    // 更新敌人 HP
    public void UpdateEnemyHP(int amount)
    {
        enemyHP = Mathf.Clamp(enemyHP + amount, 0, enemyMaxHP);
        if (EnemyHPText != null) EnemyHPText.text = $"Enemy HP: {enemyHP}/{enemyMaxHP}";
    }

    // 获取单例实例（方便其他脚本调用）
    public static battleInfo Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }
}