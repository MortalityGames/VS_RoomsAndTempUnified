using System;
using RoomsAndTempUnified.Code.Rooms;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.MathTools;
using Vintagestory.GameContent;

namespace RoomsAndTempUnified.Code.RoomCalculation;

/// <summary>
/// Class for overriding RoomRegistry FindRoomForPosition() method. To allow for much easier patching
/// </summary>
public class RoomCalculator
{
	//Config data (available to modules)
	public int MaxRoomSize { get; }
	public int MaxCellarSize { get; }
	public int AltMaxCellarSize { get; }
	public int AltMaxCellarVolume { get; }

	
	//Room and room processing data (available to modules)
	public IWorldAccessor World { get; private set; }
	public IBlockAccessor BlockAccess { get; private set; }
	public Vec3i RoomSize { get; private set; }
	public int RoomVolume { get; private set; }
	public bool IsCellar { get; private set; }
	public int CoolingWallCount { get; private set; }
	public int NonCoolingWallCount { get; private set; }
	public int ExitCount { get; set; }
	public bool AllChunksLoaded { get; private set; }
	public Cuboidi Location { get; private set; }
	public byte[] PosInRoom { get; private set; }
	
	public bool IsSmallRoom => IsCellar && ExitCount == 0;
	
	//Internal data for room processing
	private int iteration = 0;
	public int ArraySize { get; }
	private readonly int arraySizeHalf;
	private readonly int arraySizeMax;
	private readonly int[] currentVisited;
	
	private BaseRoomCalculatorModule defaultModule = new BaseRoomCalculatorModule();
	private static FastList<IRoomCalculatorModule> roomCalculatorModules = new FastList<IRoomCalculatorModule>();

	/// <summary>
	/// Register an IRoomCalculatorModule to be called as part of the FindRoomForPosition() process
	/// </summary>
	internal static void RegisterRoomCalulatorModule(IRoomCalculatorModule module)
	{
		foreach (IRoomCalculatorModule curModule in roomCalculatorModules)
		{
			if (module.GetType() == curModule.GetType())
				throw new Exception("Cannot Register same IRoomCalculatorModule more than once");
		}
		if (!roomCalculatorModules.Contains(module))
			roomCalculatorModules.Add(module);
	}

	/// <summary>
	/// Gets modules that have been registered for room calculation
	/// </summary>
	private static FastList<IRoomCalculatorModule> GetRoomCalculatorModules()
	{
		return roomCalculatorModules;
	}

	public RoomCalculator()
	{
		MaxRoomSize = Math.Clamp(RATU_ModSystem.ratuModConfig.maxRoomSize, 1, 512);
		MaxCellarSize = Math.Clamp(RATU_ModSystem.ratuModConfig.maxCellarSize, 1, MaxRoomSize);
		AltMaxCellarSize = Math.Clamp(RATU_ModSystem.ratuModConfig.altMaxCellarSize, 1, MaxRoomSize);
		AltMaxCellarVolume = RATU_ModSystem.ratuModConfig.altMaxCellarVolume;
		
		this.ArraySize = MaxRoomSize * 2 + 1;
		arraySizeHalf = (this.ArraySize - 1) / 2;
		arraySizeMax = arraySizeHalf + arraySizeHalf;
		currentVisited = new int[ArraySize * ArraySize * ArraySize];
	}
	
