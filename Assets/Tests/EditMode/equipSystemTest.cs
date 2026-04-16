using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class EquipmentSystemTests
{
	private EquipmentRuntime equipment;
	private EquipmentSystem equipmentSystem;
	private ItemDefinition weaponDef;
	private ItemDefinition armorDef;
	private ItemDefinition headsetHelmetDef;
	private ItemDefinition wildCardDef;
	private ItemInstance weapon;
	private ItemInstance armor;
	private ItemInstance headsetHelmet;
	private ItemInstance wildCardItem;


	[SetUp]
	public void SetUp()
	{
		var slotTypes = new List<EquipmentSlotType>
		{
			EquipmentSlotType.Head,
			EquipmentSlotType.Headset,
			EquipmentSlotType.Body,
			EquipmentSlotType.PrimaryWeapon
		};

		equipmentSystem = new EquipmentSystem();
		equipment = new EquipmentRuntime(slotTypes);

		weaponDef = CreateEquippableDefinition(
			"weapon_001",
			"Test Weapon",
			"A test weapon",
			new[] { EquipmentSlotType.PrimaryWeapon, EquipmentSlotType.Sling });

		armorDef = CreateEquippableDefinition(
			"armor_001",
			"Test Armor",
			"A test armor",
			new[] { EquipmentSlotType.Body });

		headsetHelmetDef = CreateEquippableDefinition(
			"headset_helmet_001",
			"Test Headset-Helmet",
			"Can equip to head or headset slot",
			new[]
			{
				EquipmentSlotType.Head,
				EquipmentSlotType.Headset
			},
			"icon_headset_helmet");

		wildCardDef = CreateEquippableDefinition(
			"wildcard_001",
			"Wildcard Item",
			"Equipment that can equip to any slot",
			new[]
			{
				EquipmentSlotType.Head,
				EquipmentSlotType.Body,
				EquipmentSlotType.Headset,
				EquipmentSlotType.Face,
				EquipmentSlotType.ChestRig,
				EquipmentSlotType.Backpack,
				EquipmentSlotType.PrimaryWeapon,
				EquipmentSlotType.Sling,
				EquipmentSlotType.Holster,
				EquipmentSlotType.Melee
			});

		weapon = new ItemInstance(weaponDef);
		armor = new ItemInstance(armorDef);
		headsetHelmet = new ItemInstance(headsetHelmetDef);
		wildCardItem = new ItemInstance(wildCardDef);
	}

	[TearDown]
	public void TearDown()
	{
		Object.DestroyImmediate(weaponDef);
		Object.DestroyImmediate(armorDef);
		Object.DestroyImmediate(headsetHelmetDef);
		Object.DestroyImmediate(wildCardDef);
	}

	[Test]
	public void CanEquip_AllowedSlot_ShouldReturnTrue()
	{
		Assert.IsTrue(equipmentSystem.CanEquip(equipment, weapon, EquipmentSlotType.PrimaryWeapon));
		Assert.IsTrue(equipmentSystem.CanEquip(equipment, headsetHelmet, EquipmentSlotType.Head));
		Assert.IsTrue(equipmentSystem.CanEquip(equipment, wildCardItem, EquipmentSlotType.Body));
	}

	[Test]
	public void CanEquip_DisallowedSlot_ShouldReturnFalse()
	{
		Assert.IsFalse(equipmentSystem.CanEquip(equipment, weapon, EquipmentSlotType.Body));
		Assert.IsFalse(equipmentSystem.CanEquip(equipment, armor, EquipmentSlotType.PrimaryWeapon));
	}

	[Test]
	public void CanEquip_NullItem_ShouldReturnFalse()
	{
		Assert.IsFalse(equipmentSystem.CanEquip(equipment, null, EquipmentSlotType.Head));
	}

	[Test]
	public void CanEquip_NullEquipmentWithValidItem_ShouldThrow()
	{
		Assert.Throws<System.ArgumentNullException>(() => equipmentSystem.CanEquip(null, weapon, EquipmentSlotType.PrimaryWeapon));
	}

	[Test]
	public void TryEquip_AllowedSlot_ShouldSucceedAndPlaceItem()
	{
		bool result = equipmentSystem.TryEquip(equipment, weapon, EquipmentSlotType.PrimaryWeapon, out var replacedItem);

		Assert.IsTrue(result);
		Assert.IsNull(replacedItem);
		Assert.AreEqual(weapon, equipment.GetItem(EquipmentSlotType.PrimaryWeapon));
	}

	[Test]
	public void TryEquip_ReplacingExistingItem_ShouldReturnReplacedItem()
	{
		equipmentSystem.TryEquip(equipment, weapon, EquipmentSlotType.PrimaryWeapon, out _);

		bool result = equipmentSystem.TryEquip(equipment, wildCardItem, EquipmentSlotType.PrimaryWeapon, out var replacedItem);

		Assert.IsTrue(result);
		Assert.AreEqual(weapon, replacedItem);
		Assert.AreEqual(wildCardItem, equipment.GetItem(EquipmentSlotType.PrimaryWeapon));
	}

	[Test]
	public void TryEquip_DisallowedSlot_ShouldFailAndNotChangeEquipment()
	{
		equipmentSystem.TryEquip(equipment, weapon, EquipmentSlotType.PrimaryWeapon, out _);

		bool result = equipmentSystem.TryEquip(equipment, armor, EquipmentSlotType.PrimaryWeapon, out var replacedItem);

		Assert.IsFalse(result);
		Assert.IsNull(replacedItem);
		Assert.AreEqual(weapon, equipment.GetItem(EquipmentSlotType.PrimaryWeapon));
	}

	[Test]
	public void Unequip_ExistingItem_ShouldReturnRemovedItemAndClearSlot()
	{
		equipmentSystem.TryEquip(equipment, armor, EquipmentSlotType.Body, out _);

		bool result = equipmentSystem.Unequip(equipment, EquipmentSlotType.Body, out var removedItem);

		Assert.IsTrue(result);
		Assert.AreEqual(armor, removedItem);
		Assert.IsNull(equipment.GetItem(EquipmentSlotType.Body));
	}

	[Test]
	public void Unequip_EmptySlot_ShouldReturnFalse()
	{
		bool result = equipmentSystem.Unequip(equipment, EquipmentSlotType.Head, out var removedItem);

		Assert.IsFalse(result);
		Assert.IsNull(removedItem);
		Assert.IsNull(equipment.GetItem(EquipmentSlotType.Head));
	}

	[Test]
	public void GetItem_EmptySlot_ShouldReturnNull()
	{
		Assert.IsNull(equipment.GetItem(EquipmentSlotType.Head));
	}

	[Test]
	public void SetItem_ValidSlot_ShouldStoreItemAndReturnPreviousItem()
	{
		equipment.SetItem(EquipmentSlotType.Head, headsetHelmet, out var oldItem);

		Assert.IsNull(oldItem);
		Assert.AreEqual(headsetHelmet, equipment.GetItem(EquipmentSlotType.Head));

		equipment.SetItem(EquipmentSlotType.Head, wildCardItem, out oldItem);

		Assert.AreEqual(headsetHelmet, oldItem);
		Assert.AreEqual(wildCardItem, equipment.GetItem(EquipmentSlotType.Head));
	}

	private void SetEquipData(ItemDefinition definition, ItemDefinition.EquippableData equipData)
	{
		var field = typeof(ItemDefinition).GetField("<EquipData>k__BackingField", BindingFlags.NonPublic | BindingFlags.Instance);
		if (field != null)
		{
			field.SetValue(definition, equipData);
		}
	}

	private ItemDefinition CreateEquippableDefinition(string id, string name, string description, EquipmentSlotType[] allowedSlots, string iconId = null)
	{
		var definition = ScriptableObject.CreateInstance<ItemDefinition>();
		definition.Id = id;
		definition.Name = name;
		definition.Description = description;
		definition.IconId = iconId;
		SetEquipData(definition, new ItemDefinition.EquippableData(allowedSlots));
		return definition;
	}
}