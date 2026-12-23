using HarmonyLib;
using STS2_WineFox.Powers;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Cards.WineFoxCard;
using STS2_WineFox.Commands;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 仅当拥有者持有“应力贯通”时，强制当前不会触发应力的材料获取入口
    /// 改走应力结算。已经手动结算过应力的卡牌保持原行为，避免重复消耗。
    /// </summary>
    internal static class WineFoxUniversalStressRunePatch
    {
        private const string HarmonyId =
            "Kedmue.STS2_WineFox_Addons.UniversalMaterialStressRune";

        private static bool _installed;

        public static void Install(Logger logger)
        {
            if (_installed)
                return;

            try
            {
                var commit = AccessTools.Method(
                    typeof(MaterialCmd),
                    "CommitCardMaterialGains",
                    [
                        typeof(Creature),
                        typeof(CardModel),
                        typeof(IReadOnlyList<(Type Type, decimal Amount)>),
                        typeof(bool),
                    ]);
                var gainAll = AccessTools.Method(
                    typeof(MaterialCmd),
                    nameof(MaterialCmd.GainAllMaterials),
                    [typeof(Creature), typeof(decimal), typeof(bool)]);
                if (commit == null || gainAll == null)
                {
                    logger.Warn("未找到完整的 MaterialCmd 应力入口，跳过“应力贯通”补丁。");
                    return;
                }

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(commit, prefix: new HarmonyMethod(
                    typeof(WineFoxUniversalStressRunePatch), nameof(BatchPrefix)));
                harmony.Patch(gainAll, prefix: new HarmonyMethod(
                    typeof(WineFoxUniversalStressRunePatch), nameof(CreaturePrefix)));

                _installed = true;
                logger.Info("已安装“应力贯通”材料获取补丁（普通批次与全材料批次）。");
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“应力贯通”补丁失败：{ex}");
            }
        }

        // 全材料入口绕过 Commit。工具专精若将其转发到普通批次，会同时传递此标记。
        [HarmonyPriority(200)]
        public static void CreaturePrefix(Creature creature, ref bool applyStress)
        {
            if (!applyStress && WineFoxUniversalStressRune.HasRune(creature.Player))
                applyStress = true;
        }

        // 单材料、双材料和列表入口最终都在这里按批次结算。只打开本体开关，由本体扣层。
        [HarmonyPriority(Priority.First)]
        public static void BatchPrefix(
            Creature creature,
            CardModel? card,
            IReadOnlyList<(Type Type, decimal Amount)> gains,
            ref bool applyStress)
        {
            if (applyStress || !WineFoxUniversalStressRune.HasRune(creature.Player))
                return;

            // 这些卡已在生成材料数量时结算应力，升级回收则直接生成未翻倍的材料。
            if (card is GettingWood or HoardingHabit ||
                (card is Recycling && !creature.Player!.Relics.OfType<WineFoxRecyclingRune>().Any()))
                return;

            // 种树已在出牌时结算。下回合 PlantPower 无来源卡，发放等量木头后才移除。
            if (card == null && gains.Count == 1 && gains[0].Type == typeof(WoodPower) &&
                creature.Powers.OfType<PlantPower>().Any(plant => plant.Amount == gains[0].Amount))
                return;

            applyStress = true;
        }
    }
}
