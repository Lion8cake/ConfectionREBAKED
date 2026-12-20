using Terraria.ID;
using Terraria.ModLoader;
using Terraria;

namespace TheConfectionRebirth.Items.Placeable
{
	public class Saccharite : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 25;
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.SacchariteBlock>());
			Item.rare = ItemRarityID.Blue;
			Item.value = Item.sellPrice(silver: 8);
		}
	}
}
