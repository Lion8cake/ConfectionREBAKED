using Mono.Cecil.Cil;
using MonoMod.Cil;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.Items.Weapons;
using TheConfectionRebirth.ModSupport;
using TheConfectionRebirth.Tiles;
using TheConfectionRebirth.Walls;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionWorldgenEdits
	{
		internal static void BiomeChestGen(ILContext il)
		{
			ILCursor c = new(il);

			int uniqueChestCountIndex = -1; // num (as of 19/12/2026)
			int itteratorIndex = -1; // the i of the for loop 
			int chestXIndex = -1;
			int chestTileTypeIndex = -1;
			int mainItemInChestIndex = -1;
			int chestStyleIndex = -1;

			VariableDefinition confectionChestGenerationID = new(il.Import(typeof(int)));
			il.Body.Variables.Add(confectionChestGenerationID);

			//Goto the middle of "num2 = num;" and hyjack the statement to modify "num" with extra chests that need to be generated
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(6), i => i.MatchStloc(out uniqueChestCountIndex), i => i.MatchLdloc(uniqueChestCountIndex));
			// Take in the num and modify the num value before fixing the hyjacked statement
			c.EmitLdloca(confectionChestGenerationID);
			c.EmitDelegate((int num, ref int confChestGenID) =>
			{
				confChestGenID = num; // Saves the current num to use for when checking if the chest is the confection chest
				if (Main.drunkWorld)
					return num + 1;
				return num;
			});
			c.EmitStloc(uniqueChestCountIndex);
			c.EmitLdloc(uniqueChestCountIndex);
			// Statement is hyjacked due to a jump linking onto the statement. To avoid having to change the jump, we just hyjack the statement instead

			c.GotoNext(i => i.MatchLdcI4(0), i => i.MatchStloc(out itteratorIndex), i => i.MatchBr(out _)); // gets the index for the itterator 

			c.GotoNext(i => i.MatchLdcI4(21), i => i.MatchStloc(out chestTileTypeIndex), i => i.MatchLdcI4(0), i => i.MatchStloc(out mainItemInChestIndex), i => i.MatchLdcI4(0), i => i.MatchStloc(out chestStyleIndex));
			// indicies for the chest variables

			// hyjack the AddBurriedChest call to add/modify biome chests 
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(ItemID.VampireKnives), i => i.MatchStloc(out _), i => i.MatchLdloc(out chestXIndex));
			// again, chestX (or num4) is used in a jump. So we intake it along with all other parameters and then emit it again at the end to fix any IL
			c.EmitLdloc(uniqueChestCountIndex);
			c.EmitLdloc(itteratorIndex);
			c.EmitLdloca(chestTileTypeIndex);
			c.EmitLdloca(mainItemInChestIndex);
			c.EmitLdloca(chestStyleIndex);
			c.EmitLdloc(confectionChestGenerationID);
			// Modification of the chest settings
			c.EmitDelegate((int irrelivant, int num, int i, ref ushort chestTileType, ref int mainItemInChest, ref int chestStyle, int confChestGenID) =>
			{
				int switchIndex = (i % num);
				if (switchIndex == 2 && ConfectionWorldGeneration.confection)
				{
					chestTileType = (ushort)ModContent.TileType<ConfectionBiomeChestTile>();
					chestStyle = 1;
					mainItemInChest = ModContent.ItemType<PopRocket>();
				}
				if (switchIndex == confChestGenID)
				{
					if (ConfectionWorldGeneration.confection)
					{
						chestStyle = 26;
						mainItemInChest = ItemID.RainbowGun;
					}
					else
					{
						chestTileType = (ushort)ModContent.TileType<ConfectionBiomeChestTile>();
						chestStyle = 1;
						mainItemInChest = ModContent.ItemType<PopRocket>();
					}
				}
			});
			// again, emitted to fix any broken IL after hyjacking
			c.EmitLdloc(chestXIndex);
		}

		internal static void On_WorldGen_UpdateWorld_OvergroundTile(On_WorldGen.orig_UpdateWorld_OvergroundTile orig, int i, int j, int wallDist)
		{
			orig.Invoke(i, j, wallDist);
			WallSpread(i, j, wallDist);
		}

		internal static void On_WorldGen_UpdateWorld_UndergroundTile(On_WorldGen.orig_UpdateWorld_UndergroundTile orig, int i, int j, int wallDist)
		{
			orig.Invoke(i, j, wallDist);
			WallSpread(i, j, wallDist);
		}

		internal static void On_WorldGen_SpreadDesertWalls(On_WorldGen.orig_SpreadDesertWalls orig, int wallDist, int i, int j)
		{
			orig.Invoke(wallDist, i, j);
			if (WorldGen.InWorld(i, j, 10) || (WallID.Sets.Conversion.Sandstone[Main.tile[i, j].WallType] && (Main.tile[i, j].HasTile || TileID.Sets.Conversion.Sandstone[Main.tile[i, j].TileType]) && WallID.Sets.Conversion.HardenedSand[Main.tile[i, j].WallType]))
			{
				bool num = false;
				int wall = Main.tile[i, j].WallType;
				int type = Main.tile[i, j].TileType;
				if (ConfectionIDs.Sets.IsNaturalConfectionWall[wall] || (ConfectionIDs.Sets.IsExtraConfectionWall[wall] && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread == "Full Spread") || ConfectionIDs.Sets.IsNaturalConfectionTile[type] || (ConfectionIDs.Sets.IsExtraConfectionTile[type] && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread == "Full Spread"))
				{
					num = true;
				}
				if (num == false)
				{
					return;
				}
				int num2 = i + WorldGen.genRand.Next(-2, 3);
				int num3 = j + WorldGen.genRand.Next(-2, 3);
				bool flag = false;
				if (WallID.Sets.Conversion.PureSand[Main.tile[num2, num3].WallType])
				{
					if (num == true)
					{
						for (int num4 = i - wallDist; num4 < i + wallDist; num4++)
						{
							for (int num5 = j - wallDist; num5 < j + wallDist; num5++)
							{
								int type2 = Main.tile[num4, num5].TileType;
								if (Main.tile[num4, num5].HasTile && (ConfectionIDs.Sets.IsNaturalConfectionTile[type2] || (ConfectionIDs.Sets.IsExtraConfectionTile[type2] && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread == "Full Spread")))
								{
									flag = true;
									break;
								}
							}
							if (flag)
							{
								break;
							}
						}
					}
				}
				if (!flag)
				{
					return;
				}
				ushort? num6 = null;
				if (WallID.Sets.Conversion.Sandstone[Main.tile[num2, num3].WallType])
				{
					if (num == true)
					{
						num6 = (ushort)ModContent.WallType<HardenedCreamsandWall>();
					}
				}
				if (WallID.Sets.Conversion.HardenedSand[Main.tile[num2, num3].WallType])
				{
					if (num == true)
					{
						num6 = (ushort)ModContent.WallType<CreamsandstoneWall>();
					}
				}
				if (num6.HasValue && Main.tile[num2, num3].WallType != num6.Value)
				{
					Main.tile[num2, num3].WallType = num6.Value;
					if (Main.netMode == 2)
					{
						NetMessage.SendTileSquare(-1, num2, num3);
					}
				}
			}
		}

		internal static void On_WorldGen_hardUpdateWorld(On_WorldGen.orig_hardUpdateWorld orig, int i, int j)
		{
			orig.Invoke(i, j);
			if (Main.hardMode && !Main.tile[i, j].IsActuated)
			{
				int type = Main.tile[i, j].TileType;
				if ((NPC.downedPlantBoss && WorldGen.genRand.NextBool(2)) || WorldGen.AllowedToSpreadInfections)
				{
					if (ConfectionIDs.Sets.IsNaturalConfectionTile[type] || (ConfectionIDs.Sets.IsExtraConfectionTile[type] && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread == "Full Spread"))
					{
						bool flag4 = true;
						while (flag4)
						{
							flag4 = false;
							int num15 = i + WorldGen.genRand.Next(-3, 4);
							int num16 = j + WorldGen.genRand.Next(-3, 4);
							if (!WorldGen.InWorld(num15, num16, 10) || WorldGen.CountNearBlocksTypes(num15, num16, 2, 1, 27) > 0)
							{
								continue;
							}
							if (Main.tile[num15, num16].TileType == 2)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamGrass>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == 477)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<GolfGrassConfected>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == 1 || Main.tileMoss[Main.tile[num15, num16].TileType])
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<Creamstone>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == 53)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<Creamsand>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == 396)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<Creamsandstone>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == 397)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<HardenedCreamsand>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == 161)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag4 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<OrangeIce>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
						}
					}
				}
			}

			if (Main.hardMode && !Main.tile[i, j].IsActuated)
			{
				int type = Main.tile[i, j].TileType;
				if ((NPC.downedPlantBoss && WorldGen.genRand.NextBool(2)) || WorldGen.AllowedToSpreadInfections)
				{
					if ((ConfectionIDs.Sets.IsNaturalConfectionTile[type] || (ConfectionIDs.Sets.IsExtraConfectionTile[type]) && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread == "Full Spread") && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread != "No Spread")
					{
						bool flag40 = true;
						while (flag40)
						{
							flag40 = false;
							int num15 = i + WorldGen.genRand.Next(-3, 4);
							int num16 = j + WorldGen.genRand.Next(-3, 4);
							if (!WorldGen.InWorld(num15, num16, 10) || WorldGen.CountNearBlocksTypes(num15, num16, 2, 1, 27) > 0)
							{
								continue;
							}
							if (Main.tile[num15, num16].TileType == TileID.Dirt)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CookieBlock>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.SnowBlock)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamBlock>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.Cloud)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<PinkFairyFloss>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.RainCloud)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<PurpleFairyFloss>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.SnowCloud)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<BlueFairyFloss>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							if (Main.tile[num15, num16].TileType == TileID.Amethyst)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneAmethyst>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.Topaz)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneTopaz>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.Sapphire)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneSaphire>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.Emerald)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneEmerald>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.Ruby)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneRuby>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.Diamond)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneDiamond>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.DirtiestBlock)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CookiestCookieBlock>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.GreenMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossGreen>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.BrownMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossBrown>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.RedMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossRed>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.BlueMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossBlue>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.PurpleMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossPurple>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.LavaMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossLava>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.KryptonMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossKrypton>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.XenonMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossXenon>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.ArgonMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossArgon>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.VioletMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossNeon>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
							else if (Main.tile[num15, num16].TileType == TileID.RainbowMoss)
							{
								if (WorldGen.genRand.NextBool(2))
								{
									flag40 = true;
								}
								Main.tile[num15, num16].TileType = (ushort)ModContent.TileType<CreamstoneMossHelium>();
								WorldGen.SquareTileFrame(num15, num16);
								NetMessage.SendTileSquare(-1, num15, num16);
							}
						}
					}
				}
			}
		}

		internal static void WallSpread(int i, int j, int wallDist)
		{
			if (WorldGen.AllowedToSpreadInfections)
			{
				if (Main.tile[i, j].WallType == ModContent.WallType<CreamGrassWall>() || (Main.tile[i, j].TileType == ModContent.TileType<CreamGrass>() && Main.tile[i, j].HasTile))
				{
					int num30 = i + WorldGen.genRand.Next(-2, 3);
					int num31 = j + WorldGen.genRand.Next(-2, 3);
					if ((WorldGen.InWorld(num30, num31, 10) && Main.tile[num30, num31].WallType == 63) || Main.tile[num30, num31].WallType == 65 || Main.tile[num30, num31].WallType == 66 || Main.tile[num30, num31].WallType == 68)
					{
						bool flag4 = false;
						for (int num32 = i - wallDist; num32 < i + wallDist; num32++)
						{
							for (int num33 = j - wallDist; num33 < j + wallDist; num33++)
							{
								if (Main.tile[num32, num33].HasTile)
								{
									int type6 = Main.tile[num32, num33].TileType;
									if (type6 == ModContent.TileType<CreamGrass>() || type6 == ModContent.TileType<CreamGrass_Foliage>() || type6 == ModContent.TileType<CreamVines>() || type6 == ModContent.TileType<Creamsand>() || type6 == ModContent.TileType<Creamstone>() || type6 == ModContent.TileType<OrangeIce>() || type6 == ModContent.TileType<HardenedCreamsand>() || type6 == ModContent.TileType<Creamsandstone>() || type6 == ModContent.TileType<GolfGrassConfected>())
									{
										flag4 = true;
										break;
									}
								}
							}
						}
						if (flag4)
						{
							Main.tile[num30, num31].WallType = (ushort)ModContent.WallType<CreamGrassWall>();
							if (Main.netMode == 2)
							{
								NetMessage.SendTileSquare(-1, num30, num31);
							}
						}
					}
				}
				if ((Main.tile[i, j].WallType == ModContent.WallType<CookieWall>() || (Main.tile[i, j].TileType == ModContent.TileType<CookieBlock>() && Main.tile[i, j].HasTile)) && ModContent.GetInstance<ConfectionServerConfig>().CookieSpread == "Full Spread")
				{
					int num30 = i + WorldGen.genRand.Next(-2, 3);
					int num31 = j + WorldGen.genRand.Next(-2, 3);
					if (Main.tile[num30, num31].WallType == 2 || Main.tile[num30, num31].WallType == 16)
					{
						bool flag4 = false;
						for (int num32 = i - wallDist; num32 < i + wallDist; num32++)
						{
							for (int num33 = j - wallDist; num33 < j + wallDist; num33++)
							{
								if (Main.tile[num32, num33].HasTile)
								{
									int type6 = Main.tile[num32, num33].TileType;
									if (type6 == ModContent.TileType<CreamGrass>() || type6 == ModContent.TileType<CreamGrass_Foliage>() || type6 == ModContent.TileType<CreamVines>() || type6 == ModContent.TileType<Creamsand>() || type6 == ModContent.TileType<Creamstone>() || type6 == ModContent.TileType<OrangeIce>() || type6 == ModContent.TileType<HardenedCreamsand>() || type6 == ModContent.TileType<Creamsandstone>() || type6 == ModContent.TileType<GolfGrassConfected>())
									{
										flag4 = true;
										break;
									}
								}
							}
						}
						if (flag4)
						{
							Main.tile[num30, num31].WallType = (ushort)ModContent.WallType<CookieWall>();
							if (Main.netMode == 2)
							{
								NetMessage.SendTileSquare(-1, num30, num31);
							}
						}
					}
				}
			}
		}

		internal static PaintingEntry NewImpactGen(On_DungeonGlobalPaintings.orig_Paintings_RandomDungeonPainting orig)
		{
			PaintingEntry entryChosenVanilla = orig.Invoke();
			if (entryChosenVanilla.tileType == TileID.Painting6X4 && entryChosenVanilla.style == 6 && WorldGen.genRand.NextBool(2))
			{
				entryChosenVanilla.tileType = ModContent.TileType<Impact2>();
				entryChosenVanilla.style = 0;
			}
			return entryChosenVanilla;
		}

		internal static bool nearImpact2(On_WorldGen.orig_nearPicture2 orig, int x, int y)
		{
			if (!(Main.tile[x, y].WallType != 7 && Main.tile[x, y].WallType != 8 && Main.tile[x, y].WallType != 9))
			{
				for (int k = x - 15; k <= x + 15; k++)
				{
					for (int l = y - 10; l <= y + 10; l++)
					{
						if (Main.tile[k, l].HasTile && Main.tile[k, l].TileType == ModContent.TileType<Impact2>())
						{
							return true;
						}
					}
				}
			}
			return orig.Invoke(x, y);
		}

		internal static bool placeImpact(On_WorldGen.orig_PlaceTile orig, int i, int j, int Type, bool mute, bool forced, int plr, int style)
		{
			bool flag = orig.Invoke(i, j, Type, mute, forced, plr, style);
			int num = Type;
			if (i >= 0 && j >= 0 && i < Main.maxTilesX && j < Main.maxTilesY)
			{
				Tile tile = Main.tile[i, j];
				if (forced || Collision.EmptyTile(i, j) || !Main.tileSolid[num])
				{
					if (num == ModContent.TileType<Impact2>())
					{
						WorldGen.Place6x4Wall(i, j, (ushort)num, style);
						if (tile.HasTile)
						{
							return true;
						}
					}
				}
			}
			return flag;
		}

		internal static void On_WorldGen_ConvertSkyIslands(On_WorldGen.orig_ConvertSkyIslands orig, int convertType, bool growTrees)
		{
			if (ConfectionWorldGeneration.confection)
			{
				int num = 0;
				for (int i = 20; (double)i < Main.worldSurface; i++)
				{
					for (int j = 20; j < Main.maxTilesX - 20; j++)
					{
						Tile tile = Main.tile[j, i];
						if (tile.HasTile && TileID.Sets.Clouds[tile.TileType])
						{
							num = i;
							break;
						}
					}
				}
				for (int k = 20; k <= Main.maxTilesX - 20; k++)
				{
					for (int l = 20; l < num; l++)
					{
						Tile tile2 = Main.tile[k, l];
						Tile tile3 = Main.tile[k, l - 1];
						if (tile2.HasTile && (tile2.TileType == 2 || tile2.TileType == 0 || tile2.TileType == TileID.Cloud || tile2.TileType == TileID.RainCloud || tile2.TileType == TileID.SnowCloud))
						{
							if (tile3.TileType == 596 || tile3.TileType == 616)
							{
								WorldGen.KillTile(k, l - 1);
							}
							if (ConfectionModCalling.AltLibrary == null)
								WorldGen.Convert(k, l, ModContent.GetInstance<ConfectionBiomeConversion>().Type, 1, true, true);
							else
								ConfectionModCalling.ConfectionConvert(k, l, 1);
							ushort type = tile3.TileType;
							if ((uint)(type - 82) <= 1u || (uint)(type - 185) <= 2u || type == 227)
							{
								WorldGen.KillTile(k, l - 1);
							}
							if (growTrees && WorldGen._genRand.NextBool(3))
							{
								WorldGen.GrowTree(k, l);
							}
						}
					}
				}
				for (int n = 0; n < Main.maxTilesX; n++)
				{
					for (int m = 0; m < Main.maxTilesY; m++)
					{
						if (Main.tile[n, m].HasTile && Main.tile[n, m].TileType == TileID.WaterFountain)
						{
							Tile tile = Main.tile[n, m];
							tile.HasTile = false;
						}
					}
				}
			}
			else
			{
				orig.Invoke(convertType, growTrees);
			}
		}

		internal static void GERunnerEditer(On_WorldGen.orig_GERunner orig, int i, int j, double speedX, double speedY, bool good)
		{
			if (good && ConfectionWorldGeneration.confection)
			{
				ConfectionWorldGeneration.ConfectGERunner(i, j, speedX, speedY, good);
				return;
			}
			else
			{
				ConfectionWorldGeneration.GERunnerEdits(i, j, speedX, speedY, good);
			}
			orig.Invoke(i, j, speedX, speedY, good);
		}
	}
}
