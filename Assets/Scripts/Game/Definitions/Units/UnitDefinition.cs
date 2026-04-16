
using System.Collections.Generic;

public class UnitDefinition
{
	public string Id;
	public string Name;
	public string Description;
	public string IconId;
	FactionType Faction;
	int MaxHealthPoint;
	int MaxActionPoint;
	// float MaxStamina;//暂时不考虑耐力系统，后续可以添加
	CombatRowType DefaultRow;
	List<CombatCardDefinition> DefaultCombatCards;
	AiProfileDefinition AiProfile;
	DropProfileDefinition DropProfile;
	List<UnitTraitDefinition> Traits;
}