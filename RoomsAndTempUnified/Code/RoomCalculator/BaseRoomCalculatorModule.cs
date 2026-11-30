using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.RoomCalculator;

public class BaseRoomCalculatorModule : IRoomCalculatorModule
{
    protected int[] skyLightXZChecked { get; private set; }
    
    protected int skylightCount;
    protected int nonSkylightCount;
    
    public void Initialise(RoomCalculator calculator)
    {
        if (skyLightXZChecked == null)
            skyLightXZChecked = new int[calculator.ArraySize * calculator.ArraySize];
        
        skylightCount = 0;
        nonSkylightCount = 0;
    }
    
    public void CheckSkylights(int iteration, int dx, int dy, int dz, BlockPos blockPos, RoomCalculator calculator, out EnumHandHandling handling)
    {
        int skyLightIndex = dx * calculator.ArraySize + dz;
        if (skyLightXZChecked[skyLightIndex] < iteration)
        {
            skyLightXZChecked[skyLightIndex] = iteration;
            if (calculator.BlockAccess.GetLightLevel(blockPos, EnumLightLevelType.OnlySunLight) >= calculator.World.SunBrightness - 1)
                this.skylightCount++;
            else
                this.nonSkylightCount++;
        }
        handling = EnumHandHandling.Handled;
    }

    public bool CheckIsCellar(RoomCalculator calculator, out EnumHandHandling handling)
    {
        Vec3i size = calculator.RoomSize;
        bool isCellar = size.X <= calculator.MaxCellarSize && size.Y <= calculator.MaxCellarSize && size.Z <= calculator.MaxCellarSize;
        if (!isCellar && calculator.RoomVolume <= calculator.AltMaxCellarVolume)
        {
            isCellar = (size.X <= calculator.AltMaxCellarSize && size.Y <= calculator.MaxCellarSize && size.Z <= calculator.MaxCellarSize)
                       || (size.X <= calculator.MaxCellarSize && size.Y <= calculator.AltMaxCellarSize && size.Z <= calculator.MaxCellarSize)
                       || (size.X <= calculator.MaxCellarSize && size.Y <= calculator.MaxCellarSize && size.Z <= calculator.AltMaxCellarSize);
        }

        handling = EnumHandHandling.Handled;
        return isCellar;
    }

    public Room CreateRoom(RoomCalculator calculator, out EnumHandHandling handling)
    {
        handling = EnumHandHandling.Handled;
        return new RoomUnified()
        {
            CoolingWallCount = calculator.CoolingWallCount,
            NonCoolingWallCount = calculator.NonCoolingWallCount,
            SkylightCount = this.skylightCount,
            NonSkylightCount = this.nonSkylightCount,
            ExitCount = calculator.ExitCount,
            AnyChunkUnloaded = (!calculator.AllChunksLoaded) ? 1 : 0,
            Location = calculator.Location,
            PosInRoom = calculator.PosInRoom,
            IsSmallRoom = calculator.IsSmallRoom,
            roomness = (calculator.ExitCount == 0 && skylightCount > nonSkylightCount) ? 1 : 0,
        };
    }
}