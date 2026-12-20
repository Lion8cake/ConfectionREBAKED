using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class CreamgrassWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableWall(ModContent.WallType<Walls.CreamGrassWallArtificial>());
			Item.value = Item.sellPrice(copper: 50);
		}
    }
}