using Microsoft.Xna.Framework;
using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.NPCs;

namespace TheConfectionRebirth.Hooks
{
	internal static class SandSharkEdits
	{
		internal static void preventModdedSandsharkCollision(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_0175 = c.DefineLabel();
			c.GotoNext(MoveType.After, i => i.MatchLdarg(0), i => i.MatchLdfld<NPC>("type"), i => i.MatchLdcI4(72), i => i.MatchBeq(out IL_0175));
			c.EmitLdarg0();
			c.EmitDelegate((NPC self) =>
			{
				return self.type == ModContent.NPCType<SacchariteSharpnose>();
			});
			c.EmitBrtrue(IL_0175);
		}

		internal static void SandsharkCollision(On_NPC.orig_ApplyTileCollision orig, NPC self, bool fall, Vector2 cPosition, int cWidth, int cHeight)
		{
			if (self.type == ModContent.NPCType<SacchariteSharpnose>())
			{
				self.Collision_MoveSandshark(fall, cPosition, cWidth, cHeight);
			}
			else
			{
				orig.Invoke(self, fall, cPosition, cWidth, cHeight);
			}
		}
	}
}