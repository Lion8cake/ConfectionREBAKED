using Terraria;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.NPCs;

namespace TheConfectionRebirth.Hooks
{
	// This may be unstable due to variation and kill count changes made BTS in 1.4.5. Might be worth to revise at a later date
	internal static class NPCVariantFixes
	{
		internal static void ReplaceCounterLastHit(On_Main.orig_DrawInfoAccs orig, Main self)
		{
			int lastHitType = Main.LocalPlayer.lastCreatureHit;
			if (lastHitType == ModContent.NPCType<BirthdayCookie>())
			{
				Main.LocalPlayer.lastCreatureHit = ModContent.NPCType<Rollercookie>();
			}
			if (lastHitType == ModContent.NPCType<Sprinkler>() ||
				lastHitType == ModContent.NPCType<Sprinkling_Halloween1>() ||
				lastHitType == ModContent.NPCType<Sprinkler_Halloween1>() ||
				lastHitType == ModContent.NPCType<Sprinkling_Halloween2>() ||
				lastHitType == ModContent.NPCType<Sprinkler_Halloween2>() ||
				lastHitType == ModContent.NPCType<Sprinkling_Xmas>() ||
				lastHitType == ModContent.NPCType<Sprinkler_Xmas>())
			{
				Main.LocalPlayer.lastCreatureHit = ModContent.NPCType<Sprinkling>();
			}
			orig.Invoke(self);
		}

		internal static int VariantBanners(On_NPC.orig_BannerID orig, NPC self)
		{
			int currentType = orig.Invoke(self);
			if (currentType == ModContent.NPCType<BirthdayCookie>())
			{
				currentType = ModContent.NPCType<Rollercookie>();
			}
			if (currentType == ModContent.NPCType<Sprinkling_Halloween1>() ||
				currentType == ModContent.NPCType<Sprinkling_Halloween2>() ||
				currentType == ModContent.NPCType<Sprinkling_Xmas>())
			{
				currentType = ModContent.NPCType<Sprinkling>();
			}
			if (currentType == ModContent.NPCType<Sprinkler>() ||
				currentType == ModContent.NPCType<Sprinkler_Halloween1>() ||
				currentType == ModContent.NPCType<Sprinkler_Halloween2>() ||
				currentType == ModContent.NPCType<Sprinkler_Xmas>())
			{
				currentType = NPCID.None; //Prevents sprinklers from counting as a kill for sprinklings when killed
			}
			return currentType;
		}

		internal static int SyncKillCount(On_NPCKillsTracker.orig_GetKillCount_NPC orig, NPCKillsTracker self, NPC npc)
		{
			int prevKills = orig.Invoke(self, npc);
			if (npc.type == ModContent.NPCType<Sprinkling>() || npc.type == ModContent.NPCType<Sprinkler>())
			{
				return self.GetKillCount(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[ModContent.NPCType<Sprinkling>()]);
			}
			return prevKills;
		}
	}
}
