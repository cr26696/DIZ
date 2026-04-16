
//结算一张战斗中打出的卡牌 对自己使用的移动 对他人使用的攻击治疗等
//遍历card.Definition.Effects 逐个执行
public class CombatCardResolver
{
	//这里不需要source只需要target吗?
	bool CanUseCard(BattleRuntime battle,CombatCardInstance card,UnitRuntime target){return true;}
	void ResolveCard(BattleRuntime battle,CombatCardInstance card,UnitRuntime target){ }
}