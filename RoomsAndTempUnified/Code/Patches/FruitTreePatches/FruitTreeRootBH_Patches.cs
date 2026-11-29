using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculator;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(FruitTreeRootBH))]
public static class FruitTreeRootBH_Patches
{
    [HarmonyPatch("getGreenhouseTempBonus")]
    static bool Prefix(float __result, BlockEntity ___Blockentity, RoomRegistry ___roomreg, ICoreAPI ___Api)
    {
        RoomRegistry roomRegistry = ___roomreg;
        Room room = ((roomRegistry != null) ? roomRegistry.GetRoomForPosition(___Blockentity.Pos) : null);
        RoomExtended re = room as RoomExtended;
        if (re != null)
        {
            __result = re.GetTemperatureBonus();
            return false;
        }
        else if (((room != null && room.SkylightCount > room.NonSkylightCount && room.ExitCount == 0) ? 1 : 0) > 0)
        {
            __result = RATU_ModSystem.ratuModConfig.greenhouseTempBonus;
            return false;
        }
        else
        {
            __result = 0f;
            return false;
        }
    }
}