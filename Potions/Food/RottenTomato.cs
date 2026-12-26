using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using STS2_WineFox.Character;
using STS2_WineFox.Potions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Potions.Food;

[RegisterPotion(typeof(WineFoxFoodPotionPool))]
public sealed class RottenTomato : SellableToMerchantPotionModel
{
    protected override int SellGold => 33;
    public override PotionRarity Rarity => PotionRarity.Common;
    public override bool CanBeGeneratedInCombat => false;
    public override PotionAssetProfile AssetProfile => Art("res://STS2_WineFox_Addons/potions/foods/rotten_tomato.png");

    protected override async Task OnUseInCombat(PlayerChoiceContext choiceContext, Creature? target)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;
        var creatures = combatState.Players.Select(p => p.Creature).Concat(combatState.Enemies).ToList();
        await CreatureCmd.Damage(choiceContext, creatures, 5, ValueProp.Unpowered, Owner.Creature);
    }

    protected override Task OnUseOutOfCombat(PlayerChoiceContext choiceContext) => Task.CompletedTask;
}
