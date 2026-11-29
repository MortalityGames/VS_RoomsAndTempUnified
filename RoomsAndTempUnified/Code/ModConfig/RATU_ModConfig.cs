namespace RoomsAndTempUnified.Code.ModConfig;

public class RATU_ModConfig
{
    /// <summary>
    /// The maximum size of a room (WxDxH)
    /// </summary>
    public int maxRoomSize = 14;
    /// <summary>
    /// Default calculation for cellar. Each dimension must be smaller than this value. This value cannot be larger than <c>maxRoomSize</c>.
    /// </summary>
    public int maxCellarSize = 7;
    /// <summary>
    /// Alternate calculation for cellar. The max size of the largest dimension of the cellar. This value cannot be larger than <c>maxRoomSize</c>.
    /// </summary>
    /// <remarks>
    /// One dimension of the cellar can be up to <c>altMaxCellarSize</c> but total volume must be less than <c>altMaxCellarVolume</c>
    /// See https://wiki.vintagestory.at/Room#Creation_3
    /// </remarks>
    public int altMaxCellarSize = 9;
    /// <summary>
    /// Alternate calculation for cellar. Total possible volume that a cellar can be
    /// </summary>
    /// <remarks>
    /// One dimension of the cellar can be up to <c>altMaxCellarSize</c> but total volume must be less than <c>altMaxCellarVolume</c>
    /// See https://wiki.vintagestory.at/Room#Creation_3
    /// </remarks>
    public int altMaxCellarVolume = 150;
    
    /// <summary>
    /// The temperature bonus to berries, crops, fruit trees, beehives, etc for being in a greenhouse
    /// </summary>
    public int greenhouseTempBonus = 5;
}