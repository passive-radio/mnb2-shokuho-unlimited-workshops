using HarmonyLib;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace ShokuhoUnlimitedWorkshop
{
    [HarmonyPatch]
    public class SubModule : MBSubModuleBase
    {
        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            Harmony patcher = new("ShokuhoUnlimitedWorkshop");
            patcher.PatchAll();
            InformationManager.DisplayMessage(new InformationMessage("Shokuho Unlimited Workshop applied."));
        }

        // Patch ShokuhoWorkshopModel.GetMaxWorkshopCountForClanTier to return 999
        [HarmonyPostfix]
        [HarmonyPatch("TaleWorlds.CampaignSystem.GameComponents.ShokuhoWorkshopModel", "GetMaxWorkshopCountForClanTier")]
        private static void UnlimitWorkshopCountForClanTier(ref int __result)
        {
            __result = 999;
        }

        // Patch ShokuhoWorkshopModel.MaximumWorkshopsPlayerCanHave getter to return 999
        [HarmonyPostfix]
        [HarmonyPatch("TaleWorlds.CampaignSystem.GameComponents.ShokuhoWorkshopModel", "get_MaximumWorkshopsPlayerCanHave")]
        private static void UnlimitMaxWorkshopsPlayerCanHave(ref int __result)
        {
            __result = 999;
        }
    }
}
