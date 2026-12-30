using Microsoft.Xna.Framework;
using MonoMod.Cil;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;
using TheConfectionRebirth.Walls;

namespace TheConfectionRebirth.Hooks
{
	internal static class CreamGrassEdits
	{
		internal static bool PlaceLilypadsOatsAndCattails(On_WorldGen.orig_PlaceTile orig, int i, int j, int Type, bool mute, bool forced, int plr, int style)
		{
			if (i >= 0 && j >= 0 && i < Main.maxTilesX && j < Main.maxTilesY)
			{
				Tile tile = Main.tile[i, j];
				if (forced || Collision.EmptyTile(i, j) || !Main.tileSolid[Type])
				{
					if (Type == ModContent.TileType<CreamGrass_Foliage>())
					{
						if (WorldGen.IsFitToPlaceFlowerIn(i, j, Type))
						{
							if (tile.WallType >= 0 && WallID.Sets.AllowsPlantsToGrow[tile.WallType] && Main.tile[i, j + 1].WallType >= 0 && Main.tile[i, j + 1].WallType < WallLoader.WallCount && WallID.Sets.AllowsPlantsToGrow[Main.tile[i, j + 1].WallType])
							{
								if (WorldGen.genRand.NextBool(50) || WorldGen.genRand.NextBool(40))
								{
									tile.HasTile = true;
									tile.TileType = (ushort)Type;
									tile.TileFrameX = 144;
								}
								else if (WorldGen.genRand.NextBool(35) || (Main.tile[i, j].WallType >= WallID.GrassUnsafe && Main.tile[i, j].WallType <= WallID.HallowedGrassUnsafe) || Main.tile[i, j].WallType == ModContent.WallType<CreamGrassWall>())
								{
									tile.HasTile = true;
									tile.TileType = (ushort)Type;
									int num3 = WorldGen.genRand.NextFromList<int>(6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20);
									tile.TileFrameX = (short)(num3 * 18);
								}
								else
								{
									tile.HasTile = true;
									tile.TileType = (ushort)Type;
									tile.TileFrameX = (short)(WorldGen.genRand.Next(6) * 18);
								}
							}
						}
						return false;
					}
					if (tile.LiquidAmount > 0 || tile.CheckingLiquid)
					{
						int num5 = Type;
						if (!TileID.Sets.Torches[Type])
						{
							if (num5 <= ModContent.TileType<CreamSeaOats>())
							{
								if (num5 == ModContent.TileType<CreamSeaOats>())
								{
									return false;
								}
							}
						}
					}
					else if (Type == ModContent.TileType<CreamLilyPads>())
					{
						WorldGen.PlaceLilyPad(i, j);
					}
					else if (Type == ModContent.TileType<CreamCattails>())
					{
						WorldGen.PlaceCatTail(i, j);
					}
					else if (Type == ModContent.TileType<CreamSeaOats>())
					{
						ConfectionReflectionUtilities.PlantSeaOat(i, j);
					}
				}
			}
			return orig.Invoke(i, j, Type, mute, forced, plr, style);
		}

		internal static bool Flowerplacement(On_WorldGen.orig_IsFitToPlaceFlowerIn orig, int x, int y, int typeAttemptedToPlace)
		{
			bool flag = orig.Invoke(x, y, typeAttemptedToPlace);
			Tile tile = Main.tile[x, y + 1];
			if (tile.HasTile && tile.Slope == 0 && !tile.IsHalfBlock)
			{
				if ((tile.TileType == ModContent.TileType<CreamGrass>() || tile.TileType == ModContent.TileType<GolfGrassConfected>()) && typeAttemptedToPlace == ModContent.TileType<CreamGrass_Foliage>())
				{
					flag = true;
				}
			}
			return flag;
		}

		internal static void ConfectionMushroomAndGrassEdit(On_WorldGen.orig_PlantCheck_TryGetNewType orig, int x, int y, int down, ref int type, ref short frameX, out bool isMushroomOrSpore)
		{
			if (type == ModContent.TileType<CreamGrass_Foliage>())
			{
				isMushroomOrSpore = frameX == 144;
			}
			if (down == ModContent.TileType<CreamGrass>() || down == ModContent.TileType<GolfGrassConfected>())
			{
				type = ModContent.TileType<CreamGrass_Foliage>();
			}
			orig.Invoke(x, y, down, ref type, ref frameX, out isMushroomOrSpore);
		}

		internal static bool ConfectionGrassBadMatchEdit(On_WorldGen.orig_PlantCheck_IsBadTypeMatch orig, int down, int type)
		{
			bool flag = orig.Invoke(down, type);
			if (!flag)
			{
				if ((type != ModContent.TileType<CreamGrass_Foliage>() || down == ModContent.TileType<CreamGrass>() || down == ModContent.TileType<GolfGrassConfected>()))
				{
					return false;
				}
				return true;
			}
			return flag;
		}

