using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class OasisPlantsEdit
	{
		internal static void PlantOasisPlantEdit(On_WorldGen.orig_PlaceOasisPlant orig, int X, int Y, ushort type)
		{
			if (type == TileID.OasisPlants)
			{
				if (Main.tile[X, Y + 1].TileType == ModContent.TileType<Creamsand>())
				{
					type = (ushort)ModContent.TileType<CreamOasisPlants>();
				}
			}
			orig.Invoke(X, Y, type);
		}

		internal static void MultiTileGrassDetour(On_TileDrawing.orig_DrawMultiTileGrassInWind orig, TileDrawing self, Vector2 screenPosition, Vector2 offSet, int topLeftX, int topLeftY, int sizeX, int sizeY)
		{
			if (Main.tile[topLeftX, topLeftY].TileType == ModContent.TileType<CreamOasisPlants>())
			{
				sizeX = 3;
				sizeY = 2;
			}
			orig.Invoke(self, screenPosition, offSet, topLeftX, topLeftY, sizeX, sizeY);
		}
	}
}
