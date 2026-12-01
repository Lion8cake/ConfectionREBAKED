using Microsoft.Xna.Framework;
using Newtonsoft.Json.Linq;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Projectiles;
using static System.Net.Mime.MediaTypeNames;

namespace TheConfectionRebirth.Items.Weapons
{
	public class Candlelighter : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 1;
		}

		public override void SetDefaults()
		{
			Item.consumeAmmoOnFirstShotOnly = true;
			Item.useStyle = ItemUseStyleID.Shoot;
			Item.autoReuse = true;
			Item.useAnimation = 25; // normally 30 for the flamethrower
			Item.useTime = 4; // normally 6
			Item.width = 50;
			Item.height = 18;
			Item.shoot = ModContent.ProjectileType<CandleFlames>();
			Item.useAmmo = AmmoID.Gel;
			Item.UseSound = SoundID.Item34;
			Item.damage = 23; // Normally 35
			Item.knockBack = 2; // Normally 0.3f
			Item.shootSpeed = 9f; // Normally 7f
			Item.noMelee = true;
			Item.value = 500000;
			Item.rare = ItemRarityID.Pink;
			Item.DamageType = DamageClass.Ranged;
		}

		public override bool CanUseItem(Player player)
		{
			return !player.wet;
		}

		public override bool CanConsumeAmmo(Item ammo, Player player)
		{
			return player.itemAnimation >= player.itemAnimationMax - 4;
		}

		public override void ModifyShootStats(Player player, ref Vector2 position, ref Vector2 velocity, ref int type, ref int damage, ref float knockback)
		{
			Vector2 muzzleOffset = Vector2.Normalize(new Vector2(velocity.X, velocity.Y)) * 54f;
			if (Collision.CanHit(position, 6, 6, position + muzzleOffset, 6, 6))
			{
				position += muzzleOffset;
			}
		}

        public override Vector2? HoldoutOffset()
		{
			return new Vector2(0, -2);
		}
	}
}
