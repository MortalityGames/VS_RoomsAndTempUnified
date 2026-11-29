using System.Text;
using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculator;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(BlockEntityFruitTreePart))]
public static class BlockEntityFruitTreePart_Patches
{
    [HarmonyPatch("GetBlockInfo")]
    static void Postfix(IPlayer forPlayer, StringBuilder dsc, BlockEntityFruitTreePart __instance, EnumFoliageState ___FoliageState, ICoreClientAPI ___capi)
    {
        if (___FoliageState == EnumFoliageState.Dead)
            return;
        
        ModSystemFarming fms = ___capi.ModLoader.GetModSystem<ModSystemFarming>(true);
        if (fms == null || fms.Roomreg == null) return;
        Room room = fms.Roomreg.GetRoomForPosition(__instance.Pos);
        if (room == null) return;
        RoomExtended re = room as RoomExtended;
        int roomness = 0;
        if (re != null)
            roomness = re.GetRoomness();
        else if (((room.SkylightCount > room.NonSkylightCount && room.ExitCount == 0) ? 1 : 0) > 0)
            roomness = 1;
        
        RoomExtended.GetTempBonusString(roomness, dsc);
    }
}