using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using STS2_WineFox.Cards.WineFoxCard;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 仅在持有“升级：等价交换”时，使该卡生成的稀有牌本场免费。
    /// </summary>
    internal static class WineFoxEquivalentExchangeRunePatch
    {
        private const string HarmonyId =
            "Kedmue.STS2_WineFox_Addons.EquivalentExchangeRune";

        private static bool _installed;

        public static void Install(Logger logger)
        {
            if (_installed)
                return;

            try
            {
                var target = AccessTools.Method(
                    typeof(InequivalentExchange),
                    "OnPlay",
                    [typeof(PlayerChoiceContext), typeof(CardPlay)]);
                if (target == null)
                {
                    logger.Warn("未找到 InequivalentExchange.OnPlay，跳过“升级：等价交换”补丁。");
                    return;
                }

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(
                    target,
                    prefix: new HarmonyMethod(
                        typeof(WineFoxEquivalentExchangeRunePatch),
                        nameof(Prefix)));

                _installed = true;
                logger.Info("已安装“升级：等价交换”卡牌补丁。");
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“升级：等价交换”补丁失败，卡牌将保持原效果：{ex.Message}");
            }
        }

        [HarmonyPriority(200)]
        public static bool Prefix(
            InequivalentExchange __instance,
            PlayerChoiceContext choiceContext,
            ref Task __result)
        {
            var rune = __instance.Owner?.Relics
                .OfType<WineFoxEquivalentExchangeRune>()
                .FirstOrDefault();
            if (rune == null)
                return true;

            __result = PlayWithFreeCards(
                choiceContext,
                __instance);
            return false;
        }

        private static async Task PlayWithFreeCards(
            PlayerChoiceContext choiceContext,
            InequivalentExchange card)
        {
            var owner = card.Owner;
            var combatState = owner?.Creature.CombatState;
            if (owner == null || combatState == null)
                return;

            var handCards = PileType.Hand.GetPile(owner).Cards
                .Where(handCard => !ReferenceEquals(handCard, card))
                .ToList();
            if (handCards.Count == 0)
                return;

            foreach (var handCard in handCards)
                await CardCmd.Exhaust(choiceContext, handCard);

            var rng = owner.RunState.Rng.CombatCardGeneration;
            var generatedCards = new List<CardModel>();
            for (var i = 0; i < handCards.Count; i++)
            {
                var creator = rng.NextItem(RareCardCreators);
                if (creator == null)
                    continue;

                generatedCards.Add(creator(combatState, owner));
            }

            if (card.IsUpgraded)
                CardCmd.Upgrade(generatedCards, CardPreviewStyle.None);

            foreach (var generatedCard in generatedCards)
                generatedCard.SetToFreeThisCombat();

            await CardPileCmd.AddGeneratedCardsToCombat(
                generatedCards,
                PileType.Hand,
                owner);
        }

        private static readonly Func<ICombatState, Player, CardModel>[] RareCardCreators =
        [
            (state, owner) => state.CreateCard<AccumulatingGrudges>(owner),
            (state, owner) => state.CreateCard<AllItem>(owner),
            (state, owner) => state.CreateCard<ArmToTeeth>(owner),
            (state, owner) => state.CreateCard<AutoCrafter>(owner),
            (state, owner) => state.CreateCard<BatchCraft>(owner),
            (state, owner) => state.CreateCard<BladeMaster>(owner),
            (state, owner) => state.CreateCard<CobblestoneGenerator>(owner),
            (state, owner) => state.CreateCard<EasyPeasy>(owner),
            (state, owner) => state.CreateCard<HellGift>(owner),
            (state, owner) => state.CreateCard<LessHoliday>(owner),
            (state, owner) => state.CreateCard<Liberation>(owner),
            (state, owner) => state.CreateCard<Milk>(owner),
            (state, owner) => state.CreateCard<MiningGems>(owner),
            (state, owner) => state.CreateCard<NetheriteChestPlate>(owner),
            (state, owner) => state.CreateCard<NetheriteSword>(owner),
            (state, owner) => state.CreateCard<NoMoreFalchion>(owner),
            (state, owner) => state.CreateCard<PaybackTime>(owner),
            (state, owner) => state.CreateCard<PlanningExpert>(owner),
            (state, owner) => state.CreateCard<ShieldAttack>(owner),
            (state, owner) => state.CreateCard<SpinningHand>(owner),
            (state, owner) => state.CreateCard<SpiritFoxForm>(owner),
            (state, owner) => state.CreateCard<SteamEngine>(owner),
            (state, owner) => state.CreateCard<WirelessTerminal>(owner),
        ];
    }
}
