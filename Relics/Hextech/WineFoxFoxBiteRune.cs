using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models.Powers;
using STS2_WineFox.Cards.WineFoxCard;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 使“狐咬”对所有者当前的全部敌人施加虚弱和易伤。
    /// </summary>
    public sealed class WineFoxFoxBiteRune : ModRelicTemplate
    {
        public override RelicRarity Rarity => RelicRarity.Starter;

        public override bool HasUponPickupEffect => true;

        public override RelicAssetProfile AssetProfile => new(
            "res://STS2_WineFox_Addons/relics/hextech_fox_bite_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_fox_bite_rune.png",
            "res://STS2_WineFox_Addons/relics/hextech_fox_bite_rune.png");

        protected override IEnumerable<IHoverTip> AdditionalHoverTips =>
        [
            HoverTipFactory.FromCard<FoxBite>(false),
            HoverTipFactory.FromPower<WeakPower>(),
            HoverTipFactory.FromPower<VulnerablePower>(),
        ];

        public override Task AfterObtained()
        {
            return WineFoxRuneCardGrant.Grant<FoxBite>(this);
        }

        internal async Task PlayAgainstAllEnemies(
            PlayerChoiceContext choiceContext,
            FoxBite card)
        {
            var owner = card.Owner?.Creature;
            var combatState = card.CombatState;
            if (owner == null || combatState == null)
                return;

            var amount = card.DynamicVars["Debuff"].BaseValue;
            foreach (var enemy in combatState.Enemies.Where(enemy => enemy.IsAlive))
            {
                await PowerCmd.Apply<WeakPower>(
                    choiceContext,
                    enemy,
                    amount,
                    owner,
                    card);
                await PowerCmd.Apply<VulnerablePower>(
                    choiceContext,
                    enemy,
                    amount,
                    owner,
                    card);
            }
        }
    }
}
