using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Items;
using TheConfectionRebirth.Projectiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class ShimmerEdits
	{
		internal static bool CosmicCookieCanBeReflect(On_Projectile.orig_CanBeReflected orig, Projectile self)
		{
			if (self.active && self.friendly && !self.hostile && self.damage > 0)
			{
				if (self.type == ModContent.ProjectileType<CosmicCookie>())
				{
					return true;
				}
			}
			return orig.Invoke(self);
		}

		internal static void CosmicCookieReflection(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel lable = c.DefineLabel();
			c.GotoNext(MoveType.After, i => i.MatchLdarg0(), i => i.MatchLdfld<Projectile>("type"), i => i.MatchLdcI4(955), i => i.MatchBeq(out lable));
			c.EmitLdarg0();
			c.EmitLdfld(typeof(Projectile).GetField("type"));
			c.EmitDelegate((int type) =>
			{
				return type == ModContent.ProjectileType<CosmicCookie>();
			});
			c.EmitBrtrue(lable);
		}

		internal static void OnShimmer(On_Projectile.orig_Shimmer orig, Projectile self)
		{
			Projectile Projectile = self;
			if ((Projectile.type == ModContent.ProjectileType<Projectiles.CreamofKickin>()) && (Projectile.ai[0] == 2f || Projectile.ai[0] == 4f))
			{
				return;
			}
			if (Projectile.type == ModContent.ProjectileType<Projectiles.CreamofKickin>())
			{
				if (Projectile.velocity.Y > 0f)
				{
					Projectile.velocity.Y *= -1f;
					Projectile.netUpdate = true;
				}
				Projectile.velocity.Y -= 0.4f;
				if (Projectile.velocity.Y < -8f)
				{
					Projectile.velocity.Y = -8f;
				}
			}
			orig.Invoke(self);
		}

		internal static bool CanLSShimmer(On_Item.orig_CanShimmer orig, Item self)
		{
			if (self.type == ModContent.ItemType<DimensionSplit>() && !NPC.downedMoonlord)
			{
				return false;
			}
			return orig.Invoke(self);
		}
	}
}
