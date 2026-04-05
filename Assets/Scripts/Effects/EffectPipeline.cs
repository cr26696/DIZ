using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 效果执行管线：按顺序执行一组效果。
/// </summary>
public static class EffectPipeline
{
    public static bool Execute(IEnumerable<ICardEffect> effects, CardUseContext context)
    {
        if (effects == null)
        {
            Debug.LogError("[EffectPipeline] effects 为空");
            return false;
        }

        foreach (var effect in effects)
        {
            if (effect == null)
            {
                Debug.LogWarning("[EffectPipeline] 跳过空效果");
                continue;
            }

            if (!effect.Apply(context))
            {
                Debug.LogWarning($"[EffectPipeline] 效果执行失败: {effect.GetType().Name}");
                return false;
            }
        }

        return true;
    }
}
