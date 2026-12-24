using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Tiles
{
	[LegacyName("CreamGrassMowed")]
	public class GolfGrassConfected : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileBrick[Type] = true;
			Main.tileSolid[Type] = true;
			Main.tileBlockLight[Type] = true;			

			TileID.Sets.Conversion.MergesWithDirtInASpecialWay[Type] = true;
			TileID.Sets.Conversion.Grass[Type] = true;
			TileID.Sets.Conversion.GolfGrass[Type] = true;
			TileID.Sets.AllBlocksWithSmoothBordersToResolveHalfBlockIssue[Type] = true;
			TileID.Sets.CanBeDugByShovel[Type] = true;
			TileID.Sets.ResetsHalfBrickPlacementAttempt[Type] = true;
			TileID.Sets.ChecksForMerge[Type] = true;
			TileID.Sets.SpreadOverground[Type] = true;
			TileID.Sets.Grass[Type] = true;
			ConfectionIDs.Sets.Confection[Type] = true;
			ConfectionIDs.Sets.ConfectionBiomeSight[Type] = true;
			ConfectionIDs.Sets.IsNaturalConfectionTile[Type] = true;
			ConfectionIDs.Sets.IsConfectionPercentTile[Type] = true;

			Main.tileMerge[Type][ModContent.TileType<Creamstone>()] = true;
			Main.tileMerge[Type][ModContent.TileType<CookieBlock>()] = true;

			AddMapEntry(new Color(235, 207, 150));
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.CookieBlock>());
			DustType = ModContent.DustType<CreamGrassDust>();
		}

		public override void OverridePlacementTile(int i, int j, Item item, ref int tileToCreate, ref int previewPlaceStyle, ref int? forcedRandom, ref bool? overrideCanPlace)
		{
			Tile tile = Main.tile[i, j];
			if (tile.HasTile)
			{
				if (tile.TileType == TileID.Dirt)
				{
					tileToCreate = Type;
				}
				if (tile.TileType == ModContent.TileType<CookieBlock>())
				{
					tileToCreate = Type;
				}
			}
			return;
		}

		public override void FlowerBootsPlaceFlowers(int i, int j)
		{
			int X = i;
			int Y = j - 1;
			Tile tile = Main.tile[X, Y];
			int[] ShortgrassArray = new int[] { 6, 7, 10, 15, 16, 17 };
			//if (Main.rand.Next(2) == 0) {
			tile.HasTile = true;
			tile.TileType = (ushort)ModContent.TileType<CreamGrass_Foliage>();
			tile.TileFrameX = (short)(18 * ShortgrassArray[Main.rand.Next(6)]);
			tile.CopyPaintAndCoating(Main.tile[X, Y + 1]);
			while (tile.TileFrameX == 90)
			{
				tile.TileFrameX = (short)(18 * Main.rand.Next(4, 7));
			}
			/*}
			else {
				tile.active(active: true);
				tile.type = 113;
				tile.frameX = (short)(18 * Main.rand.Next(2, 8));
				tile.CopyPaintAndCoating(Main.tile[X, Y + 1]);
				while (tile.frameX == 90) {
					tile.frameX = (short)(18 * Main.rand.Next(2, 8));
				}
			}*/
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				NetMessage.SendTileSquare(-1, X, Y);
			}
		}

		public override void KillTile(int i, int j, ref bool fail, ref bool effectOnly, ref bool noItem) {
			if (fail) {
				Main.tile[i, j].TileType = (ushort)ModContent.TileType<CookieBlock>();
			}
		}

		public override void RandomUpdate(int i, int j, bool underground) {
			if (!underground) {
				if (Main.tile[i, j].HasUnactuatedTile) {
					int num = i - 1;
					int num11 = i + 2;
					int num22 = j - 1;
					int num33 = j + 2;
					CreamGrass.CreamGrassGrowth(i, j, num, num11, num22, num33);
				}
			}
		}
	}
}
