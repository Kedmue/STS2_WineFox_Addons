using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_WineFox.Character;
using STS2_WineFox.Potions;
using STS2RitsuLib.Interop.AutoRegistration;
using STS2RitsuLib.Scaffolding.Content;

namespace STS2_WineFox_Addons.Potions.Food;

[RegisterPotion(typeof(WineFoxFoodPotionPool))]
public sealed class SushiPlatter : SellableToMerchantPotionModel
{
    protected override int SellGold => 10;
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override bool CanBeGeneratedInCombat => false;
    public override PotionAssetProfile AssetProfile => Art("res://STS2_WineFox_Addons/potions/foods/sushi_platter.png");

    protected override async Task OnUseInCombat(PlayerChoiceContext choiceContext, Creature? target)
    {
        var combatState = Owner.Creature.CombatState;
        if (combatState == null) return;
        foreach (var player in combatState.Players)
            await CreatureCmd.Heal(player.Creature, 10);
    }

    protected override Task OnUseOutOfCombat(PlayerChoiceContext choiceContext) => Task.CompletedTask;
}
