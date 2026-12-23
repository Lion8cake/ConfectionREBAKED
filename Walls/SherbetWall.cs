using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Drawing;
using Terraria.Graphics;
using Terraria.ModLoader;
using Terraria.Testing;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Walls
{
    public class SherbetWall : ModWall
    {
		public override void SetStaticDefaults()
		{
			Main.wallHouse[Type] = true;
			DustType = ModContent.DustType<SherbetDust>();
			AddMapEntry(new Color(98, 39, 32));
		}

		public override bool PreDraw(int x, int y, SpriteBatch spriteBatch)
		{
			float gfxQuality = Main.gfxQuality;
			int num = (int)(120f * (1f - gfxQuality) + 40f * gfxQuality);
			if (DebugOptions.devLightTilesCheat)
				num = 1000;
			int num2 = (int)(num * 0.4f);
			int num3 = (int)(num * 0.35f);
			int num4 = (int)(num * 0.3f);
			int[] wallBlend = Main.wallBlend;
			TileDrawing.GetScreenDrawArea(true, out var drawOffSet, out var firstTileX, out var lastTileX, out var firstTileY, out var lastTileY);
			Vector2 screenPosition = Main.screenPosition;
			VertexColors vertices = default;
			Rectangle sourceRectangle = new(0, 0, 32, 32);
			Tile tile = Main.tile[x, y];
			Color color = Lighting.GetColor(x, y);
			Tilemap _tileArray = Main.instance.WallsRenderer.GetTileArray();
			if (tile.IsWallFullbright)
			{
				color = Color.White;
			}
			if (TileDrawingBase.DrawOwnBlacks)
			{
				if (color.R == 0 && color.G == 0 && color.B == 0)
				{
					Main.instance.WallsRenderer.GetDrawBlackHelper().DrawBlack(x, y);
					return false;
				}
			}
			else if (color.R == 0 && color.G == 0 && color.B == 0 && y < Main.UnderworldLayer)
			{
				return false;
			}
			Main.instance.LoadWall(tile.WallType);
			Texture2D wallDrawTexture = Main.instance.WallsRenderer.GetWallDrawTexture(tile);
			Main.tileBatch.SetLayer(((tile.HasTile ? 1u : 0u) << 21) | (uint)(tile.WallColor << 16) | tile.WallType, 0);
			sourceRectangle.X = tile.WallFrameX;
			sourceRectangle.Y = tile.WallFrameY + Main.wallFrame[tile.WallType] * 180;
			if (Lighting.NotRetro && !Main.wallLight[tile.WallType] && !WorldGen.SolidTile(tile))
			{
				vertices.TopRightColor = (vertices.TopLeftColor = (vertices.BottomRightColor = (vertices.BottomLeftColor = new Color((int)(byte)TheConfectionRebirth.SherbR, (int)(byte)TheConfectionRebirth.SherbG, (int)(byte)TheConfectionRebirth.SherbB))));

				Main.tileBatch.Draw(wallDrawTexture, new Vector2((float)(x * 16 - (int)screenPosition.X - 8), (float)(y * 16 - (int)screenPosition.Y - 8)) + drawOffSet, sourceRectangle, vertices, Vector2.Zero, 1f, (SpriteEffects)0);
			}
			else
			{
				Color color2 = color;
				Main.tileBatch.Draw(wallDrawTexture, new Vector2((float)(x * 16 - (int)screenPosition.X - 8), (float)(y * 16 - (int)screenPosition.Y - 8)) + drawOffSet, sourceRectangle, color2, Vector2.Zero, 1f, (SpriteEffects)0);
			}
			if (color.R > num2 || color.G > num3 || color.B > num4)
			{
				bool num7 = _tileArray[x - 1, y].WallType > 0 && wallBlend[_tileArray[x - 1, y].WallType] != wallBlend[tile.WallType];
				bool flag = _tileArray[x + 1, y].WallType > 0 && wallBlend[_tileArray[x + 1, y].WallType] != wallBlend[tile.WallType];
				bool flag2 = _tileArray[x, y - 1].WallType > 0 && wallBlend[_tileArray[x, y - 1].WallType] != wallBlend[tile.WallType];
				bool flag3 = _tileArray[x, y + 1].WallType > 0 && wallBlend[_tileArray[x, y + 1].WallType] != wallBlend[tile.WallType];
				if (num7)
				{
					WallDrawing.DrawOutline(TextureAssets.WallOutline.Value, new Vector2((float)(x * 16 - (int)screenPosition.X), (float)(y * 16 - (int)screenPosition.Y)) + drawOffSet, new Rectangle(0, 0, 2, 16), color);
				}
				if (flag)
				{
					WallDrawing.DrawOutline(TextureAssets.WallOutline.Value, new Vector2((float)(x * 16 - (int)screenPosition.X + 14), (float)(y * 16 - (int)screenPosition.Y)) + drawOffSet, new Rectangle(14, 0, 2, 16), color);
				}
				if (flag2)
				{
					WallDrawing.DrawOutline(TextureAssets.WallOutline.Value, new Vector2((float)(x * 16 - (int)screenPosition.X), (float)(y * 16 - (int)screenPosition.Y)) + drawOffSet, new Rectangle(0, 0, 16, 2), color);
				}
				if (flag3)
				{
					WallDrawing.DrawOutline(TextureAssets.WallOutline.Value, new Vector2((float)(x * 16 - (int)screenPosition.X), (float)(y * 16 - (int)screenPosition.Y + 14)) + drawOffSet, new Rectangle(0, 14, 16, 2), color);
				}
			}
			return false;
		}
	}
}