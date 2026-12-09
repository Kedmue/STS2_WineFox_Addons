using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_WineFox.Cards.WineFoxCard;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 仅在持有“升级：水桶”时，跳过对友方单位施加虚弱。
    /// </summary>
    internal static class WineFoxBucketRunePatch
    {
        private const string HarmonyId =
            "Kedmue.STS2_WineFox_Addons.BucketRune";

        private static bool _installed;

        public static void Install(Logger logger)
        {
            if (_installed)
                return;

            try
            {
                var target = AccessTools.Method(
                    typeof(Bucket),
                    "OnPlay",
                    [typeof(PlayerChoiceContext), typeof(CardPlay)]);
                if (target == null)
                {
                    logger.Warn("未找到 Bucket.OnPlay，跳过“升级：水桶”补丁。");
                    return;
                }

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(
                    target,
                    prefix: new HarmonyMethod(
                        typeof(WineFoxBucketRunePatch),
                        nameof(Prefix)));

                _installed = true;
                logger.Info("已安装“升级：水桶”卡牌补丁。");
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“升级：水桶”补丁失败，卡牌将保持原效果：{ex.Message}");
            }
        }

        [HarmonyPriority(200)]
        public static bool Prefix(
            Bucket __instance,
            PlayerChoiceContext choiceContext,
            CardPlay play,
            ref Task __result)
        {
            var rune = __instance.Owner?.Relics
                .OfType<WineFoxBucketRune>()
                .FirstOrDefault();
            if (rune == null)
                return true;

            __result = rune.PlayWithoutAllyWeakness(choiceContext, __instance, play);
            return false;
        }
    }
}
