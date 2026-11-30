using Vintagestory.API.Common;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.RoomCalculator;

public interface IRoomCalculatorModule
{
    /// <summary>
    /// Initialse date at the start of FindRoomForPosition()
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    public void Initialise(RoomCalculator calculator);
    
    /// <summary>
    /// Check each x,y position for light data
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    public void CheckSkylights(int iteration, int dx, int dy, int dz, BlockPos blockPos, RoomCalculator calculator, out EnumHandling handling);
    
    /// <summary>
    /// Check if the room is a cellar
    /// </summary>
    public bool CheckIsCellar(RoomCalculator calculator, out EnumHandling handling);
    
    /// <summary>
    /// Creates room object from data processed in FindRoomForPosition()
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    /// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
    /// <returns>The room object</returns>
    public Room CreateRoom(RoomCalculator calculator, out EnumHandling handling);
}