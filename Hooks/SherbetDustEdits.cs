using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Hooks
{
	internal static class SherbetDustEdits
	{
		internal static void FlareGunHoldStyle(On_Player.orig_ItemCheck_ApplyHoldStyle_Inner orig, Player self, float mountOffset, Item sItem, Rectangle heldItemFrame)
		{
			orig.Invoke(self, mountOffset, sItem, heldItemFrame);
			if (sItem.holdStyle == 1 && !self.pulley)
			{
				if (!Main.dedServ && sItem.type == ItemID.FlareGun)
				{
					float x = self.position.X + (float)(self.width / 2) + (float)(38 * self.direction);
					if (self.direction == 1)
					{
						x -= 10f;
					}
					float y = self.MountedCenter.Y - 4f * self.gravDir;
					if (self.gravDir == -1f)
					{
						y -= 8f;
					}
					self.RotateRelativePoint(ref x, ref y);
					int num3 = 0;
					for (int i = 54; i < 58; i++)
					{
						if (self.inventory[i].stack > 0 && self.inventory[i].ammo == 931)
						{
							num3 = self.inventory[i].type;
							break;
						}
					}
					if (num3 == 0)
					{
						for (int j = 0; j < 54; j++)
						{
							if (self.inventory[j].stack > 0 && self.inventory[j].ammo == 931)
							{
								num3 = self.inventory[j].type;
								break;
							}
						}
					}
					if (num3 == ModContent.ItemType<Items.Weapons.SherbetFlare>())
					{
						int num4 = Dust.NewDust(new Vector2(x, y + self.gfxOffY), 6, 6, ModContent.DustType<SherbetDust>(), 0f, 0f, 100, default(Color), 1.6f);
						Main.dust[num4].noGravity = true;
						Main.dust[num4].velocity.Y -= 4f * self.gravDir;
						Main.dust[num4].color = TheConfectionRebirth.SherbertColor;
						Main.dust[num4].scale *= 0.5f;
						Dust obj = Main.dust[num4];
						obj.velocity *= 0.75f;
					}
				}
			}
		}

		internal static void SherbertTorchHeldFlameEdit(ILContext il)
		{
			ILCursor c = new(il);
			int num_varNum = -1;
			int color4_varNum = -1;
			c.GotoNext(i => i.MatchLdloc(out _), i => i.MatchLdfld<Item>("type"), i => i.MatchStloc(out num_varNum));
			c.GotoNext(MoveType.After, i => i.MatchLdloca(out color4_varNum), i => i.MatchLdcI4(100), i => i.MatchLdcI4(100), i => i.MatchLdcI4(100), i => i.MatchLdcI4(0), i => i.MatchCall<Color>(".ctor"),
				i => i.MatchLdcI4(7), i => i.MatchStloc(out _),
				i => i.MatchLdcR4(1f), i => i.MatchStloc(out _),
				i => i.MatchLdcR4(0), i => i.MatchStloc(out _));
			c.EmitLdloc(num_varNum);
			c.EmitLdloca(color4_varNum);
			c.EmitDelegate((int num, ref Color color4) =>
			{
				if (num == ModContent.ItemType<Items.Placeable.SherbetTorch>())
				{
					color4 = new Color(TheConfectionRebirth.SherbR, TheConfectionRebirth.SherbG, TheConfectionRebirth.SherbB, 0);
				}
			});
		}
	}
}
