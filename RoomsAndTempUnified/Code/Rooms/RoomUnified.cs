using System;
using System.Text;
using RoomsAndTempUnified.Code.RoomCalculation;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Rooms;

/// <summary>
/// An overload of the Room class that is designed to handle all room-related 
/// </summary>
public class RoomUnified : Room
{
    private static IRoomModule defaultModule = new BaseRoomModule();
    private static FastList<IRoomModule> roomModules = new FastList<IRoomModule>();
    
    /// <summary>
    /// Register an IRoomModule to be called as part of the room's methods
    /// </summary>
    internal static void RegisterRoomModule(IRoomModule module)
    {
        foreach (IRoomCalculatorModule curModule in roomModules)
        {
            if (module.GetType() == curModule.GetType())
                throw new Exception("Cannot Register same IRoomModule more than once");
        }
        if (!roomModules.Contains(module))
            roomModules.Add(module);
    }

    /// <summary>
    /// Gets modules that have been registered for rooms
    /// </summary>
    private static FastList<IRoomModule> GetRoomModules()
    {
        return roomModules;
    }
    
    /// <summary>
    /// A measure of the type of room. 0 = no room. 1 = greenhouse. -1 used by Shadehouses mod
    /// </summary>
    public int roomness;
    
    /// <summary>
    /// Gets the measure of the type of room. 0 = no room. 1 = greenhouse. -1 used by Shadehouses mod
    /// </summary>
    public int GetRoomness()
    {
        return this.roomness;
    }

    /// <summary>
    /// Gets the temperature bonus of this room
    /// </summary>
    public int GetTemperatureBonus()
    {
        return GetTemperatureBonus(this.roomness);
    }

    /// <summary>
    /// Gets the temperature bonus of a room based on its roomness
    /// </summary>
    public static int GetTemperatureBonus(int roomness)
    {
        int tempBonus = 0;
        EnumHandling handling = EnumHandling.PassThrough;
        foreach (IRoomModule module in roomModules)
        {
            module.GetTemperatureBonus(roomness, ref tempBonus, out handling);
            if (!handling.CanPassThrough())
                break;
        }
        if (handling.CanRunDefault())
            defaultModule.GetTemperatureBonus(roomness, ref tempBonus, out handling);
        
        return tempBonus;
    }

    /// <summary>
    /// Gets the temperature in the room based on the current climate
    /// </summary>
    public float GetTemperatureForRoom(ClimateCondition climate)
    {
        return GetTemperatureForRoom(this.roomness, climate);
    }

    /// <summary>
    /// Gets the temperature of a room based on roomness of the room and the current climate
    /// </summary>
    public static float GetTemperatureForRoom(int roomness, ClimateCondition climate)
    {
        float temp = 0;
        EnumHandling handling = EnumHandling.PassThrough;
        foreach (IRoomModule module in roomModules)
        {
            module.GetTemperatureForRoom(roomness, climate, ref temp, out handling);
            if (!handling.CanPassThrough())
                break;
        }
        if (handling.CanRunDefault())
            defaultModule.GetTemperatureForRoom(roomness, climate, ref temp, out handling);
        
        return temp;
    }

    /// <summary>
    /// Gets a string describing the temperature bonus given by this room
    /// </summary>
    public string GetTempBonusString()
    {
        return GetTempBonusString(this.roomness);
    }

    /// <summary>
    /// Gets a string describing the temperature bonus given by this room
    /// </summary>
    public void GetTempBonusString(StringBuilder sb)
    {
        GetTempBonusString(this.roomness, sb);
    }

    /// <summary>
    /// Gets a string describing the temperature bonus given a room, based on roomness
    /// </summary>
    public static string GetTempBonusString(int roomness)
    {
        string bonusString = null;
        EnumHandling handling = EnumHandling.PassThrough;
        foreach (IRoomModule module in roomModules)
        {
            module.GetTempBonusString(roomness, ref bonusString, out handling);
            if (!handling.CanPassThrough())
                break;
        }
        if (handling.CanRunDefault())
            defaultModule.GetTempBonusString(roomness, ref bonusString, out handling);
        
        return bonusString;
    }

    /// <summary>
    /// Gets a string describing the temperature bonus given a room, based on roomness
    /// </summary>
    public static void GetTempBonusString(int roomness, StringBuilder sb)
    {
        string s = GetTempBonusString(roomness);
        if (s != null)
            sb.AppendLine(s);
    }
}