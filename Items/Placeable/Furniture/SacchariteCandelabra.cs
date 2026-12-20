using Terraria.GameContent.Creative;
using Terraria.ModLoader;
using Terraria.ID;

namespace TheConfectionRebirth.Items.Placeable.Furniture
{
    public class SacchariteCandelabra : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Furniture.SacchariteCandelabra>());
			Item.value = Terraria.Item.sellPrice(silver: 3);
        }
    }
}
