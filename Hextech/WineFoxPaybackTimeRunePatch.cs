using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_WineFox.Cards.WineFoxCard;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 仅在持有“升级：清算时间”时，替换原始的等权材料伤害计算。
    /// </summary>
    internal static class WineFoxPaybackTimeRunePatch
    {
        private const string HarmonyId =
            "Kedmue.STS2_WineFox_Addons.PaybackTimeRune";

        private static bool _installed;

        public static void Install(Logger logger)
        {
            if (_installed)
                return;

            try
            {
                var target = AccessTools.Method(
                    typeof(PaybackTime),
                    "OnPlay",
                    [typeof(PlayerChoiceContext), typeof(CardPlay)]);
                if (target == null)
                {
                    logger.Warn("未找到 PaybackTime.OnPlay，跳过“升级：清算时间”补丁。");
                    return;
                }

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(
                    target,
                    prefix: new HarmonyMethod(
                        typeof(WineFoxPaybackTimeRunePatch),
                        nameof(Prefix)));

                _installed = true;
                logger.Info("已安装“升级：清算时间”卡牌补丁。");
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“升级：清算时间”补丁失败，卡牌将保持原效果：{ex.Message}");
            }
        }

        [HarmonyPriority(200)]
        public static bool Prefix(
            PaybackTime __instance,
            PlayerChoiceContext choiceContext,
            CardPlay play,
            ref Task __result)
        {
            var rune = __instance.Owner?.Relics
                .OfType<WineFoxPaybackTimeRune>()
                .FirstOrDefault();
            if (rune == null)
                return true;

            __result = rune.PlayWithWeightedMaterials(
                choiceContext,
                __instance,
                play);
            return false;
        }
    }
}
