using Terraria;
using Terraria.ID;

namespace TheConfectionRebirth.Hooks
{
	internal static class TimeAndDateEdits
	{
		internal static void StartDay_SpecialDates(On_Main.orig_UpdateTime_StartDay orig, ref bool stopEvents)
		{
			TheConfectionRebirth.checkEaster();
			TheConfectionRebirth.checkBirthdays();
			if (Main.drunkWorld && Main.netMode != NetmodeID.MultiplayerClient)
			{
				ConfectionWorldGeneration.confection = !ConfectionWorldGeneration.confection;
			}
			orig.Invoke(ref stopEvents);
		}
	}
}
