using UnityEngine;

/// <summary>
/// 玩家卡运行时实例：承载战斗中可变属性，不回写定义数据。
/// </summary>
public sealed class PlayerCardInstance
{
    public int MaxAp { get; private set; }
    public int CurrentAp { get; private set; }
    public int Attack { get; private set; }
    public int Defense { get; private set; }

    public void Initialize(int maxAp, int currentAp, int attack, int defense)
    {
        MaxAp = Mathf.Max(0, maxAp);
        CurrentAp = Mathf.Clamp(currentAp, 0, MaxAp);
        Attack = Mathf.Max(0, attack);
        Defense = Mathf.Max(0, defense);
    }

    public bool SetCurrentAp(int value)
    {
        int clamped = Mathf.Clamp(value, 0, MaxAp);
        if (clamped == CurrentAp)
        {
            return false;
        }

        CurrentAp = clamped;
        return true;
    }

    public bool SetMaxAp(int value)
    {
        int clampedMax = Mathf.Max(0, value);
        if (clampedMax == MaxAp)
        {
            return false;
        }

        MaxAp = clampedMax;
        CurrentAp = Mathf.Clamp(CurrentAp, 0, MaxAp);
        return true;
    }

    public bool SetAttack(int value)
    {
        int clamped = Mathf.Max(0, value);
        if (clamped == Attack)
        {
            return false;
        }

        Attack = clamped;
        return true;
    }

    public bool SetDefense(int value)
    {
        int clamped = Mathf.Max(0, value);
        if (clamped == Defense)
        {
            return false;
        }

        Defense = clamped;
        return true;
    }
}

/// <summary>
/// 敌人卡运行时实例：承载战斗中可变攻防属性，不回写定义数据。
/// </summary>
public sealed class EnemyCardInstance
{
    public int Attack { get; private set; }
    public int Defense { get; private set; }

    public void Initialize(int attack, int defense)
    {
        Attack = Mathf.Max(0, attack);
        Defense = Mathf.Max(0, defense);
    }

    public bool SetAttack(int value)
    {
        int clamped = Mathf.Max(0, value);
        if (clamped == Attack)
        {
            return false;
        }

        Attack = clamped;
        return true;
    }

    public bool SetDefense(int value)
    {
        int clamped = Mathf.Max(0, value);
        if (clamped == Defense)
        {
            return false;
        }

        Defense = clamped;
        return true;
    }
}
