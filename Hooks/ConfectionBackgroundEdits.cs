using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.GameContent;
using Terraria.ModLoader;
using Terraria.Utilities;
using TheConfectionRebirth.Biomes;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionBackgroundEdits
	{
		internal static void ConfectionBiomeLightColor(ILContext il)
		{
			ILCursor c = new(il);
			int bgColorSet_varNum = -1;
			c.GotoNext(i => i.MatchCall<Color>("get_White"), i => i.MatchStloc(out bgColorSet_varNum));
			c.GotoNext(MoveType.After, i => i.MatchLdarg(2), i => i.MatchLdloc(out _), i => i.MatchConvU1(), i => i.MatchCall<Color>("set_B"),
				i => i.MatchLdcI4(15), i => i.MatchStloc(out _));
			c.EmitLdloca(bgColorSet_varNum);
			c.EmitLdarga(1);
			c.EmitDelegate((ref Color bgColorToSet, ref Color sunColor) =>
			{
				float ConfectionBiomeInfluence = (float)ModContent.GetInstance<ConfectionBiomeTileCount>().confectionBlockCount / (float)ConfectionBiomeTileCount.ConfectionTileMax;
				if (MenuLoader.CurrentMenu.Name == ModContent.GetInstance<ConfectionMenu>().Name)
				{
					ModContent.GetInstance<ConfectionMenu>().menuScreenTint += 20;
					if (ModContent.GetInstance<ConfectionMenu>().menuScreenTint >= ConfectionBiomeTileCount.ConfectionTileMax)
					{
						ModContent.GetInstance<ConfectionMenu>().menuScreenTint = ConfectionBiomeTileCount.ConfectionTileMax;
					}
				}
				else
				{
					ModContent.GetInstance<ConfectionMenu>().menuScreenTint -= 20;
					if (ModContent.GetInstance<ConfectionMenu>().menuScreenTint < 0)
					{
						ModContent.GetInstance<ConfectionMenu>().menuScreenTint = 0;
					}
				}
				if (Main.gameMenu)
				{
					ConfectionBiomeInfluence = (float)ModContent.GetInstance<ConfectionMenu>().menuScreenTint / (float)ConfectionBiomeTileCount.ConfectionTileMax;
				}
				if (ConfectionBiomeInfluence > 0f)
				{
					float num10 = ConfectionBiomeInfluence;
					if (num10 > 1f)
					{
						num10 = 1f;
					}
					int r = bgColorToSet.R;
					int g = bgColorToSet.G;
					int b = bgColorToSet.B;
					r -= (int)(10f * num10 * (bgColorToSet.R / 255f));
					g -= (int)(60f * num10 * (bgColorToSet.G / 255f));
					b -= (int)(40f * num10 * (bgColorToSet.B / 255f));
					if (r < 15)
					{
						r = 15;
					}
					if (g < 15)
					{
						g = 15;
					}
					if (b < 15)
					{
						b = 15;
					}
					DontStarveSeed.FixBiomeDarkness(ref bgColorToSet, ref r, ref g, ref b);
					bgColorToSet.R = (byte)r;
					bgColorToSet.G = (byte)g;
					bgColorToSet.B = (byte)b;
					r = sunColor.R;
					g = sunColor.G;
					b = sunColor.B;
					r -= (int)(100f * num10 * (sunColor.R / 255f));
					g -= (int)(100f * num10 * (sunColor.G / 255f));
					b -= (int)(0f * num10 * (sunColor.B / 255f));
					if (r < 15)
					{
						r = 15;
					}
					if (g < 15)
					{
						g = 15;
					}
					if (b < 15)
					{
						b = 15;
					}
					sunColor.R = (byte)r;
					sunColor.G = (byte)g;
					sunColor.B = (byte)b;
				}
			});
		}

		internal static void PreventOtherBackgroundChanges(On_WorldGen.orig_RandomizeBackgroundBasedOnPlayer orig, UnifiedRandom random, Player player)
		{
			if (player.InModBiome<ConfectionBiome>() && !player.ZoneDesert)
			{
				WorldGen.BackgroundsCache.UpdateCache();
			}
			else
			{
				orig.Invoke(random, player);
			}
		}
	}
}
