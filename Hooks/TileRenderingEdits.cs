using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class TileRenderingEdits
	{
		internal static void On_TileDrawing_DrawMultiTileVinesInWind(On_TileDrawing.orig_DrawMultiTileVinesInWind orig, TileDrawing self, Vector2 screenPosition, Vector2 offSet, int topLeftX, int topLeftY, int sizeX, int sizeY)
		{
			if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<Tiles.Furniture.CreamwoodChandelier>())
			{
				sizeX = 3;
				sizeY = 3;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<Tiles.Furniture.CreamwoodLantern>())
			{
				sizeX = 1;
				sizeY = 2;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<Tiles.Furniture.SacchariteChandelier>())
			{
				sizeX = 3;
				sizeY = 3;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<Tiles.Furniture.SacchariteLantern>())
			{
				sizeX = 1;
				sizeY = 2;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<CherryBugBottle>())
			{
				sizeY = 2;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<RoyalCherryBugBottle>())
			{
				sizeY = 2;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<SoulofDelightinaBottle>())
			{
				sizeY = 2;
			}
			else if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<SoulofSpiteinaBottle>())
			{
				sizeY = 2;
			}
			orig.Invoke(self, screenPosition, offSet, topLeftX, topLeftY, sizeX, sizeY);
		}

		internal static void TintTileSparkle(ILContext il)
		{
			ILCursor c = new(il);
			int color_varNum = -1;
			c.GotoNext(MoveType.After, i => i.MatchRet(), i => i.MatchCall<Color>("get_White"), i => i.MatchStloc(out color_varNum));
			c.EmitLdarg(1); //x
			c.EmitLdarg(2); //y
			c.EmitLdarg(3); //tileCache
			c.EmitLdarg(4); //typeCache
			c.EmitLdloca(color_varNum); //ref newColor
			c.EmitDelegate((int i, int j, Tile tileCache, int typeCache, ref Color tileShineColor) =>
			{
				if (typeCache == ModContent.TileType<CreamstoneSaphire>())
				{
					tileShineColor = new Color(0, 0, 255, 255);
				}
				if (typeCache == ModContent.TileType<CreamstoneRuby>())
				{
					tileShineColor = new Color(255, 0, 0, 255);
				}
				if (typeCache == ModContent.TileType<CreamstoneEmerald>())
				{
					tileShineColor = new Color(0, 255, 0, 255);
				}
				if (typeCache == ModContent.TileType<CreamstoneTopaz>())
				{
					tileShineColor = new Color(255, 255, 0, 255);
				}
				if (typeCache == ModContent.TileType<CreamstoneAmethyst>())
				{
					tileShineColor = new Color(255, 0, 255, 255);
				}
				if (typeCache == ModContent.TileType<CreamstoneDiamond>())
				{
					tileShineColor = new Color(255, 255, 255, 255);
				}
				/*if (typeCache == ModContent.TileType<CreamstoneAmber>())
				{
					tileShineColor = new Color(255, 255, 0, 255);
				}*/
			});
		}
	}
}
