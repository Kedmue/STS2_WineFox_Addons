using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_WineFox.Cards;
using STS2_WineFox.Commands;
using STS2_WineFox.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 造成未被格挡的伤害时获得圆石，获得格挡时获得木板。
    /// </summary>
    public sealed class WineFoxBattlefieldSalvageRune : WineFoxMaterialRuneBase
    {
        private bool _resolvingDamageMaterial;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_battlefield_salvage_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_battlefield_salvage_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_battlefield_salvage_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromKeyword(WineFoxKeywords.MaterialKeyword),
        ];

        public override async Task AfterDamageGiven(
            PlayerChoiceContext choiceContext,
            Creature? dealer,
            DamageResult result,
            ValueProp props,
            Creature target,
            CardModel? cardSource)
        {
            if (_resolvingDamageMaterial ||
                dealer != Owner.Creature ||
                target.Side == Owner.Creature.Side ||
                result.UnblockedDamage <= 0 ||
                Owner.Creature.IsDead)
            {
                return;
            }

            _resolvingDamageMaterial = true;
            try
            {
                Flash();
                await MaterialCmd.GainMaterial<StonePower>(
                    Owner.Creature,
                    1m,
                    cardSource);
            }
            finally
            {
                _resolvingDamageMaterial = false;
            }
        }

        public override async Task AfterBlockGained(
            Creature creature,
            decimal amount,
            ValueProp props,
            CardModel? cardSource)
        {
            if (creature != Owner.Creature || amount <= 0m || Owner.Creature.IsDead)
                return;

            Flash();
            await MaterialCmd.GainMaterial<WoodPower>(
                Owner.Creature,
                1m,
                cardSource);
        }
    }
}
