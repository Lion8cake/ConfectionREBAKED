using Terraria.ID;
using Terraria.ModLoader;
using Terraria;

namespace TheConfectionRebirth.ModSupport.BiomeLava.Items
{
	public class ConfectionLavaFountain : ModItem
	{
		public override bool IsLoadingEnabled(Mod mod)
		{
			return ConfectionModCalling.BiomeLava != null;
		}

		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.ConfectionLavaFountain>());
			Item.value = Item.buyPrice(0, 4);
			Item.rare = ItemRarityID.Orange;
		}
	}
}
