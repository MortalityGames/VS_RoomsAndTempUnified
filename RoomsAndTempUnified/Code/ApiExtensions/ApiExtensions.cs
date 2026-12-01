using System;
using RoomsAndTempUnified.Code.RoomCalculation;
using RoomsAndTempUnified.Code.Rooms;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace RoomsAndTempUnified.Code.ApiExtensions;

public static class ApiExtensions
{
	/// <summary>
	/// Register an IRoomCalculatorModule to be called as part of the FindRoomForPosition() process
	/// </summary>
	public static void RegisterRoomCalulatorModule(this ICoreAPI api, IRoomCalculatorModule module)
	{
		if (!(api is ICoreServerAPI))
			throw new Exception("api.RegisterRoomCalulatorModule() must be an ICoreServerAPI");
		RoomCalculator.RegisterRoomCalulatorModule(module);
	}
	
	/// <summary>
	/// Register an IRoomModule to be called as part of the room's methods
	/// </summary>
	public static void RegisterRoomModule(this ICoreAPI api, IRoomModule module)
	{
		RoomUnified.RegisterRoomModule(module);
	}
}