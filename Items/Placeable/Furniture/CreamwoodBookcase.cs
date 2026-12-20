using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable.Furniture
{
    public class CreamwoodBookcase : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.CreamwoodBookcase>());
			Item.value = Terraria.Item.sellPrice(copper: 60);
        }
    }
}