using RoomsAndTempUnified.Code.Rooms;
using Vintagestory.API.Common;
using Vintagestory.API.MathTools;

namespace RoomsAndTempUnified.Code.RoomCalculation;

public interface IRoomCalculatorModule
{
    /// <summary>
    /// Initialse date at the start of FindRoomForPosition()
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    /// <remarks>Base module will be called first</remarks>
    public void Initialise(RoomCalculator calculator);
    
    /// <summary>
    /// Check each x,y position for light data
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    /// <remarks>Base module will be called last</remarks>
    public void CheckSkylights(int iteration, int dx, int dy, int dz, BlockPos blockPos, RoomCalculator calculator, out EnumHandling handling);
    
    /// <summary>
    /// Check if the room is a cellar
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    /// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
    /// <remarks>Base module will be called last</remarks>
    public void CheckIsCellar(ref bool isCellar, RoomCalculator calculator, out EnumHandling handling);
    
    /// <summary>
    /// Creates room object. Can be used to change the inherited type of rooms
    /// </summary>
    /// <param name="room">The room object. room may be null.<para>Only set if the intent is to replace the default <c>RoomUnified</c> class.</para></param>
    /// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
    /// <remarks>Base module will be called last</remarks>
    public void CreateRoom(ref RoomUnified room, out EnumHandling handling);
    
    /// <summary>
    /// Initialises the new room object
    /// </summary>
    /// <param name="calculator">The room calculator, which contains temp data about the room being processed</param>
    /// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
    /// <returns>The room object</returns>
    /// <remarks>Base module will be called first</remarks>
    public void InitialiseRoom(RoomUnified room, RoomCalculator calculator, out EnumHandling handling);
}