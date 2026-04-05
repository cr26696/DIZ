/// <summary>
/// 卡牌效果接口：用于执行可组合的结算步骤。
/// </summary>
public interface ICardEffect
{
    bool Apply(CardUseContext context);
}