	/// <summary>
	/// Determine if a room is present at position and calculate room parameters
	/// </summary>
	public Room FindRoomForPosition(ICachingBlockAccessor blockAccess, IWorldAccessor world, BlockPos pos)
	{
		this.World = world;
		this.BlockAccess = blockAccess;
		
		//Initialise data
		RoomSize = null;
		RoomVolume = -1;
		IsCellar = false;
		CoolingWallCount = 0;
		NonCoolingWallCount = 0;
		ExitCount = 0;
		AllChunksLoaded = true;
		Location = null;
		PosInRoom = null;
		EnumHandling handling;
		
		defaultModule.Initialise(this);
		foreach (IRoomCalculatorModule module in roomCalculatorModules)
		{
			module.Initialise(this);
		}
		
		QueueOfInt bfsQueue = new QueueOfInt();
		bfsQueue.Enqueue((arraySizeHalf << PackedX) | (arraySizeHalf << PackedY) | (arraySizeHalf << PackedZ));
		int visitedIndex = (arraySizeHalf * (this.ArraySize + 1)) * this.ArraySize + arraySizeHalf;
		int i = this.iteration + 1;
		this.iteration = i;
		int iteration = i;
		this.currentVisited[visitedIndex] = iteration;
		blockAccess.Begin();
		int minx = MaxRoomSize;
		int miny = MaxRoomSize;
		int minz = MaxRoomSize;
		int maxx = MaxRoomSize;
		int maxy = MaxRoomSize;
		int maxz = MaxRoomSize;
		int posX = pos.X - MaxRoomSize;
		int posY = pos.Y - MaxRoomSize;
		int posZ = pos.Z - MaxRoomSize;
		BlockPos npos = new BlockPos(pos.dimension);
		BlockPos bpos = new BlockPos(pos.dimension);
		
		//Start iterating over blocks
		while (bfsQueue.Count > 0)
		{
			int packedPos = bfsQueue.Dequeue();
			int dx, dy, dz;
			UnpackBlockPos(packedPos, out dx, out dy, out dz);
			npos.Set(posX + dx, posY + dy, posZ + dz);
			bpos.Set(npos);
			//Clamp to room min/max bounds
			if (dx < minx)
				minx = dx;
			else if (dx > maxx)
				maxx = dx;
			
			if (dy < miny)
				miny = dy;
			else if (dy > maxy)
				maxy = dy;
			
			if (dz < minz)
				minz = dz;
			else if (dz > maxz)
				maxz = dz;
			
			//Check all size of current block
			Block bBlock = blockAccess.GetBlock(bpos);
			foreach (BlockFacing facing in BlockFacing.ALLFACES)
			{
				facing.IterateThruFacingOffsets(npos);
				int heatRetention = bBlock.GetRetention(bpos, facing, EnumRetentionType.Heat);
				if (bBlock.Id != 0 && heatRetention != 0)
				{
					if (heatRetention < 0)
					{
						CoolingWallCount -= heatRetention;
					}
					else
					{
						NonCoolingWallCount += heatRetention;
					}
				}
				else if (!blockAccess.IsValidPos(npos))
				{
					NonCoolingWallCount++;
				}
				else
				{
					Block block = blockAccess.GetBlock(npos);
					AllChunksLoaded &= blockAccess.LastChunkLoaded;
					heatRetention = block.GetRetention(npos, facing.Opposite, EnumRetentionType.Heat);
					if (heatRetention != 0)
					{
						if (heatRetention < 0)
						{
							CoolingWallCount -= heatRetention;
						}
						else
						{
							NonCoolingWallCount += heatRetention;
						}
					}
					else
					{
						dx = npos.X - posX;
						dy = npos.Y - posY;
						dz = npos.Z - posZ;
						bool outsideCube = false;
						switch (facing.Index)
						{
							case BlockFacing.indexNORTH:
								if (dz < minz)
									outsideCube = dz < 0 || maxz - minz + 1 >= MaxRoomSize;
								break;
							case BlockFacing.indexEAST:
								if (dx > maxx)
									outsideCube = dx > arraySizeMax || maxx - minx + 1 >= MaxRoomSize;
								break;
							case BlockFacing.indexSOUTH:
								if (dz > maxz)
									outsideCube = dz > arraySizeMax || maxz - minz + 1 >= MaxRoomSize;
								break;
							case BlockFacing.indexWEST:
								if (dx < minx)
									outsideCube = dx < 0 || maxx - minx + 1 >= MaxRoomSize;
								break;
							case BlockFacing.indexUP:
								if (dy > maxy)
									outsideCube = dy > arraySizeMax || maxy - miny + 1 >= MaxRoomSize;
								break;
							case BlockFacing.indexDOWN:
								if (dy < miny)
									outsideCube = dy < 0 || maxy - miny + 1 >= MaxRoomSize;
								break;
						}
						
						if (outsideCube)
						{
							ExitCount++;
						}
						else
						{
							visitedIndex = (dx * this.ArraySize + dy) * this.ArraySize + dz;
							if (this.currentVisited[visitedIndex] != iteration)
							{
								this.currentVisited[visitedIndex] = iteration;
								
								//Check for skylight (or otherwise check blocks that are inside room)
								int skyLightIndex = dx * this.ArraySize + dz;
								handling = EnumHandling.PassThrough;
								foreach (IRoomCalculatorModule module in roomCalculatorModules)
								{
									module.CheckSkylights(iteration, dx, dy, dz, npos, this, out handling);
									if (!handling.CanPassThrough())
										break;
								}
								if (handling.CanRunDefault())
									defaultModule.CheckSkylights(iteration, dx, dy, dz, npos, this, out handling);
								
								bfsQueue.Enqueue(PackBlockPos(dx, dy, dz));
							}
						}
					}
				}
			}
		}
		
		//Calculate room dimensions and volume
		Location = new Cuboidi(posX + minx, posY + miny, posZ + minz, posX + maxx, posY + maxy, posZ + maxz);
		RoomSize = new Vec3i(maxx - minx + 1, maxy - miny + 1, maxz - minz + 1);
		PosInRoom = new byte[(RoomSize.X * RoomSize.Y * RoomSize.Z + 7) / 8];
		RoomVolume = 0;
		for (int dx = 0; dx < RoomSize.X; dx++)
		{
			for (int dy = 0; dy < RoomSize.Z; dy++)
			{
				visitedIndex = ((dx + minx) * this.ArraySize + (dy + miny)) * this.ArraySize + minz;
				for (int dz = 0; dz < RoomSize.Z; dz++)
				{
					if (this.currentVisited[visitedIndex + dz] == iteration)
					{
						int index = (dy * RoomSize.Z + dz) * RoomSize.X + dx;
						PosInRoom[index / 8] = (byte)((int)PosInRoom[index / 8] | (1 << index % 8));
						RoomVolume++;
					}
				}
			}
		}

		//Check if a cellar
		bool isCellar = false;
		handling = EnumHandling.PassThrough;
		foreach (IRoomCalculatorModule module in roomCalculatorModules)
		{
			module.CheckIsCellar(ref isCellar, this, out handling);
			if (!handling.CanPassThrough())
				break;
		}
		if (handling.CanRunDefault())
			defaultModule.CheckIsCellar(ref isCellar, this, out handling);
		this.IsCellar = isCellar;

		//Create room object
		RoomUnified room = null;
		handling = EnumHandling.PassThrough;
		foreach (IRoomCalculatorModule module in roomCalculatorModules)
		{
			module.CreateRoom(ref room, out handling);
			if (!handling.CanPassThrough())
				break;
		}
		if (handling.CanRunDefault() && room == null)
			defaultModule.CreateRoom(ref room, out handling);
		//Initialise room object
		handling = EnumHandling.PassThrough;
		defaultModule.InitialiseRoom(room, this, out handling);
		foreach (IRoomCalculatorModule module in roomCalculatorModules)
		{
			module.InitialiseRoom(room, this, out handling);
			if (!handling.CanPassThrough())
				break;
		}
		return room;
	}

	#region Packing BlockPos
	private const int PackedX = 20;
	private const int PackedY = 10;
	private const int PackedZ = 0;
	private const int PackedMax = 1023;
	
	//Pack BlockPos (x,y,z) into a single Int32
	private int PackBlockPos(BlockPos pos)
	{
		return PackBlockPos(pos.X, pos.Y, pos.Z);
	}

	//Pack BlockPos (x,y,z) into a single Int32
	private int PackBlockPos(int x, int y, int z)
	{
		return (x << PackedX) | (y << PackedY) | (z << PackedZ);
	}

	//Unpack BlockPos (x,y,z) from packed Int32
	private Vec3i UnpackBlockPos(int packedPos)
	{
		return new Vec3i((packedPos >> PackedX) & PackedMax, (packedPos >> PackedY) & PackedMax, (packedPos >> PackedZ) & PackedMax);
	}

	//Unpack BlockPos (x,y,z) from packed Int32
	private void UnpackBlockPos(int packedPos, out int x, out int y, out int z)
	{
		x = (packedPos >> PackedX) & PackedMax;
		y = (packedPos >> PackedY) & PackedMax;
		z = (packedPos >> PackedZ) & PackedMax;
	}
	#endregion
}