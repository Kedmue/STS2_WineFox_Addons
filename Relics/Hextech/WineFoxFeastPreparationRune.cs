using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Character;
using STS2_WineFox.Potions;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 每个玩家回合开始时，从已解锁的烹饪食物中随机获得 1 个。
    /// </summary>
    public sealed class WineFoxFeastPreparationRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_feast_preparation_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_feast_preparation_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_feast_preparation_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            new HoverTip(
                new LocString("gameplay_ui", "WINE_FOX_RUNE_FOOD.title"),
                new LocString("gameplay_ui", "WINE_FOX_RUNE_FOOD.description")),
        ];

        public override async Task AfterPlayerTurnStart(
            PlayerChoiceContext choiceContext,
            Player player)
        {
            if (player != Owner ||
                Owner.Creature.IsDead ||
                !Owner.HasOpenPotionSlots)
            {
                return;
            }

            var cookedFoods = ModelDb
                .PotionPool<WineFoxFoodPotionPool>()
                .GetUnlockedPotions(Owner.UnlockState)
                .OfType<ICampfireTransformPotion>()
                .Select(potion => potion.CampfireTransformResult)
                .Distinct()
                .ToList();
            if (cookedFoods.Count == 0)
                return;

            var potionModel = Owner.RunState.Rng.CombatPotionGeneration
                .NextItem(cookedFoods);
            if (potionModel == null)
                return;

            Flash();
            await PotionCmd.TryToProcure(potionModel.ToMutable(), Owner);
        }
    }
}
