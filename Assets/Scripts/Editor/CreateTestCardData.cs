using UnityEngine;
using UnityEditor;

/// <summary>
/// 测试数据创建工具 - 在 Editor 中一键生成测试卡牌资产
/// </summary>
public class CreateTestCardData : MonoBehaviour
{
    [MenuItem("Tools/Create Test Card Data")]
    public static void CreateTestData()
    {
        // 1. 创建行动卡牌
        var actionSO = ScriptableObject.CreateInstance<ActionCardSO>();
        actionSO.name = "action_attack_01";
        
        var actionData = new ActionData();
        actionData.CardId = "action_attack_01";
        actionData.CardName = "基础攻击";
        actionData.Category = CardCategory.Action;
        actionData.Description = "对敌人造成5点伤害";
        actionData.IconKey = ""; // 清空，依赖 SO 直拖的 Sprite
        actionData.ActionType = ActionType.Attack;
        actionData.ApCost = 1;
        actionData.DamageValue = 5;
        
        SetPrivateField(actionSO, "data", actionData);
        AssetDatabase.CreateAsset(actionSO, "Assets/Resources/CardData/Actions/action_attack_01.asset");
        
        // 2. 创建敌人卡牌
        var enemySO = ScriptableObject.CreateInstance<EnemyCardSO>();
        enemySO.name = "enemy_slime";
        
        var enemyData = new EnemyData();
        enemyData.CardId = "enemy_slime";
        enemyData.CardName = "史莱姆";
        enemyData.Category = CardCategory.Enemy;
        enemyData.Description = "弱小的粘液生物";
        enemyData.IconKey = ""; // 清空，依赖 SO 直拖的 Sprite
        enemyData.MaxHp = 30;
        enemyData.CurrentHp = 30;
        enemyData.Attack = 8;
        enemyData.Defense = 2;

        SetPrivateField(enemySO, "data", enemyData);
        AssetDatabase.CreateAsset(enemySO, "Assets/Resources/CardData/Enemies/enemy_slime.asset");
        
        // 3. 创建场景卡牌
        var sceneSO = ScriptableObject.CreateInstance<SceneCardSO>();
        sceneSO.name = "scene_forest";
        
        var sceneData = new SceneData();
        sceneData.CardId = "scene_forest";
        sceneData.CardName = "迷雾森林";
        sceneData.Category = CardCategory.Location;
        sceneData.Description = "充满危险的古老森林";
        sceneData.IconKey = ""; // 清空，依赖 SO 直拖的 Sprite
        sceneData.SceneName = "迷雾森林";
        sceneData.VisitCost = 2;

        SetPrivateField(sceneSO, "data", sceneData);
        AssetDatabase.CreateAsset(sceneSO, "Assets/Resources/CardData/Scenes/scene_forest.asset");
        
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        
        Debug.Log("[CreateTestCardData] 测试数据创建完成！");
    }
    
    /// <summary>
    /// 通过反射设置私有字段（仅用于 Editor 工具）
    /// </summary>
    private static void SetPrivateField(Object obj, string fieldName, object value)
    {
        var field = obj.GetType().GetField(fieldName, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        if (field != null)
        {
            field.SetValue(obj, value);
        }
    }
}
