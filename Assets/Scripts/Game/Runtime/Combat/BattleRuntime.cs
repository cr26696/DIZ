
using System.Collections.Generic;

//记录战斗场景所有上下文
//与ui分离
public class BattleRuntime
{
	UnitRuntime PlayerUnit;
	List<UnitRuntime> EnemyUnits;
	CombatDeckRuntime PlayerDeck;
	BattlePhaseType currentPhase;
	int TurnIndex;//当前回合数

	private enum BattlePhaseType
	{
		//暂无想法 玩家敌人共用还是分开？
	}
}

