using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculation;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

/// <summary>
/// Patches Room registry to replace FindRoomForPosition() with RoomCalculator.FindRoomForPosition()
/// </summary>
[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(RoomRegistry))]
public static class RoomRegistry_Patches
{
	private static RoomCalculator roomCalculator;
	
    [HarmonyPatch("FindRoomForPosition")]
    static bool Prefix(BlockPos pos, ChunkRooms otherRooms, ref Room __result, RoomRegistry __instance, ICoreAPI ___api)
    {
	    if (roomCalculator == null)
		    roomCalculator = new RoomCalculator();
	    
	    ICachingBlockAccessor blockAccess = Traverse.Create(__instance).Property<ICachingBlockAccessor>("blockAccess").Value;
	    __result = roomCalculator.FindRoomForPosition(blockAccess, ___api.World, pos);

	    return false;
    }
}