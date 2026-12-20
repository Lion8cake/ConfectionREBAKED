using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Items.Placeable
{
    //TODO: determine if its time to go...
    public class HeavensForge : ModItem
    {
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults()
        {
			Item.DefaultToPlaceableTile(ModContent.TileType<HeavensForgeTile>());
			Item.rare = ItemRarityID.LightRed;
            Item.value = 150;
		}
    }
}