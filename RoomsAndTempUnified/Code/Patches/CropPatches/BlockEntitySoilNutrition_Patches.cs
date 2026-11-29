using System.Collections.Generic;
using System.Reflection.Emit;
using System.Runtime.Serialization;
using System.Text;
using HarmonyLib;
using RoomsAndTempUnified.Code.RoomCalculator;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Patches;

[HarmonyPatchCategory("RATU_Base")]
[HarmonyPatch(typeof(BlockEntitySoilNutrition))]
public class BlockEntitySoilNutrition_Patches : HarmonyTranspilerHelper.HarmonyTranspilerHelper
{
    [HarmonyPatch(nameof(BlockEntitySoilNutrition.GetBlockInfo))]
    [HarmonyTranspiler]
    static IEnumerable<CodeInstruction> Transpiler_GetBlockInfo(IEnumerable<CodeInstruction> instructions, ILGenerator ilg)
    {
	    List<CodeInstruction> instList = new List<CodeInstruction>(instructions);
	    BlockEntitySoilNutrition_Patches patcher = new BlockEntitySoilNutrition_Patches();
	    return patcher.Patch_BlockEntitySoilNutrition_GetBlockInfo(instList, ilg);
    }

    private List<CodeInstruction> Patch_BlockEntitySoilNutrition_GetBlockInfo(List<CodeInstruction> instList, ILGenerator ilg)
    {
	    int startIndex;
	    FindOperation(instList, OpCodes.Call, AccessTools.Method(typeof(BlockEntitySoilNutrition_Patches), nameof(CheckTempBonus)), out startIndex, true);
	    if (startIndex != -1)
		    return instList;	//already patched so abort
	    
	    FindOperation(instList, OpCodes.Ldfld, AccessTools.Field(typeof(BlockEntityFastForwardGrowth), "roomness"), out startIndex, true);
	    if (startIndex == -1)
		    throw new InvalidDataContractException($"{this.ToString()}: Could not find start index to patch. Aborting");

	    startIndex -= 1;
        
	    List<CodeInstruction> newOpCodes = new List<CodeInstruction>();
	    // BlockEntitySoilNutrition.CheckTempBonus(this, dsc);
	    /* (629,4)-(629,30) main.cs */ 
	    /* 0x000001A8 02           * / IL_01A8: ldarg.0
	    /* 0x000001A9 04           * / IL_01A9: ldarg.2
	    /* 0x000001AA 28????????   * / IL_01AA: call      void Vintagestory.GameContent.BlockEntitySoilNutrition::CheckTempBonus(class */ 
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_0);
	    TryAddOp_Basic(newOpCodes, OpCodes.Ldarg_2);
        TryAddOp_Method(newOpCodes, OpCodes.Call, typeof(BlockEntitySoilNutrition_Patches), nameof(CheckTempBonus));
	    newOpCodes[0].MoveLabelsFrom(instList[startIndex]);
	    
	    instList.RemoveRange(startIndex, 10);
	    instList.InsertRange(startIndex, newOpCodes); //Replace with new calls
	    return instList;
    }

    public static void CheckTempBonus(BlockEntitySoilNutrition soil, StringBuilder dsc)
    {
	    RoomExtended.GetTempBonusString(soil.Roomness, dsc);
    }
}