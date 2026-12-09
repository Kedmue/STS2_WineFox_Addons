using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_WineFox.Cards.WineFoxCard;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 使“等价交换”生成的稀有牌在本场战斗中可以免费打出。
    /// </summary>
    public sealed class WineFoxEquivalentExchangeRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_equivalent_exchange_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_equivalent_exchange_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_equivalent_exchange_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<InequivalentExchange>(false),
        ];

        public override Task AfterObtained()
        {
            return WineFoxRuneCardGrant.Grant<InequivalentExchange>(this);
        }
    }
}
