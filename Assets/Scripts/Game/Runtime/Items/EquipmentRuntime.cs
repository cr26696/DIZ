using System.Collections.Generic;

public sealed class EquipmentRuntime
{
    private readonly Dictionary<EquipmentSlotType, ItemInstance> _equippedItems = new();

    public EquipmentRuntime(List<EquipmentSlotType> slotTypes)
    {
        foreach (EquipmentSlotType slotType in slotTypes)
        {
            _equippedItems[slotType] = null;
        }
    }

    /// <summary>
    /// 获取所有已装备物品的只读视图
    /// </summary>
    public IReadOnlyDictionary<EquipmentSlotType, ItemInstance> EquippedItems => _equippedItems;

    /// <summary>
    /// 获取指定槽位的装备物品
    /// </summary>
    public ItemInstance GetItem(EquipmentSlotType slotType)
    {
        _equippedItems.TryGetValue(slotType, out var item);
        return item;
    }

    private bool validTargetSlotType(EquipmentSlotType slotType)
    {
        if (_equippedItems.ContainsKey(slotType))
            return true;

        UnityEngine.Debug.LogError($"[EquipmentRuntime] 当前单位没有装备 {slotType} 类型的槽位");
        return false;
    }

    private bool validEquipItem(ItemInstance item)
    {
        if (item != null)
            return true;

        UnityEngine.Debug.LogError("[EquipmentRuntime] 尝试装备的物品为null");
        return false;
    }

    /// <summary>
    /// 设置指定槽位的装备物品
    /// </summary>
    public bool SetItem(EquipmentSlotType slotType, ItemInstance item, out ItemInstance oldItem)
    {
        oldItem = null;

        if (!validEquipItem(item) || !validTargetSlotType(slotType))
            return false;

        _equippedItems.TryGetValue(slotType, out oldItem);
        _equippedItems[slotType] = item;
        return true;
    }

    /// <summary>
    /// 移除指定槽位的装备物品（将槽位设置为空）
    /// </summary>
    public bool RemoveItem(EquipmentSlotType slotType, out ItemInstance item)
    {
        item = null;

        if (!validTargetSlotType(slotType))
            return false;

        if (!_equippedItems.TryGetValue(slotType, out item))
            return false;

        _equippedItems[slotType] = null;
        return item != null;
    }
}