using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Tiles.Furniture
{
    public class SacchariteCandelabra : ModTile
    {
        public override void SetStaticDefaults()
        {
			Main.tileLighted[Type] = true;
			Main.tileFrameImportant[Type] = true;
			Main.tileNoAttach[Type] = true;
			TileID.Sets.Wiring.IsAMechanism[Type] = true;
			TileID.Sets.Wiring.IgnoreWhenValidatingTraps[Type] = true;
			TileObjectData.newTile.CopyFrom(TileObjectData.Style2x2);
			TileObjectData.newTile.StyleHorizontal = true;
			TileObjectData.newTile.StyleWrapLimit = 36;
			TileObjectData.newTile.CoordinateHeights = [16, 18];
			TileObjectData.newTile.LavaDeath = true;
			TileObjectData.addTile(Type);
			TileID.Sets.RoomNeeds.CountsAsTorch[Type] = true;
			TileID.Sets.DisableSmartCursor[Type] = true;
			DustType = ModContent.DustType<SacchariteDust>();
            AdjTiles = [TileID.Candelabras];
            AddMapEntry(new Color(32, 174, 221), CreateMapEntryName());
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.Furniture.SacchariteCandelabra>());
		}

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b)
        {
            Tile tile = Main.tile[i, j];
            if (tile.TileFrameX == 0)
            {
				r = 2.1f;
				g = 1.96f;
				b = 1.45f;
			}
        }

		public override void HitWire(int i, int j)
		{
			int x = i - Main.tile[i, j].TileFrameX / 18 % 2;
			int y = j - Main.tile[i, j].TileFrameY / 18 % 2;
			for (int l = x; l < x + 2; l++)
			{
				for (int m = y; m < y + 2; m++)
				{
					if (Main.tile[l, m].HasTile && Main.tile[l, m].TileType == Type)
					{
						if (Main.tile[l, m].TileFrameX < 36)
						{
							Main.tile[l, m].TileFrameX += 36;
						}
						else
						{
							Main.tile[l, m].TileFrameX -= 36;
						}
					}
				}
			}
			if (Wiring.running)
			{
				Wiring.SkipWire(x, y);
				Wiring.SkipWire(x, y + 1);
				Wiring.SkipWire(x + 1, y);
				Wiring.SkipWire(x + 1, y + 1);
			}
			NetMessage.SendTileSquare(-1, x, y, 2);
			NetMessage.SendTileSquare(-1, x, y + 1, 2);
			NetMessage.SendTileSquare(-1, x + 1, y, 2);
			NetMessage.SendTileSquare(-1, x + 1, y + 1, 2);
		}
	}
}