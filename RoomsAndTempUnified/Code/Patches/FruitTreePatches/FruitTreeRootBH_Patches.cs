using HarmonyLib;
using RoomsAndTempUnified.Code.Rooms;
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
        Room room = ((___roomreg != null) ? ___roomreg.GetRoomForPosition(___Blockentity.Pos) : null);
        RoomUnified re = room as RoomUnified;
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