using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using STS2_WineFox.Commands;
using STS2_WineFox.Powers;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 在材料批量获取结算前移除铁锭和钻石，避免资源和统计被错误计入。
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
                var target = AccessTools.Method(
                    typeof(MaterialCmd),
                    "CommitCardMaterialGains",
                    [
                        typeof(Creature),
                        typeof(CardModel),
                        typeof(IReadOnlyList<(Type Type, decimal Amount)>),
                        typeof(bool),
                    ]);
                if (target == null)
                {
                    logger.Warn("未找到 MaterialCmd.CommitCardMaterialGains，跳过“工具专精”补丁。");
                    return;
                }

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(
                    target,
                    prefix: new HarmonyMethod(
                        typeof(WineFoxToolSpecialistRunePatch),
                        nameof(Prefix)));

                _installed = true;
                logger.Info("已安装“工具专精”材料过滤补丁。");
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“工具专精”补丁失败，铁锭和钻石将仍可获得：{ex.Message}");
            }
        }

        [HarmonyPriority(200)]
        public static void Prefix(
            Creature creature,
            ref IReadOnlyList<(Type Type, decimal Amount)> gains)
        {
            if (creature.Player?.Relics
                .OfType<WineFoxToolSpecialistRune>()
                .Any() != true)
            {
                return;
            }

            gains = gains
                .Where(gain =>
                    gain.Type != typeof(IronPower) &&
                    gain.Type != typeof(DiamondPower))
                .ToList();
        }
    }
}
