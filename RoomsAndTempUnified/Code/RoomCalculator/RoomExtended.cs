using System.Text;
using Vintagestory.API.Config;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.RoomCalculator;

public class RoomExtended : Room
{
    public int roomness;
    
    public int GetRoomness()
    {
        return this.roomness;
    }

    public int GetTemperatureBonus()
    {
        return GetTemperatureBonus(this.roomness);
    }

    public static int GetTemperatureBonus(int roomness)
    {
        if (roomness > 0)
            return RATU_ModSystem.ratuModConfig.greenhouseTempBonus;
        else
            return 0;
    }

    public string GetTempBonusString()
    {
        return GetTempBonusString(this.roomness);
    }

    public void GetTempBonusString(StringBuilder sb)
    {
        GetTempBonusString(this.roomness, sb);
    }

    public static string GetTempBonusString(int roomness)
    {
        int tempBonus = GetTemperatureBonus(roomness);
        if (tempBonus > 0)
            return Lang.Get("shadehouse:greenhousetempbonus", tempBonus.ToString("+#;-#;0"));   //TODO Replace with lang for this mod
        else
            return null;
    }

    public static void GetTempBonusString(int roomness, StringBuilder sb)
    {
        string s = GetTempBonusString(roomness);
        if (s != null)
            sb.AppendLine(s);
    }
}