using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles.Trees;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionTreeEdits
	{
		internal static Rectangle? HookVisualDisplacement(On_WorldGen.orig_GetTileVisualHitbox orig, int x, int y)
		{
			Rectangle? rect = orig.Invoke(x, y);
			Rectangle value;
			if (rect != null)
			{
				value = (Rectangle)rect;
			}
			else
			{
				return null;
			}
			Tile tile = Main.tile[x, y];
			if (!tile.HasUnactuatedTile)
			{
				return null;
			}
			if (tile.TileType == ModContent.TileType<CreamPalmTree>())
			{
				value.X += tile.TileFrameY;
			}
			return value;
		}
	}
}
