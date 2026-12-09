using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_WineFox.Cards.WineFoxCard;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 使“水桶”只对敌人施加虚弱，不再影响友方单位。
    /// </summary>
    public sealed class WineFoxBucketRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_bucket_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_bucket_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_bucket_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<Bucket>(false),
            HoverTipFactory.FromPower<WeakPower>(),
        ];

        public override Task AfterObtained()
        {
            return WineFoxRuneCardGrant.Grant<Bucket>(this);
        }

        internal async Task PlayWithoutAllyWeakness(
            PlayerChoiceContext choiceContext,
            Bucket card,
            CardPlay play)
        {
            var owner = card.Owner;
            var creature = owner?.Creature;
            var combatState = creature?.CombatState;
            if (owner == null || creature == null || combatState == null)
                return;

            var blockAmount = card.DynamicVars.Block;
            var weakAmount = card.DynamicVars["Weak"].BaseValue;

            await CreatureCmd.GainBlock(creature, blockAmount, play);
            await PowerCmd.Apply<BlockNextTurnPower>(
                choiceContext,
                creature,
                blockAmount.BaseValue,
                creature,
                card);

            foreach (var enemy in combatState.Enemies.Where(enemy => enemy.IsAlive))
            {
                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    enemy,
                    weakAmount,
                    creature,
                    card);
            }
        }
    }
}
