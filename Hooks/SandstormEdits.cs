using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.GameContent.Events;
using Terraria.ModLoader;
using Terraria.Utilities;
using TheConfectionRebirth.Backgrounds;

namespace TheConfectionRebirth.Hooks
{
	internal static class SandstormEdits
	{
		internal static void CreamsandSandstorm(ILContext il)
		{
			ILCursor c = new(il);
			int weightedRand_varNum = -1;
			c.GotoNext(i => i.MatchNewobj<WeightedRandom<Color>>(".ctor"), i => i.MatchStloc(out weightedRand_varNum));
			c.GotoNext(MoveType.Before,
				i => i.MatchLdcR4(0.2f),
				i => i.MatchLdcR4(0.35f),
				i => i.MatchLdsfld<Sandstorm>("Severity"),
				i => i.MatchCall("Microsoft.Xna.Framework.MathHelper", "Lerp"),
				i => i.MatchStloc(out _));
			c.EmitLdloca(weightedRand_varNum);
			c.EmitDelegate((ref WeightedRandom<Color> weightedRandom) => {
				weightedRandom.Add(new Color(99, 57, 46),
					Main.SceneMetrics.GetTileCount((ushort)ModContent.TileType<Tiles.Creamsand>()) +
					Main.SceneMetrics.GetTileCount((ushort)ModContent.TileType<Tiles.Creamsandstone>()) +
					Main.SceneMetrics.GetTileCount((ushort)ModContent.TileType<Tiles.HardenedCreamsand>()));
			});
		}

		internal static bool ShowSandstormVisuals(On_Sandstorm.orig_ShowSandstormVisuals orig)
		{
			if (Sandstorm.Happening && Main.LocalPlayer.ZoneSandstorm && (Main.bgStyle == 2 || Main.bgStyle == 5 || Main.bgStyle == ModContent.GetInstance<ConfectionSandSurfaceBackgroundStyle>().Slot))
			{
				return Main.bgDelay < 50;
			}
			return orig.Invoke();
		}
	}
}
