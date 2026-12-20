using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;

namespace TheConfectionRebirth.Items.Placeable
{
    public class EmeraldCreamstoneWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
        }

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableWall(ModContent.WallType<Walls.CreamstoneEmeraldWallSafe>());
		}
    }
}