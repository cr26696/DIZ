using System;
using UnityEngine;

/// <summary>
/// 卡牌展示层通用数据源接口。
/// 用于解耦 CardView 与具体卡牌类型。
/// </summary>
public interface ICardPresentationSource
{
    CardData CurrentData { get; }

    event Action<string> CardNameChanged;
    event Action<string> DescriptionChanged;
    event Action<Sprite> CardImageChanged;
}
