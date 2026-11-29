using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Text;
using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculator;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(BlockEntityBeehive))]
public class Beehive_Patches : HarmonyTranspilerHelper.HarmonyTranspilerHelper
{
    [HarmonyPatch(nameof(BlockEntityBeehive.GetBlockInfo))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler_GetBlockInfo(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
	    List<CodeInstruction> instList = new List<CodeInstruction>(instructions);
        Beehive_Patches patcher = new Beehive_Patches();
        return patcher.Patch_BlockEntityBeehive_GetBlockInfo(instList, ilg);
    }

    private List<CodeInstruction> Patch_BlockEntityBeehive_GetBlockInfo(List<CodeInstruction> instList, ILGenerator ilg)
    {
	    int startIndex;
	    FindOperation(instList, OpCodes.Call, AccessTools.Method(typeof(Beehive_Patches), nameof(CheckTempBonus)), out startIndex, true);
	    if (startIndex != -1)
		    return instList;	//already patched so abort
	    
	    FindOperation(instList, OpCodes.Ldfld, AccessTools.Field(typeof(BlockEntityBeehive), "roomness"), out startIndex, true);
	    if (startIndex == -1)
		    throw new InvalidDataContractException($"{this.ToString()}: Could not find start index to patch. Aborting");

	    startIndex -= 1;
        
	    List<CodeInstruction> newOpCodes = new List<CodeInstruction>();
	    // BlockEntityBeehive.CheckTempBonus(this.roomness, dsc);
	    /* (350,4)-(350,39) main.cs * /
	    /* 0x00000244 02           * / IL_0244: ldarg.0
	    /* 0x00000245 7B32030004   * / IL_0245: ldfld     float32 Vintagestory.GameContent.BlockEntityBeehive::roomness
	    /* 0x0000024A 04           * / IL_024A: ldarg.2
	    /* 0x0000024B 28????????   * / IL_024B: call      void Vintagestory.GameContent.BlockEntityBeehive::CheckTempBonus(float32, class [mscorlib]System.Text.StringBuilder)*/
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_0);
	    TryAddOp_Field(newOpCodes, OpCodes.Ldfld, typeof(BlockEntityBeehive), "roomness");
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_2);
        TryAddOp_Method(newOpCodes, OpCodes.Call, typeof(Beehive_Patches), nameof(CheckTempBonus));
	    newOpCodes[0].MoveLabelsFrom(instList[startIndex]);
	    
