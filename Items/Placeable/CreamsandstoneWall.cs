using Terraria;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class CreamsandstoneWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableWall(ModContent.WallType<Walls.CreamsandstoneWallSafe>());
		}
    }
}