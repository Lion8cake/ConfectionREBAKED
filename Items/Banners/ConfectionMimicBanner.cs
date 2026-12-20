using Terraria;
using Terraria.Enums;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Items.Banners
{
    public class ConfectionMimicBanner : ModItem
    {
        public override void SetStaticDefaults()
        {
			Item.ResearchUnlockCount = 1;
			ItemID.Sets.KillsToBanner[Type] = 25;
		}

		public override void SetDefaults()
		{
			Item.DefaultToPlaceableTile(ModContent.TileType<ConfectionBanners>(), (int)ConfectionBanners.StyleID.ConfectionMimic);
			Item.SetShopValues(ItemRarityColor.Blue1, Item.buyPrice(silver: 10));
		}
	}
}