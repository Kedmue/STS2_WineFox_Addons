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
    /// 使“清算时间”按本场战斗获得的材料种类计算额外伤害。
    /// </summary>
    public sealed class WineFoxPaybackTimeRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_payback_time_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_payback_time_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_payback_time_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<PaybackTime>(false),
            HoverTipFactory.FromKeyword(WineFoxKeywords.MaterialKeyword),
        ];

        public override Task AfterObtained()
        {
            return WineFoxRuneCardGrant.Grant<PaybackTime>(this);
        }

        internal async Task PlayWithWeightedMaterials(
            PlayerChoiceContext choiceContext,
            PaybackTime card,
            CardPlay play)
        {
            if (play.Target == null || card.Owner?.Creature == null)
                return;

            var gained = CraftCmd.GetMaterialGainedAmountsByTypeThisCombat(
                card.Owner.Creature);
            var extraDamage =
                GetAmount<WoodPower>(gained) * 1m +
                GetAmount<StonePower>(gained) * 2m +
                GetAmount<IronPower>(gained) * 5m +
                GetAmount<DiamondPower>(gained) * 10m;

            await DamageCmd.Attack(
                    card.DynamicVars.CalculationBase.BaseValue + extraDamage)
                .FromCard(card, play)
                .Targeting(play.Target)
                .WithHitFx("vfx/vfx_attack_slash")
                .Execute(choiceContext);
        }

        private static decimal GetAmount<TPower>(
            IReadOnlyDictionary<Type, decimal> amounts)
            where TPower : MaterialPower
        {
            return amounts.TryGetValue(typeof(TPower), out var amount)
                ? amount
                : 0m;
        }
    }
}
