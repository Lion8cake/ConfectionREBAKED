using System;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Biomes
{
    public class ConfectionBiomeTileCount : ModSystem
    {
        public int confectionBlockCount;

		public static int ConfectionTileMax = 600;

        public int snowpylonConfectionCount;
		public int desertpylonConfectionCount;

		public override void TileCountsAvailable(ReadOnlySpan<int> tileCounts)
        {
			snowpylonConfectionCount = tileCounts[ModContent.TileType<CreamBlock>()]
				+ tileCounts[ModContent.TileType<OrangeIce>()];

			desertpylonConfectionCount = tileCounts[ModContent.TileType<Creamsand>()]
				+ tileCounts[ModContent.TileType<Creamsandstone>()]
				+ tileCounts[ModContent.TileType<HardenedCreamsand>()];

			int currConfectionBlockCount = tileCounts[ModContent.TileType<CookieBlock>()]
                + tileCounts[ModContent.TileType<Creamstone>()]
                + tileCounts[ModContent.TileType<CreamGrass>()]
                + tileCounts[ModContent.TileType<CreamBlock>()]
                + tileCounts[ModContent.TileType<OrangeIce>()]
                + tileCounts[ModContent.TileType<Creamsand>()]
                + tileCounts[ModContent.TileType<HardenedCreamsand>()]
                + tileCounts[ModContent.TileType<Creamsandstone>()];

			confectionBlockCount = currConfectionBlockCount;
			confectionBlockCount -= Main.SceneMetrics.EvilTileCount;
			confectionBlockCount -= Main.SceneMetrics.BloodTileCount;
			if (confectionBlockCount < 0)
				confectionBlockCount = 0;

			Main.SceneMetrics.EvilTileCount -= currConfectionBlockCount;
			if (Main.SceneMetrics.EvilTileCount < 0)
				Main.SceneMetrics.EvilTileCount = 0;
			Main.SceneMetrics.BloodTileCount -= currConfectionBlockCount;
			if (Main.SceneMetrics.BloodTileCount < 0)
				Main.SceneMetrics.BloodTileCount = 0;

			Main.SceneMetrics.SnowTileCount += tileCounts[ModContent.TileType<CreamBlock>()]
				+ tileCounts[ModContent.TileType<OrangeIce>()];

			Main.SceneMetrics.SandTileCount += tileCounts[ModContent.TileType<Creamsand>()]
				+ tileCounts[ModContent.TileType<HardenedCreamsand>()]
				+ tileCounts[ModContent.TileType<Creamsandstone>()];
		}
    }
}
