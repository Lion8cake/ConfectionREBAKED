using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class PottedConfectionBamboo : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.PottedConfectionBamboo>());
			Item.value = Item.buyPrice(gold: 3);
            Item.rare = ItemRarityID.Blue;
		}
    }
}