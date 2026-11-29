using System.Text;
using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculator;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(BlockEntityWildFruitingBush))]
public static class BlockEntityWildFruitingBush_Patches
{
    [HarmonyPatch("GetBlockInfo")]
    static bool Prefix(IPlayer forPlayer, StringBuilder dsc, BlockEntityWildFruitingBush __instance, int ___roomness)
    {
        foreach (BlockEntityBehavior behavior in __instance.Behaviors)
            behavior.GetBlockInfo(forPlayer, dsc);
        
        RoomExtended.GetTempBonusString(___roomness, dsc);
        
        return false;
    }
}