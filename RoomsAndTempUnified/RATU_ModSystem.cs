using System;
using HarmonyLib;
using RoomsAndTempUnified.Code.ModConfig;
using Vintagestory.API.Common;

namespace RoomsAndTempUnified;

public class RATU_ModSystem : ModSystem
{
    public static RATU_ModConfig ratuModConfig;
    
    private Harmony harmony;
    
    public override void Start(ICoreAPI api)
    {
        base.Start(api);
        
        LoadConfig(api);
        ApplyHarmonyPatches();
    }

    private void LoadConfig(ICoreAPI api)
    {
        try {
            ratuModConfig = api.LoadModConfig<RATU_ModConfig>("RoomsAndTempUnified_Config.json");
            if (ratuModConfig == null) {
                ratuModConfig = new RATU_ModConfig();
                api.StoreModConfig<RATU_ModConfig>(ratuModConfig, "RoomsAndTempUnified_Config.json");
            }
        } catch (Exception e) {
            api.Logger.Error("Failed to load RoomsAndTempUnified_Config.json; using defaults.");
            ratuModConfig = new RATU_ModConfig();
        }
    }

    private void ApplyHarmonyPatches()
    {
        harmony = new Harmony("roomsandtempunified");
        harmony.PatchCategory("RATU_Base");
    }
    
    public override void Dispose()
    {
        harmony?.UnpatchAll(Mod.Info.ModID);
    }
}