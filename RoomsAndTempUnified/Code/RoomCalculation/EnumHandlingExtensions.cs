using Vintagestory.API.Common;

namespace RoomsAndTempUnified.Code.RoomCalculation;

public static class EnumHandlingExtensions
{
	public static bool CanPassThrough(this EnumHandling handling)
	{
		return handling == EnumHandling.PassThrough || handling == EnumHandling.PreventDefault;
	}
	
	public static bool CanRunDefault(this EnumHandling handling)
	{
		return handling == EnumHandling.Handled || handling == EnumHandling.PassThrough;
	}
}