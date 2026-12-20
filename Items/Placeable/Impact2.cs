using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class Impact2 : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
			ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.Impact;
            ItemID.Sets.ShimmerTransformToItem[ItemID.Impact] = Type;
		}

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.Impact2>());
			Item.value = 5000;
		}
    }
}