		internal static void BurnGrass(ILContext il)
		{
			ILCursor c = new(il);
			int liquidX = -1;
			int liquidY = -1;
			int iVarNum = -1;
			int jVarNum = -1;
			int tileVarNum = -1;

			if (!c.TryGotoNext(
				i => i.MatchLdsfld<Main>(nameof(Main.tile)),
				i => i.MatchLdloc(out liquidX),
				i => i.MatchLdloc(out liquidY),
				i => i.MatchAdd(),
				i => i.MatchCall<Tilemap>("get_Item")))
			{
				ModContent.GetInstance<TheConfectionRebirth>().Logger.Debug("The Confection REBAKED: lava tile burning could not locate liquid X and Y instructions");
				return;
			}

			if (!c.TryGotoNext(
				MoveType.After,
				i => i.MatchLdloca(out iVarNum),
				i => i.MatchLdloca(out jVarNum),
				i => i.MatchCall<Tilemap>("get_Item"),
				i => i.MatchStloc(out tileVarNum),
				i => i.MatchLdloca(tileVarNum),
				i => i.MatchCall<Tile>("active"), //Gets the if statement checking if the tile at tile5 is active
				i => i.MatchBrfalse(out _))) //aka this places this BEFORE the check for normal grasses (normal, hallowed, corruption, (anything that uses dirt)
			{
				ModContent.GetInstance<TheConfectionRebirth>().Logger.Debug("The Confection REBAKED: lava tile burning instructions not found");
				return;
			}
			c.EmitLdloca(tileVarNum); //ref tile5
			c.EmitLdloc(iVarNum); //i
			c.EmitLdloc(jVarNum); //j
			c.EmitLdloc(liquidX); //num
			c.EmitLdloc(liquidY); //num2
			c.EmitDelegate((ref Tile tile5, int i, int j, int num, int num2) => 
			{
				if (tile5.TileType == ModContent.TileType<CreamGrass>() || tile5.TileType == ModContent.TileType<GolfGrassConfected>())
				{ //Turns Creamgrass or golf creamgrass into Cookie block when lava is near
					tile5.TileType = (ushort)ModContent.TileType<CookieBlock>();
					WorldGen.SquareTileFrame(i, j);
					if (Main.netMode == NetmodeID.Server)
					{
						NetMessage.SendTileSquare(-1, num, num2, 3);
					}
				}
			});
		}

		internal static bool PickaxeKillTile(On_Player.orig_DoesPickTargetTransformOnKill orig, Player self, HitTile hitCounter, int damage, int x, int y, int pickPower, int bufferIndex, Tile tileTarget)
		{
			if (hitCounter.AddDamage(bufferIndex, damage, updateAmount: false) >= 100 && (
				tileTarget.TileType == ModContent.TileType<CreamGrass>()
				|| tileTarget.TileType == ModContent.TileType<GolfGrassConfected>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossGreen>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossBrown>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossBlue>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossRed>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossPurple>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossKrypton>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossXenon>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossArgon>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossNeon>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossLava>()
				|| tileTarget.TileType == ModContent.TileType<CreamstoneMossHelium>()))
			{
				return true;
			}
			else
			{
				return orig.Invoke(self, hitCounter, damage, x, y, pickPower, bufferIndex, tileTarget);
			}
		}

		internal static void LawnSpawnPrevention(ILContext il)
		{
			ILCursor c = new(il);
			c.GotoNext(MoveType.After, i => i.MatchLdarg(3), i => i.MatchLdcI4(TileID.GolfGrass));
			c.EmitLdarg(3);
			c.EmitDelegate((bool isTileMowed, int tileType) =>
			{
				if (tileType == ModContent.TileType<GolfGrassConfected>())
				{
					return true;
				}
				return isTileMowed;
			});
		}

