
using System;

public sealed class EquipmentSystem
{
    public bool CanEquip(EquipmentRuntime equipment, ItemInstance item, EquipmentSlotType slotType)
    {
        if (equipment == null)
            throw new ArgumentNullException(nameof(equipment));

        if (item == null || item.Definition == null || item.Definition.IsEquippable == false)
            return false;

        if (!equipment.EquippedItems.ContainsKey(slotType))
            return false;

        return item.Definition.EquipData.Allows(slotType);
    }

	/// <summary>
	/// 返回尝试装备是否成功了
	/// </summary>
    public bool TryEquip(EquipmentRuntime equipment, ItemInstance item, EquipmentSlotType slotType, out ItemInstance replacedItem)
    {
        replacedItem = null;

        if (!CanEquip(equipment, item, slotType))
            return false;

        return equipment.SetItem(slotType, item, out replacedItem);
    }

	/// <summary>
	/// 脱下装备,必须传入变量存储脱下的装备
	/// </summary>
    public bool Unequip(EquipmentRuntime equipment, EquipmentSlotType slotType, out ItemInstance removedItem)
    {
        if (equipment == null)
            throw new ArgumentNullException(nameof(equipment));

        return equipment.RemoveItem(slotType, out removedItem);
    }

	// List<CombatCardDefinition> GetCombatCards(){ return null; }//根据当前装备生成战斗卡 如枪械生成对应的射击
}
