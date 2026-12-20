using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Items.Placeable
{
	public class CreamBeans : ModItem
	{
		public override void SetStaticDefaults()
		{
			ItemID.Sets.GrassSeeds[Type] = true;
			ItemID.Sets.GrassSeedDirtTiles[Type] = [TileID.Dirt, ModContent.TileType<Tiles.CookieBlock>()];
			ItemID.Sets.DisableAutomaticPlaceableDrop[Type] = true;

			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<CreamGrass>());
			Item.value = 500;
		}
	}
}
