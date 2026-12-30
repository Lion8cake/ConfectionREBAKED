using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class CreamLilyPadEdits
	{
		internal static void LilyPadDrawing(On_Main.orig_DrawTileInWater orig, Vector2 drawOffset, int x, int y)
		{
			orig.Invoke(drawOffset, x, y);
			if (Main.tile[x, y] != null && Main.tile[x, y].HasTile && Main.tile[x, y].TileType == ModContent.TileType<CreamLilyPads>())
			{
				Main.instance.LoadTiles(Main.tile[x, y].TileType);
				Tile tile = Main.tile[x, y];
				int num = tile.LiquidAmount / 16;
				num -= 3;
				if (WorldGen.SolidTile(x, y - 1) && num > 8)
				{
					num = 8;
				}
				Rectangle value = new((int)tile.TileFrameX, (int)tile.TileFrameY, 16, 16);
				Main.spriteBatch.Draw(TextureAssets.Tile[tile.TileType].Value, new Vector2((float)(x * 16), (float)(y * 16 - num)) + drawOffset, (Rectangle?)value, Lighting.GetColor(x, y), 0f, default(Vector2), 1f, (SpriteEffects)0, 0f);
			}
		}

		internal static void LilyPadCheck(On_Liquid.orig_DelWater orig, int l)
		{
			orig.Invoke(l);
			int num = Main.liquid[l].x;
			int num2 = Main.liquid[l].y;
			Tile tile4 = Main.tile[num, num2];
			if (!Main.tileAlch[tile4.TileType] && tile4.TileType == ModContent.TileType<CreamLilyPads>())
			{
				if (Liquid.quickFall)
				{
					WorldGen.CheckLilyPad(num, num2);
				}
				else if (Main.tile[num, num2 + 1].LiquidAmount < byte.MaxValue || Main.tile[num, num2 - 1].LiquidAmount > 0)
				{
					WorldGen.SquareTileFrame(num, num2);
				}
				else
				{
					WorldGen.CheckLilyPad(num, num2);
				}
			}
		}

		internal static void LilyPadDrawingPreventer(On_TileDrawing.orig_DrawSingleTile orig, TileDrawing self, Vector2 screenPosition, Vector2 screenOffset, int tileX, int tileY)
		{
			TileDrawInfo tileDrawInfo = new TileDrawInfo();
			tileDrawInfo.tileCache = Main.tile[tileX, tileY]; //Doesnt quite work yet, probably something to do with lilypads being drawn elsewhere (not inside of TileDrawing), probs use vs to look for any instance of LilyPad or 518
			tileDrawInfo.typeCache = tileDrawInfo.tileCache.TileType; // What? - Lion 2026
			tileDrawInfo.tileFrameX = tileDrawInfo.tileCache.TileFrameX;
			tileDrawInfo.tileFrameY = tileDrawInfo.tileCache.TileFrameY;
			tileDrawInfo.tileLight = Lighting.GetColor(tileX, tileY);
			if (tileDrawInfo.tileCache.LiquidAmount > 0 && tileDrawInfo.tileCache.TileType == ModContent.TileType<CreamLilyPads>())
			{
				return;
			}
			orig.Invoke(self, screenPosition, screenOffset, tileX, tileY);
		}

		internal static void PlaceLilyPadEdit(ILContext il)
		{
			ILCursor c = new(il);
			int xRangeVarNum = -1;
			int nearbyLilypadsVarNum = -1;
			int waterHeightVarNum = -1;
			int tileTypeVarNum = -1;
			int tileFrameYVarNum = -1; // We reuse this variable to set our tile type

			c.GotoNext(
				i => i.MatchLdarg(1),
				i => i.MatchStloc(out waterHeightVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdcI4(5),
				i => i.MatchStloc(out xRangeVarNum),
				i => i.MatchLdcI4(0),
				i => i.MatchStloc(out nearbyLilypadsVarNum));
			c.EmitLdarg(0); //x
			c.EmitLdloc(xRangeVarNum); //num2
			c.EmitLdloc(waterHeightVarNum); //num
			c.EmitLdloca(nearbyLilypadsVarNum); //ref num3
			c.EmitDelegate((int x, int num2, int num, ref int num3) =>
			{
				for (int i = x - num2; i <= x + num2; i++)
				{
					for (int k = num - num2; k <= num + num2; k++)
					{
						if (Main.tile[i, k].HasTile && Main.tile[i, k].TileType == ModContent.TileType<CreamLilyPads>())
						{
							num3++;
						}
					}
				}
			});
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdindU2(),
				i => i.MatchStloc(out tileTypeVarNum),
				i => i.MatchLdcI4(-1),
				i => i.MatchStloc(out tileFrameYVarNum));
			c.EmitLdloc(tileTypeVarNum); //type
			c.EmitLdloca(tileFrameYVarNum); //ref num5
			c.EmitDelegate((int type, ref int num5) =>
			{
				if (type == ModContent.TileType<CreamGrass>() || type == ModContent.TileType<GolfGrassConfected>() || type == ModContent.TileType<Creamsand>())
				{
					num5 = ModContent.TileType<CreamLilyPads>();
				}
			});
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdloca(out _),
				i => i.MatchCall<Tile>("get_frameY"),
				i => i.MatchLdloc(tileFrameYVarNum),
				i => i.MatchConvI2(),
				i => i.MatchStindI2());
			c.EmitLdarg(0); //x
			c.EmitLdloc(waterHeightVarNum); //num
			c.EmitLdloc(tileFrameYVarNum); //num5
			c.EmitDelegate((int x, int num, int num5) =>
			{
				if (num5 == ModContent.TileType<CreamLilyPads>())
				{
					Main.tile[x, num].TileType = (ushort)num5;
					Main.tile[x, num].TileFrameY = 0;
				}
			});
		}

		internal static void CheckLilyPadEdit(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_0000 = c.DefineLabel();

			int tileTypeVarNum = -1;
			int frameYVarNum = -1;
			int tileVarNum = -1;

			c.GotoNext(
				i => i.MatchCall<Tilemap>("get_Item"),
				i => i.MatchStloc(out tileVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchStloc(out tileTypeVarNum),
				i => i.MatchLdcI4(-1), //also known as Ldc.i4.m1
				i => i.MatchStloc(out frameYVarNum));
			c.EmitLdloc(tileTypeVarNum); //type
			c.EmitLdloca(frameYVarNum); //ref num2
			c.EmitLdarg(0); //x
			c.EmitLdarg(1); //y
			c.EmitLdloca(tileVarNum); //ref tile
			c.EmitDelegate((int type, ref int num2, int x, int y, ref Tile tile) => //we inject this to change the num2 to our tile when under a certain tile type (we use the TileID for creamlilypads as num2 for the same reasons as CheckCattail())
			{ 
				if (type == ModContent.TileType<CreamGrass>() || type == ModContent.TileType<Creamsand>())
				{
					num2 = -1;
					int num3 = ModContent.TileType<CreamLilyPads>();
					tile = Main.tile[x, y];
					if (num3 != tile.TileType)
					{
						tile.TileType = (ushort)num3;
						tile.TileFrameY = 0;
						if (Main.netMode == 2)
						{
							NetMessage.SendTileSquare(-1, x, y);
						}
					}
					tile = Main.tile[x, y - 1];
					if (tile.LiquidType > LiquidID.Water)
					{
						if (!tile.HasTile)
						{
							tile.HasTile = true;
							tile.TileType = (ushort)ModContent.TileType<CreamLilyPads>();
							ref short frameX = ref tile.TileFrameX;
							tile = Main.tile[x, y];
							frameX = tile.TileFrameX;
							tile = Main.tile[x, y - 1];
							ref short frameY = ref tile.TileFrameY;
							tile = Main.tile[x, y];
							frameY = tile.TileFrameY;
							tile = Main.tile[x, y - 1];
							tile.IsHalfBlock = false;
							tile.Slope = 0;
							tile = Main.tile[x, y];
							tile.HasTile = false;
							tile.TileType = 0;
							WorldGen.SquareTileFrame(x, y - 1, resetFrame: false);
							if (Main.netMode == 2)
							{
								NetMessage.SendTileSquare(-1, x, y - 1, 1, 2);
							}
							return;
						}
					}
					tile = Main.tile[x, y];
					if (tile.LiquidAmount != 0)
					{
						return;
					}
					Tile tileSafely = Framing.GetTileSafely(x, y + 1);
					if (!tileSafely.HasTile)
					{
						tile = Main.tile[x, y + 1];
						tile.HasTile = true;
						tile.TileType = (ushort)ModContent.TileType<CreamLilyPads>();
						ref short frameX2 = ref tile.TileFrameX;
						tile = Main.tile[x, y];
						frameX2 = tile.TileFrameX;
						tile = Main.tile[x, y + 1];
						ref short frameY2 = ref tile.TileFrameY;
						tile = Main.tile[x, y];
						frameY2 = tile.TileFrameY;
						tile = Main.tile[x, y + 1];
						tile.IsHalfBlock = false;
						tile.Slope = 0;
						tile = Main.tile[x, y];
						tile.HasTile = false;
						tile = Main.tile[x, y];
						tile.TileType = 0;
						WorldGen.SquareTileFrame(x, y + 1, resetFrame: false);
						if (Main.netMode == NetmodeID.Server)
						{
							NetMessage.SendTileSquare(-1, x, y, 1, 2);
						}
					}
					else if (tileSafely.HasTile && !TileID.Sets.Platforms[tileSafely.TileType] && (!Main.tileSolid[tileSafely.TileType] || Main.tileSolidTop[tileSafely.TileType]))
					{
						WorldGen.KillTile(x, y);
						if (Main.netMode == NetmodeID.Server)
						{
							NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y);
						}
					}
				}
			});
			c.EmitLdloc(tileTypeVarNum); //type
			c.EmitDelegate((int type) => 
			{
				return type == ModContent.TileType<CreamGrass>() || type == ModContent.TileType<Creamsand>() || type == ModContent.TileType<GolfGrassConfected>();
			});
			c.EmitBrfalse(IL_0000);
			c.EmitRet(); //return
			c.MarkLabel(IL_0000);

			c.GotoNext(
				MoveType.After,
				i => i.MatchLdloca(tileVarNum),
				i => i.MatchCall<Tile>("get_frameY"),
				i => i.MatchLdloc(frameYVarNum),
				i => i.MatchConvI2(),
				i => i.MatchStindI2());
			c.EmitLdloca(tileVarNum); //ref Tile
			c.EmitDelegate((ref Tile tile) => //set the TileType to lilyPad since so the conversion between our and their tiles dont result in unintended consiquences
			{
				tile.TileType = TileID.LilyPad;
			});
		}
	}
}
