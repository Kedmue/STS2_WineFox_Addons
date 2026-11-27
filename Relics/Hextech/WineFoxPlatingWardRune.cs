using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 每当所有者获得覆甲时，获得与本次增加层数等量的格挡。
    /// </summary>
    public sealed class WineFoxPlatingWardRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_plating_ward_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_plating_ward_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_plating_ward_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromPower<PlatingPower>(),
        ];

        public override async Task AfterPowerAmountChanged(
            PlayerChoiceContext choiceContext,
            PowerModel power,
            decimal amount,
            Creature? applier,
            CardModel? cardSource)
        {
            if (power is not PlatingPower ||
                power.Owner != Owner.Creature ||
                amount <= 0m ||
                Owner.Creature.IsDead)
            {
                return;
            }

            Flash();
            await CreatureCmd.GainBlock(
                Owner.Creature,
                amount,
                ValueProp.Unpowered,
                null,
                fast: true);
        }
    }
}
