using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Cards.WineFoxCard;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 移除所有者“地狱馈赠”及其后续战斗副本的消耗关键词。
    /// </summary>
    public sealed class WineFoxHellGiftRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_hell_gift_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_hell_gift_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_hell_gift_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<HellGift>(false),
            HoverTipFactory.FromKeyword(CardKeyword.Exhaust),
        ];

        public override async Task AfterObtained()
        {
            foreach (var card in Owner.Deck.Cards.OfType<HellGift>())
                CardCmd.RemoveKeyword(card, CardKeyword.Exhaust);

            await WineFoxRuneCardGrant.Grant<HellGift>(
                this,
                card => CardCmd.RemoveKeyword(card, CardKeyword.Exhaust));
        }

        public override bool TryModifyKeywordsInCombat(
            CardModel card,
            ISet<CardKeyword> keywords)
        {
            if (card is not HellGift || card.Owner != Owner)
                return false;

            return keywords.Remove(CardKeyword.Exhaust);
        }
    }
}