		internal static void SMARTLAWWWWWWNNNNNMOWWWWAAAAASSSSS(On_SmartCursorHelper.orig_Step_LawnMower orig, SmartCursorHelper.SmartCursorUsageInfo providedInfo, ref int fX, ref int fY)
		{
			orig.Invoke(providedInfo, ref fX, ref fY);
			List<Tuple<int, int>> _targets = ConfectionReflectionUtilities.GetTargets();
			if (providedInfo.item.type != ItemID.LawnMower || fX != -1 || fY != -1)
			{
				return;
			}
			_targets.Clear();
			for (int i = providedInfo.reachableStartX; i <= providedInfo.reachableEndX; i++)
			{
				for (int j = providedInfo.reachableStartY; j <= providedInfo.reachableEndY; j++)
				{
					Tile tile = Main.tile[i, j];
					if (tile.HasTile && (tile.TileType == ModContent.TileType<CreamGrass>()))
					{
						_targets.Add(new Tuple<int, int>(i, j));
					}
				}
			}
			if (_targets.Count > 0)
			{
				float num = -1f;
				Tuple<int, int> tuple = _targets[0];
				for (int k = 0; k < _targets.Count; k++)
				{
					float num2 = Vector2.Distance(new Vector2((float)_targets[k].Item1, (float)_targets[k].Item2) * 16f + Vector2.One * 8f, providedInfo.mouse);
					if (num == -1f || num2 < num)
					{
						num = num2;
						tuple = _targets[k];
					}
				}
				if (Collision.InTileBounds(tuple.Item1, tuple.Item2, providedInfo.reachableStartX, providedInfo.reachableStartY, providedInfo.reachableEndX, providedInfo.reachableEndY))
				{
					fX = tuple.Item1;
					fY = tuple.Item2;
				}
			}
			_targets.Clear();
		}

		internal static void LAWWWWNNNNMOOOWWWWWWAAAAAA(On_Player.orig_MowGrassTile orig, Player self, Vector2 thePos)
		{
			orig.Invoke(self, thePos);
			Point point = thePos.ToTileCoordinates();
			Tile tile = Main.tile[point.X, point.Y];
			ushort num = 0;
			if (tile.TileType == ModContent.TileType<CreamGrass>())
			{
				num = (ushort)ModContent.TileType<GolfGrassConfected>();
			}
			if (num != 0)
			{
				int num2 = WorldGen.KillTile_GetTileDustAmount(fail: true, tile, point.X, point.Y);
				for (int i = 0; i < num2; i++)
				{
					WorldGen.KillTile_MakeTileDust(point.X, point.Y, tile);
				}
				tile.TileType = num;
				if (Main.netMode == 1)
				{
					NetMessage.SendTileSquare(-1, point.X, point.Y);
				}
			}
		}

		internal static void CreamBeansSmartCursor(On_SmartCursorHelper.orig_Step_GrassSeeds orig, SmartCursorHelper.SmartCursorUsageInfo providedInfo, ref int focusedX, ref int focusedY)
		{
			orig.Invoke(providedInfo, ref focusedX, ref focusedY);
			List<Tuple<int, int>> _targets = ConfectionReflectionUtilities.GetTargets();
			if (focusedX > -1 || focusedY > -1)
			{
				return;
			}
			int type = providedInfo.item.type;
			if ((type < 0 || !ItemID.Sets.GrassSeeds[type]) && type != ModContent.ItemType<Items.Placeable.CreamBeans>())
			{
				return;
			}
			_targets.Clear();
			for (int i = providedInfo.reachableStartX; i <= providedInfo.reachableEndX; i++)
			{
				for (int j = providedInfo.reachableStartY; j <= providedInfo.reachableEndY; j++)
				{
					Tile tile = Main.tile[i, j];
					bool flag = !Main.tile[i - 1, j].HasTile || !Main.tile[i, j + 1].HasTile || !Main.tile[i + 1, j].HasTile || !Main.tile[i, j - 1].HasTile;
					bool flag2 = !Main.tile[i - 1, j - 1].HasTile || !Main.tile[i - 1, j + 1].HasTile || !Main.tile[i + 1, j + 1].HasTile || !Main.tile[i + 1, j - 1].HasTile;
					if (tile.HasTile && !tile.IsActuated && (flag || flag2))
					{
						bool flag3 = false;
						if (type == ModContent.ItemType<Items.Placeable.CreamBeans>())
						{
							flag3 = tile.TileType == ModContent.TileType<Tiles.CookieBlock>() || tile.TileType == TileID.Dirt;
						}
						if (flag3)
						{
							_targets.Add(new Tuple<int, int>(i, j));
						}
					}
				}
			}
			if (_targets.Count > 0)
			{
				float num = -1f;
				Tuple<int, int> tuple = _targets[0];
				for (int k = 0; k < _targets.Count; k++)
				{
					float num2 = Vector2.Distance(new Vector2((float)_targets[k].Item1, (float)_targets[k].Item2) * 16f + Vector2.One * 8f, providedInfo.mouse);
					if (num == -1f || num2 < num)
					{
						num = num2;
						tuple = _targets[k];
					}
				}
				if (Collision.InTileBounds(tuple.Item1, tuple.Item2, providedInfo.reachableStartX, providedInfo.reachableStartY, providedInfo.reachableEndX, providedInfo.reachableEndY))
				{
					focusedX = tuple.Item1;
					focusedY = tuple.Item2;
				}
			}
			_targets.Clear();
		}
	}
}
