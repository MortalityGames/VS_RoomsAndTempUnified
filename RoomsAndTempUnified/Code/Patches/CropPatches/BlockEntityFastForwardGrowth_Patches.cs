using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculator;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.API.Server;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(BlockEntityFastForwardGrowth))]
public class BlockEntityFastForwardGrowth_Patches : HarmonyTranspilerHelper.HarmonyTranspilerHelper
{
    [HarmonyPatch("Update")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler_Update(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
        List<CodeInstruction> instList = new List<CodeInstruction>(instructions);
        BlockEntityFastForwardGrowth_Patches patcher = new BlockEntityFastForwardGrowth_Patches();
        return patcher.Patch_BlockEntityFastForwardGrowth_Update(instList, ilg);
    }

    private List<CodeInstruction> Patch_BlockEntityFastForwardGrowth_Update(List<CodeInstruction> instList, ILGenerator ilg)
    {
        int startIndex;
        FindOperation(instList, OpCodes.Call, AccessTools.Method(typeof(BlockEntityFastForwardGrowth_Patches), nameof(GetTempBonus)), out startIndex, true);
        if (startIndex != -1)
            return instList;	//already patched so abort
        
        FindOperation(instList, OpCodes.Ldfld, AccessTools.Field(typeof(BlockEntityFastForwardGrowth), "roomness"), out startIndex, true);
        if (startIndex == -1)
            throw new InvalidDataContractException($"{this.ToString()}: Could not find start index to patch. Aborting");

        startIndex -= 1;
        
        List<CodeInstruction> newOpCodes = new List<CodeInstruction>();
        // BlockEntityFastForwardGrowth.GetTempBonus(this.roomness, conds);
        /* (111,5)-(111,40) main.cs * /
        /* 0x0000024C 02           * / IL_024C: ldarg.0
        /* 0x0000024D 7BFB050004   * / IL_024D: ldfld     int32 Vintagestory.GameContent.BlockEntityFastForwardGrowth::roomness
        /* 0x00000252 1105         * / IL_0252: ldloc.s   conds
        /* 0x00000254 28????????   * / IL_0254: call      void Vintagestory.GameContent.BlockEntityFastForwardGrowth::GetTempBonus(int32, class [VintagestoryAPI]Vintagestory.API.Common.ClimateCondition) */
        TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_0);
        TryAddOp_Field(newOpCodes, OpCodes.Ldfld, typeof(BlockEntityFastForwardGrowth), "roomness");
        TryAddOp_Basic(newOpCodes, OpCodes.Ldloc_S, FindLocalVariable(instList, OpCodes.Stloc_S, typeof(ClimateCondition)));
        TryAddOp_Method(newOpCodes, OpCodes.Call, typeof(BlockEntityFastForwardGrowth_Patches), nameof(GetTempBonus));
        newOpCodes[0].MoveLabelsFrom(instList[startIndex]);
	    
        instList.RemoveRange(startIndex, 10);
        instList.InsertRange(startIndex, newOpCodes); //Replace with new calls
        RemoveRainHeightCheck(instList);
        return instList;
    }

    private void RemoveRainHeightCheck(List<CodeInstruction> instList)
    {
        int rainHeightIndex;
        FindOperation(instList, OpCodes.Callvirt, AccessTools.Method(typeof(IBlockAccessor), "GetRainMapHeightAt", new Type[] { typeof(int), typeof(int) }), out rainHeightIndex);
        if (rainHeightIndex == -1)
            throw new InvalidDataContractException($"{this.ToString()}: Could not find start index to patch. Aborting");
        int start = rainHeightIndex - 7;
        int end = rainHeightIndex + 10;
        instList.RemoveRange(start, end - start + 1);
    }

    private static void GetTempBonus(int roomness, ClimateCondition conds)
    {
        int tempBonus = RoomExtended.GetTemperatureBonus(roomness);
        conds.Temperature += tempBonus;
    }

    [HarmonyPatch("GetRoomness")]
    static bool Prefix(ModSystemFarming ___msFarming, BlockPos ___upPos, ref int __result)
    {
        __result = 0;
        Room roomForPosition = ___msFarming.Roomreg?.GetRoomForPosition(___upPos);
        RoomExtended? extendedRoom = roomForPosition as RoomExtended;
        if (extendedRoom != null)
        {
            __result = extendedRoom.GetRoomness();
            return false;
        }
        else
        {
            return true;
        }
    }

    static MethodInfo getRoomness;
    static PropertyInfo getRainHeightOffset;
    [HarmonyPatch("SendFullUpdateToClient")]
    static bool Prefix(ICoreServerAPI sapi, IServerPlayer player, ModSystemFarming ___msFarming, BlockEntityFastForwardGrowth __instance, ref int ___roomness, BlockPos ___Pos)
    {
        if (getRoomness == null) getRoomness = AccessTools.Method(typeof(BlockEntityFastForwardGrowth), "GetRoomness");
        
        int roomness = (int)getRoomness.Invoke(__instance, null);
        if (___roomness != roomness)
        {
            ___roomness = roomness;
            __instance.MarkDirty();
        }

        return false;
    }
}