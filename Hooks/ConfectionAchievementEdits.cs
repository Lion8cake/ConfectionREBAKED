using Terraria.ModLoader;
using Terraria.UI;
using TheConfectionRebirth.Achievements;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionAchievementEdits
	{
		internal static bool IsAchieveableInConfectionWorld(On_AchievementAdvisorCard.orig_IsAchievableInWorld orig, AchievementAdvisorCard self)
		{
			if (self.achievement.Name == ModContent.GetInstance<DrixerMixer>().Achievement.Name)
			{
				return ConfectionWorldGeneration.confection;
			}
			else if (self.achievement.Name == "DRAX_ATTAX")
			{
				return !ConfectionWorldGeneration.confection;
			}
			return orig.Invoke(self);
		}
	}
}
