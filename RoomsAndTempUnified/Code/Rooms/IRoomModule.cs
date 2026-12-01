using Vintagestory.API.Common;

namespace RoomsAndTempUnified.Code.Rooms;

public interface IRoomModule
{
	/// <summary>
	/// Gets the temperature bonus of a room based on its roomness
	/// </summary>
	/// <param name="roomness">The roomness value of the room</param>
	/// <param name="tempBonus">The temperature bonus to apply</param>
	/// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
	/// <remarks>Base module will be called last</remarks>
	public void GetTemperatureBonus(int roomness, ref int tempBonus, out EnumHandling handling);

	/// <summary>
	/// Gets the temperature of a room based on roomness of the room and the current climate
	/// </summary>
	/// <param name="roomness">The roomness value of the room</param>
	/// <param name="climate">The climate data for the room (or block being compared)</param>
	/// <param name="temp">The calculated temperature of the room</param>
	/// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
	/// <remarks>Base module will be called last</remarks>
	public void GetTemperatureForRoom(int roomness, ClimateCondition climate, ref float temp, out EnumHandling handling);

	/// <summary>
	/// Gets a string describing the temperature bonus given a room, based on roomness
	/// </summary>
	/// <param name="roomness">The roomness value of the room</param>
	/// <param name="bonusString">The string to describe the temperature bonus</param>
	/// <param name="handling">How the other modules should be handled once this module has finished processing.</param>
	/// <remarks>Base module will be called last</remarks>
	public void GetTempBonusString(int roomness, ref string bonusString, out EnumHandling handling);
}