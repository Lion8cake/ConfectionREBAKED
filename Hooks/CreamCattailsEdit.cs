using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class CreamCattailsEdit
	{
		public static int ClimbCreamCatTail(int originx, int originy)
		{
			int num = 0;
			int num2 = originy;
			while (num2 > 10)
			{
				Tile tile = Main.tile[originx, num2];
				if (!tile.HasTile || tile.TileType != ModContent.TileType<CreamCattails>())
				{
					break;
				}
				if (tile.TileFrameX >= 180)
				{
					num++;
					break;
				}
				num2--;
				num++;
			}
			return num;
		}

		internal static void GrowCattailEdit(On_WorldGen.orig_GrowCatTail orig, int x, int j)
		{
			ConfectionWorldGeneration.GrowCreamCatTail(x, j);
			orig.Invoke(x, j);
		}

		internal static void PlaceCattailEdit(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_0000 = c.DefineLabel();

			int xRangeVarNum = -1;
			int nearbyCattailsVarNum = -1;
			int waterHeightVarNum = -1;
			int tileTypeVarNum = -1;
			int num5VarNum = -1;

			c.GotoNext(
				i => i.MatchLdarg(1),
				i => i.MatchStloc(out waterHeightVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdcI4(7),
				i => i.MatchStloc(out xRangeVarNum),
				i => i.MatchLdcI4(0),
				i => i.MatchStloc(out nearbyCattailsVarNum));
			c.EmitLdarg(0); //x
			c.EmitLdloc(xRangeVarNum); //num2
			c.EmitLdloc(waterHeightVarNum); //num
			c.EmitLdloca(nearbyCattailsVarNum); //ref num3
			c.EmitDelegate((int x, int num2, int num, ref int num3) => 
			{
				for (int i = x - num2; i <= x + num2; i++)
				{
					for (int k = num - num2; k <= num + num2; k++)
					{
						if (Main.tile[i, k].HasTile && Main.tile[i, k].TileType == ModContent.TileType<CreamCattails>())
						{
							num3++;
							break;
						}
					}
				}
			});
			c.GotoNext(
				i => i.MatchCall<Tile>("get_type"),
				i => i.MatchLdindU2(),
				i => i.MatchStloc(out tileTypeVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdloc(out _),
				i => i.MatchRet(),
				i => i.MatchLdcI4(-1), //also known as m1
				i => i.MatchStloc(out num5VarNum));
			c.EmitLdloc(tileTypeVarNum); //type
			c.EmitLdloca(num5VarNum); //ref num5
			c.EmitDelegate((int type, ref int num5) => {
				if (type == ModContent.TileType<CreamGrass>() || type == ModContent.TileType<GolfGrassConfected>() || type == ModContent.TileType<Creamsand>())
				{
					num5 = ModContent.TileType<CreamCattails>();
				}
			});
			c.GotoNext(
				MoveType.After,
				i => i.MatchCall<Tile>("halfBrick"),
				i => i.MatchBrfalse(out _),
				i => i.MatchLdloc(out _),
				i => i.MatchRet(),
				i => i.MatchLdloc(out _),
				i => i.MatchLdcI4(1),
				i => i.MatchSub(),
				i => i.MatchStloc(waterHeightVarNum));
			c.EmitLdloc(num5VarNum); //num5
			c.EmitDelegate((int num5) => {
				return num5 == ModContent.TileType<CreamCattails>();
			});
			c.EmitBrfalse(IL_0000);
			c.EmitLdloc(num5VarNum); //num5
			c.EmitLdarg(0); //x
			c.EmitLdloc(waterHeightVarNum); //num
			c.EmitDelegate((int num5, int x, int num) => 
			{
				Tile tile2 = Main.tile[x, num];
				tile2.HasTile = true;
				Main.tile[x, num].TileType = (ushort)num5;
				Main.tile[x, num].TileFrameX = 0;
				Main.tile[x, num].TileFrameY = 0;
				tile2.IsHalfBlock = false;
				tile2.Slope = 0;
				Main.tile[x, num].CopyPaintAndCoating(Main.tile[x, num + 1]);
				WorldGen.SquareTileFrame(x, num);
			});
			//return new Point(x, num);
			c.EmitLdarg(0); //x
			c.EmitLdloc(waterHeightVarNum); //num
			c.EmitNewobj(typeof(Point).GetConstructor([typeof(int), typeof(int)])); //new Point()
			c.EmitRet(); //return
			c.MarkLabel(IL_0000); //thanks fox for figuring out a solution for me for the in if bound return :3
		}

		internal static void CheckCattailEdit(ILContext il)
		{
			ILCursor c = new(il);

			int tileTypeVarNum = -1;
			int tileFrameYVarNum = -1;
			int waterHeightVarNum = -1; // Maybe? or maybe im spitballing variable names
			int catTailExistsAlreadyVarNum = -1;
			int cattailGroundVarNum = -1;
			int cattailTileToPlaceYVarNum = -1;

			c.GotoNext(
				i => i.MatchLdarg(1),
				i => i.MatchStloc(out waterHeightVarNum),
				i => i.MatchLdcI4(0),
				i => i.MatchStloc(out catTailExistsAlreadyVarNum),
				i => i.MatchLdloc(waterHeightVarNum),
				i => i.MatchStloc(out cattailGroundVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchStloc(out tileTypeVarNum),
				i => i.MatchLdcI4(-1), //also known as Ldc.i4.m1
				i => i.MatchStloc(out tileFrameYVarNum));
			c.EmitLdloc(tileTypeVarNum); //type
			c.EmitLdloca(tileFrameYVarNum); //ref num5
			c.EmitDelegate((int type, ref int num5) => //injects this delegate just before the switch to set num5 to the TileFrameY
			{ 
				if (type == ModContent.TileType<CreamGrass>() || type == ModContent.TileType<GolfGrassConfected>() || type == ModContent.TileType<Creamsand>())
				{
					num5 = ModContent.TileType<CreamCattails>();
				}
			}); //num5 is usually used for tileframeY of the cattail type (normal, desert, hallow(unused), corruption, crimson, mushroom)
				//but here we use the TileID so that we dont clash with other mods
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdcI4(519),
				i => i.MatchBeq(out _),
				i => i.MatchLdloc(waterHeightVarNum),
				i => i.MatchLdcI4(1),
				i => i.MatchAdd(),
				i => i.MatchStloc(waterHeightVarNum));
			c.EmitLdarg(0); //x
			c.EmitLdloc(cattailGroundVarNum); //num2
			c.EmitLdloc(catTailExistsAlreadyVarNum); //flag
			c.EmitLdloca(waterHeightVarNum); //ref num
			c.EmitLdloca(tileFrameYVarNum); //ref num5
			c.EmitDelegate((int x, int num2, bool flag, ref int num, ref int num5) => //to make injection easier, we insert this after the incrimenting of num,
			{                                                                         //this converts the tile if num5 is the creamcattail ID
				if (Main.tile[x, num2].TileType == ModContent.TileType<CreamCattails>())
				{
					CreamcattailCheck(x, num2, ref num, ref flag);
				}
				if (!flag)
				{
					if (num5 == ModContent.TileType<CreamCattails>())
					{
						for (int k = num; k < num2; k++)
						{
							if (Main.tile[x, k] != null && Main.tile[x, k].HasTile)
							{
								Main.tile[x, k].TileType = (ushort)num5;
								Main.tile[x, k].TileFrameY = 0;
								if (Main.netMode == NetmodeID.Server)
								{
									NetMessage.SendTileSquare(-1, x, num);
								}
							}
						}
						//return; //commented out since returns dont work in IL edits, id have to call a ret instruction here 
					}
				}
			});
			c.GotoNext(
				i => i.MatchBneUn(out _),
				i => i.MatchRet(),
				i => i.MatchLdloc(waterHeightVarNum),
				i => i.MatchStloc(out cattailTileToPlaceYVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdloc(tileFrameYVarNum),
				i => i.MatchConvI2(),
				i => i.MatchStindI2());
			c.EmitLdarg(1); //x
			c.EmitLdloc(cattailTileToPlaceYVarNum); //k
			c.EmitDelegate((int x, int k) => 
			{ //Adds tiletype to make sure we arent placing a CreamCattail instead
				Main.tile[x, k].TileType = TileID.Cattail;
			});
		}

		internal static void CreamcattailCheck(int x, int y, ref int num, ref bool flag)
		{
			int num2 = y;
			while ((!Main.tile[x, num2].HasTile || !Main.tileSolid[Main.tile[x, num2].TileType] || Main.tileSolidTop[Main.tile[x, num2].TileType]) && num2 < Main.maxTilesY - 50)
			{
				if (Main.tile[x, num2].HasTile && Main.tile[x, num2].TileType != ModContent.TileType<CreamCattails>())
				{
					flag = true;
				}
				if (!Main.tile[x, num2].HasTile)
				{
					break;
				}
				num2++;
				if (Main.tile[x, num2] == null)
				{
					return;
				}
			}
			num = num2 - 1;
			while (Main.tile[x, num] != null && Main.tile[x, num].LiquidAmount > 0 && num > 50)
			{
				if ((Main.tile[x, num].HasTile && Main.tile[x, num].TileType != ModContent.TileType<CreamCattails>()) || Main.tile[x, num].LiquidType != 0)
				{
					flag = true;
				}
				num--;
				if (Main.tile[x, num] == null)
				{
					return;
				}
			}
			num++;
			int num3 = num;
			int num4 = 8;//WorldGen.catTailDistance;
			if (num2 - num3 > num4)
			{
				flag = true;
			}
			if (!Main.tile[x, num2].HasTile)
			{
				flag = true;
			}
			num = num2 - 1;
			if (Main.tile[x, num] != null && !Main.tile[x, num].HasTile)
			{
				for (int num6 = num; num6 >= num3; num6--)
				{
					if (Main.tile[x, num6] == null)
					{
						return;
					}
					if (Main.tile[x, num6].HasTile && Main.tile[x, num6].TileType == ModContent.TileType<CreamCattails>())
					{
						num = num6;
						break;
					}
				}
			}
			while (Main.tile[x, num] != null && Main.tile[x, num].HasTile && Main.tile[x, num].TileType == ModContent.TileType<CreamCattails>())
			{
				num--;
			}
			num++;
			if (Main.tile[x, num2 - 1] != null && Main.tile[x, num2 - 1].LiquidAmount < 127 && WorldGen.genRand.NextBool(4))
			{
				flag = true;
			}
			if (Main.tile[x, num] != null && Main.tile[x, num].TileFrameX >= 180 && Main.tile[x, num].LiquidAmount > 127 && WorldGen.genRand.NextBool(4))
			{
				flag = true;
			}
			if (Main.tile[x, num] != null && Main.tile[x, num2 - 1] != null && Main.tile[x, num].TileFrameX > 18)
			{
				if (Main.tile[x, num2 - 1].TileFrameX < 36 || Main.tile[x, num2 - 1].TileFrameX > 72)
				{
					flag = true;
				}
				else if (Main.tile[x, num].TileFrameX < 90)
				{
					flag = true;
				}
				else if (Main.tile[x, num].TileFrameX >= 108 && Main.tile[x, num].TileFrameX <= 162)
				{
					Main.tile[x, num].TileFrameX = 90;
				}
			}
			if (num2 > num + 4 && Main.tile[x, num + 4] != null && Main.tile[x, num + 3] != null && Main.tile[x, num + 4].LiquidAmount == 0 && Main.tile[x, num + 3].TileType == ModContent.TileType<CreamCattails>())
			{
				flag = true;
			}
		}

		internal static bool LilyPadPreventer(On_WorldGen.orig_PlaceLilyPad orig, int x, int j)
		{
			int num = j;
			while (Main.tile[x, num].LiquidAmount > 0 && num > 50)
			{
				num--;
			}
			num++;
			int l;
			for (l = num; (!Main.tile[x, l].HasTile || !Main.tileSolid[Main.tile[x, l].TileType] || Main.tileSolidTop[Main.tile[x, l].TileType]) && l < Main.maxTilesY - 50; l++)
			{
				if (Main.tile[x, l].HasTile && Main.tile[x, l].TileType == ModContent.TileType<CreamCattails>())
				{
					return false;
				}
			}
			return orig.Invoke(x, j);
		}
	}
}
