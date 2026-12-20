using Terraria.ID;
using TheConfectionRebirth.Tiles;
using Terraria.ModLoader;
using Terraria.GameContent.Creative;
using Terraria;

namespace TheConfectionRebirth.Items.Placeable
{
	public class AmethystCreamstoneBlock : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 100;
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<CreamstoneAmethyst>());
			Item.SetShopValues(ItemRarityID.White, Item.sellPrice(0, 0, 1));
		}
	}
}
