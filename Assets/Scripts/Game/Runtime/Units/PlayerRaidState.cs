using System.Collections.Generic;

public class PlayerRaidState
{
	//玩家战局内状态
	UnitRuntime PlayerUnit;
	InventoryRuntime BackpackInventory;
	SecureContainerRuntime SecureContainer;
	EquipmentRuntime Equipment;
	List<ItemInstance> TemporaryLoot;
	int CurrentMoney;
	bool IsAlive;//是否在这里记录/判断？
}