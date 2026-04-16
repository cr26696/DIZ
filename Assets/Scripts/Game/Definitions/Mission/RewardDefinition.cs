
public class RewardDefinition
{
	RewardType Type;//物品或解锁或技能或属性？
	ItemDefinition Item;//奖励ID，可能是特定的物品ID，特定的资源ID等，根据奖励类型不同而不同
	int Amount;//奖励数量
}