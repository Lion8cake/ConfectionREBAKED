using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Items.Placeable
{
    public class SherbetTorch : ModItem
    {
		public override void SetStaticDefaults() {
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 100;
			ItemID.Sets.Torches[Type] = true;
			ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.ShimmerTorch;
			ItemID.Sets.SingleUseInGamepad[Type] = true;
		}

		public override void SetDefaults()
        {
			Item.DefaultToTorch(ModContent.TileType<Tiles.SherbetTorch>(), 0, false);
			Item.value = 500;
        }

        public override void HoldItem(Player player)
        {
			if (player.wet)
			{
				return;
			}

			float r = (float)TheConfectionRebirth.SherbR / 255f;
			float g = (float)TheConfectionRebirth.SherbG / 255f;
			float b = (float)TheConfectionRebirth.SherbB / 255f;
			if (Main.rand.NextBool(player.itemAnimation > 0 ? 40 : 80))
            {
                Dust.NewDust(new Vector2(player.itemLocation.X + 16f * player.direction, player.itemLocation.Y - 14f * player.gravDir), 4, 4, ModContent.DustType<SherbetDust>());
            }
            Vector2 position = player.RotatedRelativePoint(new Vector2(player.itemLocation.X + 12f * player.direction + player.velocity.X, player.itemLocation.Y - 14f + player.velocity.Y), true);
            Lighting.AddLight(position, r, g, b);
		}

        public override void PostUpdate(WorldItem item)
        {
            if (!item.wet)
            {
				float r = (float)TheConfectionRebirth.SherbR / 255f;
				float g = (float)TheConfectionRebirth.SherbG / 255f;
				float b = (float)TheConfectionRebirth.SherbB / 255f;
				Lighting.AddLight((int)((item.position.X + item.width / 2) / 16f), (int)((item.position.Y + item.height / 2) / 16f), r, g, b);
            }
		}
    }
}