	    instList.RemoveRange(startIndex, 11);
	    instList.AddRange(newOpCodes); //Add new calls to the end
	    return instList;
    }

    public static void CheckTempBonus(float roomness, StringBuilder dsc)
    {
	    RoomExtended.GetTempBonusString((int)roomness, dsc);
    }
    
    [HarmonyPatch("TestHarvestable")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler_TestHarvestable(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
	    List<CodeInstruction> instList = new List<CodeInstruction>(instructions);
	    Beehive_Patches patcher = new Beehive_Patches();
	    return patcher.Patch_BlockEntityBeehive_TestHarvestable(instList, ilg);
    }

    private List<CodeInstruction> Patch_BlockEntityBeehive_TestHarvestable(List<CodeInstruction> instList, ILGenerator ilg)
    {
	    int startIndex;
	    FindOperation(instList, OpCodes.Call, AccessTools.Method(typeof(Beehive_Patches), nameof(GetTempBonus)), out startIndex);
	    if (startIndex != -1)
		    return instList;	//already patched so abort
	    
	    FindOperation(instList, OpCodes.Ldfld, AccessTools.Field(typeof(BlockEntityBeehive), "roomness"), out startIndex);
	    if (startIndex == -1)
		    throw new InvalidDataContractException($"{this.ToString()}: Could not find start index to patch. Aborting");

	    startIndex -= 1;
        
	    List<CodeInstruction> newOpCodes = new List<CodeInstruction>();
	    // temp += BlockEntityBeehive.GetTempBonus(this.roomness);
	    /* (105,4)-(105,40) main.cs * /
	    /* 0x00000054 07           * / IL_0054: ldloc.1
	    /* 0x00000055 02           * / IL_0055: ldarg.0
	    /* 0x00000056 7B32030004   * / IL_0056: ldfld     float32 Vintagestory.GameContent.BlockEntityBeehive::roomness
	    /* 0x0000005B 28????????   * / IL_005B: call      float32 Vintagestory.GameContent.BlockEntityBeehive::GetTempBonus(float32)
	    /* 0x00000060 58           * / IL_0060: add
	    /* 0x00000061 0B           * / IL_0061: stloc.1 */
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldloc_1);
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_0);
	    TryAddOp_Field(newOpCodes, OpCodes.Ldfld, typeof(BlockEntityBeehive), "roomness");
	    TryAddOp_Method(newOpCodes, OpCodes.Call, typeof(Beehive_Patches), nameof(GetTempBonus));
	    TryAddOp_Basic(newOpCodes, OpCodes.Add);
	    TryAddOp_Basic(newOpCodes, OpCodes.Stloc_1);
	    newOpCodes[0].MoveLabelsFrom(instList[startIndex]);
	    
	    instList.RemoveRange(startIndex, 8);
	    instList.InsertRange(startIndex, newOpCodes); //Replace with new calls
	    return instList;
    }

    private static float GetTempBonus(float roomness)
    {
	    return RoomExtended.GetTemperatureBonus((int)roomness);
    }
    
    [HarmonyPatch("OnScanForEmptySkep")]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler_OnScanForEmptySkep(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
	    List<CodeInstruction> instList = new List<CodeInstruction>(instructions);
	    Beehive_Patches patcher = new Beehive_Patches();
	    return patcher.Patch_BlockEntityBeehive_OnScanForEmptySkep(instList, ilg);
    }

    private List<CodeInstruction> Patch_BlockEntityBeehive_OnScanForEmptySkep(List<CodeInstruction> instList, ILGenerator ilg)
    {
	    int startIndex, endIndex;
	    FindOperation(instList, OpCodes.Call, AccessTools.Method(typeof(Beehive_Patches), nameof(CalcRoomness)), out startIndex);
	    if (startIndex != -1)
		    return instList;	//already patched so abort
	    
	    FindOperation(instList, OpCodes.Stfld, AccessTools.Field(typeof(BlockEntityBeehive), "roomness"), out endIndex);
	    if (endIndex == -1)
		    throw new InvalidDataContractException($"{this.ToString()}: Could not find start index to patch. Aborting");

	    startIndex = endIndex - 15;
        
	    List<CodeInstruction> newOpCodes = new List<CodeInstruction>();
	    // this.roomness = BlockEntityBeehive.CalcRoomness(room);
	    /* (70,4)-(70,39) main.cs * /
	    /* 0x0000001A 02           * / IL_001A: ldarg.0
	    /* 0x0000001B 07           * / IL_001B: ldloc.0
	    /* 0x0000001C 28????????   * / IL_001C: call      float32 Vintagestory.GameContent.BlockEntityBeehive::CalcRoomness(class [VSEssentials]Vintagestory.GameContent.Room)
	    /* 0x00000021 7D32030004   * / IL_0021: stfld     float32 Vintagestory.GameContent.BlockEntityBeehive::roomness */
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_0);
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldloc_0);
	    TryAddOp_Method(newOpCodes, OpCodes.Call, typeof(Beehive_Patches), nameof(CalcRoomness));
	    TryAddOp_Field(newOpCodes, OpCodes.Stfld, typeof(BlockEntityBeehive), "roomness");
	    
	    instList.RemoveRange(startIndex, endIndex - startIndex + 1);
	    instList.InsertRange(startIndex, newOpCodes); //Replace with new calls
	    return instList;
    }

    private static float CalcRoomness(Room room)
    {
	    RoomExtended re = room as RoomExtended;
	    if (re != null)
		    return re.GetRoomness();
	    else
			return (room != null && room.SkylightCount > room.NonSkylightCount && room.ExitCount == 0) ? 1 : 0;
    }
}