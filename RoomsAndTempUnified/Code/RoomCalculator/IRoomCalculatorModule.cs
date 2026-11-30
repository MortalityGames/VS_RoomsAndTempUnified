using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.RoomCalculator;

public interface IRoomCalculatorModule
{
    public void Initialise(RoomCalculator calculator);
    
    public void CheckSkylights(int iteration, int dx, int dy, int dz, BlockPos blockPos, RoomCalculator calculator, out EnumHandling handling);
    
    public bool CheckIsCellar(RoomCalculator calculator, out EnumHandling handling);
    
    public Room CreateRoom(RoomCalculator calculator, out EnumHandling handling);
}