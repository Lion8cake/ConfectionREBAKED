using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Items;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Weapons
{
	public class SacchariteLash : ModItem
	{
		public override void SetStaticDefaults() 
		{
			Item.ResearchUnlockCount = 1;
			ItemID.Sets.UniqueTagEffects[Type] = new WhipTagEffect() { TagDamage = 10 };
		}

		public override void SetDefaults() 
		{
			Item.DefaultToWhip(ModContent.ProjectileType<Projectiles.SacchariteLash>(), 58, 2, 4);

			Item.shootSpeed = 4;
			Item.SetShopValues(ItemRarityColor.Pink5, Item.sellPrice(0, 4, 60));
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			float swingDirection = 0.6f + (0.4f * Main.rand.NextFloat());
			if (Main.rand.NextBool(3))
			{
				swingDirection *= -2.5f;
			}
			Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, swingDirection);
			return false;
		}
	}
}
