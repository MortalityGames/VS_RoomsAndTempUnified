using System.Text;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.Rooms;

/// <summary>
/// An overload of the Room class that is designed to handle all room-related 
/// </summary>
public class RoomUnified : Room
{
    /// <summary>
    /// A measure of the type of room. 0 = no room. 1 = greenhouse. -1 used by Shadehouses mod
    /// </summary>
    public int roomness;
    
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
        if (roomness > 0)
            return RATU_ModSystem.ratuModConfig.greenhouseTempBonus;
        else
            return 0;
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
        int bonus = GetTemperatureBonus(roomness);
        return climate.Temperature + bonus;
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
        int tempBonus = GetTemperatureBonus(roomness);
        if (tempBonus > 0)
            return Lang.Get("roomsandtempunified:greenhousetempbonus", tempBonus.ToString("+#;-#;0"));
        else
            return null;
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