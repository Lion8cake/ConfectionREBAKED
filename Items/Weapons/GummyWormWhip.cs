using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.Enums;
using Terraria.GameContent.Items;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Weapons
{
	public class GummyWormWhip : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
			ItemID.Sets.UniqueTagEffects[Type] = new WhipTagEffect() { TagDamage = 7 }; // TODO: when reworking, make sure the tag damage is altered to fit with whatever its reworked to
		}

		public override void SetDefaults() 
		{
			Item.DefaultToWhip(ModContent.ProjectileType<Projectiles.GummyWormWhip>(), 48, 2, 4);

			Item.shootSpeed = 4;
			Item.SetShopValues(ItemRarityColor.Pink5, Item.sellPrice(0, 2));
		}

		public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
		{
			player.GetModPlayer<ConfectionPlayer>().gummyWormWhipCounter++;
			if (player.GetModPlayer<ConfectionPlayer>().gummyWormWhipCounter > 4)
			{
				player.GetModPlayer<ConfectionPlayer>().gummyWormWhipCounter = 0;
			}

			float swingDirection = 0.6f + (0.4f * Main.rand.NextFloat());
			if (Main.rand.NextBool(3))
			{
				swingDirection *= -2.5f;
			}
			int projID = Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, swingDirection);
			Projectile projectile = Main.projectile[projID];
			projectile.frame = player.GetModPlayer<ConfectionPlayer>().gummyWormWhipCounter;
			return false;
		}
	}
}
