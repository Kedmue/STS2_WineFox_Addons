using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Cards;
using STS2_WineFox.Cards.WineFoxCard;
using STS2_WineFox.Commands;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 本回合只要消耗过材料，就令“粉碎轮组”免费。
    /// </summary>
    public sealed class WineFoxCrushingWheelRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_crushing_wheel_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_crushing_wheel_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_crushing_wheel_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<CrushingWheel>(false),
            HoverTipFactory.FromKeyword(WineFoxKeywords.MaterialKeyword),
        ];

        public override Task AfterObtained()
        {
            return WineFoxRuneCardGrant.Grant<CrushingWheel>(this);
        }

        public override bool TryModifyEnergyCostInCombat(
            CardModel card,
            decimal originalCost,
            out decimal modifiedCost)
        {
            modifiedCost = originalCost;
            if (card is not CrushingWheel ||
                card.Owner != Owner ||
                !CraftCmd.HasConsumedMaterialThisTurn(Owner.Creature))
            {
                return false;
            }

            modifiedCost = 0m;
            return true;
        }
    }
}
