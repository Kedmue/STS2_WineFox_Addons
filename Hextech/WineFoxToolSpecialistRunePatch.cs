using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Commands;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 在材料批量获取结算前移除铁锭和钻石，避免应力、材料事件和统计计入被禁止的材料。
    /// </summary>
    internal static class WineFoxToolSpecialistRunePatch
    {
        private const string HarmonyId =
            "Kedmue.STS2_WineFox_Addons.ToolSpecialistRune";

        private static bool _installed;

        public static void Install(Logger logger)
        {
            if (_installed)
                return;

            try
            {
                var commitGains = AccessTools.Method(
                    typeof(MaterialCmd),
                    "CommitCardMaterialGains",
                    [
                        typeof(Creature),
                        typeof(CardModel),
                        typeof(IReadOnlyList<(Type Type, decimal Amount)>),
                        typeof(bool),
                    ]);
                if (commitGains == null)
                {
                    logger.Warn("未找到 MaterialCmd.CommitCardMaterialGains，跳过“工具专精”补丁。");
                    return;
                }

                var gainAll = AccessTools.Method(
                    typeof(MaterialCmd),
                    nameof(MaterialCmd.GainAllMaterials),
                    [typeof(Creature), typeof(decimal), typeof(bool)]);

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(
                    commitGains,
                    prefix: new HarmonyMethod(
                        typeof(WineFoxToolSpecialistRunePatch),
                        nameof(FilterBatchPrefix)));

                if (gainAll == null)
                {
                    logger.Warn("未找到 MaterialCmd.GainAllMaterials(Creature)，仅安装普通材料过滤。");
                }
                else
                {
                    harmony.Patch(
                        gainAll,
                        prefix: new HarmonyMethod(
                            typeof(WineFoxToolSpecialistRunePatch),
                            nameof(FilterAllPrefix)));
                    logger.Info("已安装“工具专精”材料过滤补丁（普通批次与全材料批次）。");
                }

                _installed = true;
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“工具专精”材料批次过滤失败；能力钩子仍会阻止直接加入铁锭或钻石：{ex.Message}");
            }
        }

        [HarmonyPriority(200)]
        public static void FilterBatchPrefix(
            Creature creature,
            ref IReadOnlyList<(Type Type, decimal Amount)> gains)
        {
            if (!WineFoxToolSpecialistRune.RestrictsMaterials(creature))
                return;

            gains = gains
                .Where(gain => WineFoxToolSpecialistRune.AllowsMaterial(gain.Type))
                .ToList();
        }

        // Creature 版 GainAllMaterials 绕过普通 Commit；先让应力贯通等前置逻辑处理参数，
        // 再只在具有限制时把允许的材料交给 WineFox 的同一条批量结算流水线。
        [HarmonyPriority(Priority.Last)]
        public static bool FilterAllPrefix(
            Creature creature,
            decimal amountPerType,
            bool applyStress,
            ref Task __result)
        {
            if (amountPerType <= 0m ||
                !WineFoxToolSpecialistRune.RestrictsMaterials(creature))
            {
                return true;
            }

            var allowedGains = MaterialPowerRegistry.RegisteredMaterialTypes
                .Where(WineFoxToolSpecialistRune.AllowsMaterial)
                .Select(type => (type, amountPerType));
            __result = MaterialCmd.GainMaterials(
                creature,
                allowedGains,
                sourceCard: null,
                applyStress: applyStress);
            return false;
        }
    }
}
