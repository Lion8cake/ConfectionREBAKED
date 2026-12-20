using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria;
using Microsoft.Xna.Framework;

namespace TheConfectionRebirth.Items.Placeable
{
    public class SherbetWall : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 400;
		}

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableWall(ModContent.WallType<Walls.SherbetWall>());
			Item.rare = ItemRarityID.Blue;
		}

		public override Color? GetAlpha(Color lightColor)
		{
			return new Color((byte)TheConfectionRebirth.SherbR, (byte)TheConfectionRebirth.SherbG, (byte)TheConfectionRebirth.SherbB, byte.MaxValue);
		}
	}
}