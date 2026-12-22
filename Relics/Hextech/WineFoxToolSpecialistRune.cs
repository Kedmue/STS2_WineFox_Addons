using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Cards;
using STS2_WineFox.Powers;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 战斗开始时获得 6 层“工具：石镐”，并阻止再获得铁锭和钻石。
    /// </summary>
    public sealed class WineFoxToolSpecialistRune : ModRelicTemplate
    {
        private const decimal StonePickaxeStacks = 6m;

        public override RelicRarity Rarity => RelicRarity.Starter;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_tool_specialist_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_tool_specialist_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_tool_specialist_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromPower<DiggingPower>(),
            HoverTipFactory.FromPower<IronPower>(),
            HoverTipFactory.FromPower<DiamondPower>(),
            HoverTipFactory.FromKeyword(WineFoxKeywords.MaterialKeyword),
        ];

        public override async Task BeforeCombatStart()
        {
            if (Owner.Creature.IsDead)
                return;

            Flash();
            await PowerCmd.Apply<DiggingPower>(
                new ThrowingPlayerChoiceContext(),
                Owner.Creature,
                StonePickaxeStacks,
                Owner.Creature,
                null);
        }

        // 材料流水线和直接恢复能力共用这一规则；独立的能力钩子保留为最后一道保护。
        internal static bool RestrictsMaterials(Creature creature) =>
            creature.Player?.Relics.OfType<WineFoxToolSpecialistRune>().Any() == true;

        internal static bool AllowsMaterial(Type materialType) =>
            !typeof(IronPower).IsAssignableFrom(materialType) &&
            !typeof(DiamondPower).IsAssignableFrom(materialType);

        internal static bool CanGainMaterial(Creature creature, Type materialType) =>
            AllowsMaterial(materialType) || !RestrictsMaterials(creature);

        public override bool TryModifyPowerAmountReceived(
            PowerModel canonicalPower,
            Creature target,
            decimal amount,
            Creature? applier,
            out decimal modifiedAmount)
        {
            modifiedAmount = amount;
            if (target != Owner.Creature ||
                amount <= 0m ||
                AllowsMaterial(canonicalPower.GetType()))
            {
                return false;
            }

            modifiedAmount = 0m;
            return true;
        }
    }
}
