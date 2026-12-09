using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_WineFox.Cards.WineFoxCard;
using STS2_WineFox.Commands;
using STS2_WineFox.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 打出“「W」思索”时消耗 1 层应力，并将该牌返回手牌。
    /// </summary>
    public sealed class WineFoxPressWToThinkRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_press_w_to_think_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_press_w_to_think_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_press_w_to_think_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<PressWToThink>(false),
            HoverTipFactory.FromPower<StressPower>(),
        ];

        public override Task AfterObtained()
        {
            return WineFoxRuneCardGrant.Grant<PressWToThink>(this);
        }

        public override async Task AfterCardPlayed(
            PlayerChoiceContext choiceContext,
            CardPlay cardPlay)
        {
            if (cardPlay.Card is not PressWToThink ||
                cardPlay.Card.Owner != Owner ||
                Owner.Creature.IsDead)
            {
                return;
            }

            if (!await StressCmd.ConsumeOne(Owner.Creature, cardPlay.Card))
                return;

            Flash();
            var result = await CardPileCmd.Add(
                cardPlay.Card,
                PileType.Hand,
                CardPilePosition.Bottom);
            CardCmd.PreviewCardPileAdd(result);
        }
    }
}
