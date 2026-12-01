using Vintagestory.API.Common;
using Vintagestory.API.Config;

namespace RoomsAndTempUnified.Code.Rooms;

public class BaseRoomModule : IRoomModule
{
	public void GetTemperatureBonus(int roomness, ref int tempBonus, out EnumHandling handling)
	{
		if (roomness > 0)
		{
			tempBonus = RATU_ModSystem.ratuModConfig.greenhouseTempBonus;
			handling = EnumHandling.Handled;
		}
		else
		{
			handling = EnumHandling.PassThrough;
		}
	}
	
	public void GetTemperatureForRoom(int roomness, ClimateCondition climate, ref float temp, out EnumHandling handling)
	{
		int bonus = RoomUnified.GetTemperatureBonus(roomness);
		temp = climate.Temperature + bonus;
		handling = EnumHandling.Handled;
	}
	
	public void GetTempBonusString(int roomness, ref string bonusString, out EnumHandling handling)
	{
		if (roomness > 0)
		{
			int tempBonus = RoomUnified.GetTemperatureBonus(roomness);
			bonusString = Lang.Get("roomsandtempunified:greenhousetempbonus", tempBonus.ToString("+#;-#;0"));
			handling = EnumHandling.Handled;
		}
		else
		{
			handling = EnumHandling.PassThrough;
		}
	}
}