using RoomsAndTempUnified.Code.Rooms;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace RoomsAndTempUnified.Code.RoomCalculation;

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
    
    public void CheckSkylights(int iteration, int dx, int dy, int dz, BlockPos blockPos, RoomCalculator calculator, out EnumHandling handling)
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
        handling = EnumHandling.Handled;
    }

    public void CheckIsCellar(ref bool isCellar, RoomCalculator calculator, out EnumHandling handling)
    {
        handling = EnumHandling.Handled;
        if (isCellar) return;
        
        Vec3i size = calculator.RoomSize;
        //Check if cellar is all dimensions (x,y,z) less than MaxCellarSize
        isCellar = size.X <= calculator.MaxCellarSize && size.Y <= calculator.MaxCellarSize && size.Z <= calculator.MaxCellarSize;
        //Otherwise, cellar can be 1 dimension at AltMaxCellarSize and other 2 dimensions at MaxCellarSize, as long as volume is less than AltMaxCellarVolume
        if (!isCellar && calculator.RoomVolume <= calculator.AltMaxCellarVolume)
        {
            isCellar = (size.X <= calculator.AltMaxCellarSize && size.Y <= calculator.MaxCellarSize && size.Z <= calculator.MaxCellarSize)
                       || (size.X <= calculator.MaxCellarSize && size.Y <= calculator.AltMaxCellarSize && size.Z <= calculator.MaxCellarSize)
                       || (size.X <= calculator.MaxCellarSize && size.Y <= calculator.MaxCellarSize && size.Z <= calculator.AltMaxCellarSize);
        }
    }
    
    public void CreateRoom(ref RoomUnified room, out EnumHandling handling)
    {
        room = new RoomUnified();
        handling = EnumHandling.Handled;
    }
    
    public void InitialiseRoom(RoomUnified room, RoomCalculator calculator, out EnumHandling handling)
    {
        room.CoolingWallCount = calculator.CoolingWallCount;
        room.NonCoolingWallCount = calculator.NonCoolingWallCount;
        room.SkylightCount = this.skylightCount;
        room.NonSkylightCount = this.nonSkylightCount;
        room.ExitCount = calculator.ExitCount;
        room.AnyChunkUnloaded = (!calculator.AllChunksLoaded) ? 1 : 0;
        room.Location = calculator.Location;
        room.PosInRoom = calculator.PosInRoom;
        room.IsSmallRoom = calculator.IsSmallRoom;
        room.roomness = (calculator.ExitCount == 0 && skylightCount > nonSkylightCount) ? 1 : 0;
        
        handling = EnumHandling.Handled;
    }
}