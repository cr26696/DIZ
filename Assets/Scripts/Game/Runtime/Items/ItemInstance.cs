using System;

// 物品实例化后才存在的一些运行中数据

[Serializable]
public class ItemInstance
{
    public string InstanceID;
    public ItemDefinition Definition;
    public int StackCount; // 有些物品也是不可堆叠的
    public int durability = -1;
    public int Width => Definition != null ? Definition.Width : 1;
    public int Height => Definition != null ?  Definition.Height : 1;

    public ItemInstance(ItemDefinition definition)
    {
        InstanceID = Guid.NewGuid().ToString();
        Definition = definition;
    }

}