using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using STS2_WineFox.Cards.WineFoxCard;
using Logger = MegaCrit.Sts2.Core.Logging.Logger;

namespace STS2_WineFox_Addons.Hextech
{
    /// <summary>
    /// 仅在持有“升级：狐咬”时，将单目标减益替换为全体减益。
    /// </summary>
    internal static class WineFoxFoxBiteRunePatch
    {
        private const string HarmonyId =
            "Kedmue.STS2_WineFox_Addons.FoxBiteRune";

        private static bool _installed;

        public static void Install(Logger logger)
        {
            if (_installed)
                return;

            try
            {
                var target = AccessTools.Method(
                    typeof(FoxBite),
                    "OnPlay",
                    [typeof(PlayerChoiceContext), typeof(CardPlay)]);
                if (target == null)
                {
                    logger.Warn("未找到 FoxBite.OnPlay，跳过“升级：狐咬”补丁。");
                    return;
                }

                var harmony = new Harmony(HarmonyId);
                harmony.Patch(
                    target,
                    prefix: new HarmonyMethod(
                        typeof(WineFoxFoxBiteRunePatch),
                        nameof(Prefix)));

                _installed = true;
                logger.Info("已安装“升级：狐咬”卡牌补丁。");
            }
            catch (Exception ex)
            {
                logger.Warn($"安装“升级：狐咬”补丁失败，卡牌将保持原效果：{ex.Message}");
            }
        }

        [HarmonyPriority(200)]
        public static bool Prefix(
            FoxBite __instance,
            PlayerChoiceContext choiceContext,
            ref Task __result)
        {
            var rune = __instance.Owner?.Relics
                .OfType<WineFoxFoxBiteRune>()
                .FirstOrDefault();
            if (rune == null)
                return true;

            __result = rune.PlayAgainstAllEnemies(choiceContext, __instance);
            return false;
        }
    }
}
