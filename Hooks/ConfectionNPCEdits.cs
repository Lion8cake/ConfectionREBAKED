using System;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionNPCEdits
	{
		internal static void ModNPCCritterSounds(On_NPC.orig_UpdateNPC_CritterSounds orig, NPC self)
		{
			orig.Invoke(self);
			if (self.type == ModContent.NPCType<NPCs.Birdnana>() || self.type == ModContent.NPCType<NPCs.Pip>())
			{
				if (!Main.dayTime || !(Main.time < 18000.0))
				{
					return;
				}
				int maxValue = 400;
				if (!Main.rand.NextBool(maxValue))
				{
					return;
				}
				if (!Main.rand.NextBool(3))
				{
					SoundEngine.PlaySound(SoundID.Bird, self.position); //style 14, styles dont exist for sound ID 32 (bird)
				}
				else
				{
					SoundEngine.PlaySound(SoundID.Bird, self.position); //style 18, styles dont exist for sound ID 32 (bird)
				}
			}
			else if (self.type == ModContent.NPCType<NPCs.ChocolateFrog>())
			{
				if ((double)Math.Abs(self.velocity.X) < 0.5 && (!Main.dayTime || (double)self.position.Y > Main.worldSurface * 16.0) && Main.rand.NextBool(200))
				{
					SoundEngine.PlaySound(SoundID.Frog, self.position);
				}
			}
		}
	}
}
