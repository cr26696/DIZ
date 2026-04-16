using System.Collections.Generic;
using UnityEngine;



/// <summary>
/// 静态信息
/// 从这些静态信息可以创建一个物品的实例
/// 表示“这种物品是什么”
/// 描述占格大小、重量、价值
/// 通过 Features 扩展能力
/// 不保存具体实例的数量/耐久
/// </summary>
public class ItemDefinition : ScriptableObject
{
    public ItemCategory Category = ItemCategory.Misc;
    // List<ItemFeatureDefinition> Features;
    public string Id = "template_id";
    public string Name = "template_name";
    public string Description = "template_description";
    //在物品栏中宽高占格数
    public int Width = 1;
    public int Height = 1;
    //kg 为单位的重量
    public float Weight = 0f;
    public int MaxStack = 1;
    public string IconId;
    public EquippableData EquipData { get; }
    public bool IsEquippable => EquipData != null;

    public ItemDefinition(
        string id,
        string name,
        string description,
        int width = 1,
        int height = 1,
        float weight = 0f,
        int maxStack = 1,
        string iconId = null,
        EquippableData equippableData = null
        )
    {
        Id = id;
        Name = name;
        Description = description;
        Width = width;
        Height = height;
        Weight = weight;
        MaxStack = maxStack;
        IconId = string.IsNullOrEmpty(iconId) ? id : iconId;
        EquipData = equippableData;
    }

    public sealed class EquippableData
    {
        private readonly List<EquipmentSlotType> _allowedSlots;
        public IReadOnlyList<EquipmentSlotType> AllowedSlots => _allowedSlots;
        public EquippableData(IEnumerable<EquipmentSlotType> allowedSlots)
        {
            _allowedSlots = new List<EquipmentSlotType>(allowedSlots);
        }
        public bool Allows(EquipmentSlotType slotType)
        {
            return _allowedSlots.Contains(slotType);
        }
    }
}