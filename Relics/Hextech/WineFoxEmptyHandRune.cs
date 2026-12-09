using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using STS2_WineFox.Cards;
using STS2_WineFox.Cards.WineFoxCard;
using STS2_WineFox.Commands;
using STS2_WineFox.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 每当你打出“空手打击”或“招架”时，获得木板和圆石各 1 份。
    /// </summary>
    public sealed class WineFoxEmptyHandRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_empty_hand_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_empty_hand_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_empty_hand_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<EmptyStrikes>(false),
            HoverTipFactory.FromCard<EmptyParries>(false),
            HoverTipFactory.FromKeyword(WineFoxKeywords.MaterialKeyword),
        ];

        public override async Task AfterCardPlayed(
            PlayerChoiceContext choiceContext,
            CardPlay cardPlay)
        {
            if (cardPlay.Card.Owner != Owner ||
                Owner.Creature.IsDead ||
                (cardPlay.Card is not EmptyStrikes &&
                 cardPlay.Card is not EmptyParries))
            {
                return;
            }

            Flash();
            await MaterialCmd.GainMaterials<WoodPower, StonePower>(
                Owner.Creature,
                1m,
                1m,
                cardPlay.Card);
        }
    }
}
