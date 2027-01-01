using MonoMod.Cil;
using Terraria.Localization;

namespace TheConfectionRebirth.Hooks
{
	internal static class NPCHappinessTextEdits
	{
		internal static void EditNPCHappiness(ILContext il)
		{
			ILCursor c = new(il);
			int textVW_numVar = -1;
			int text_varNum = -1;
			c.GotoNext(i => i.MatchLdloc(out text_varNum), i => i.MatchLdstr("Transformed"));
			c.GotoNext(MoveType.After, i => i.MatchCall("Terraria.Localization.Language", "GetTextValueWith"), i => i.MatchStloc(out textVW_numVar));
			c.EmitLdloca(textVW_numVar);
			c.EmitLdloc(text_varNum);
			c.EmitLdarg(1);
			c.EmitLdarg(2);
			c.EmitDelegate((ref string textValueWith, string targetNPC, string textKeyInCategory, object substitutes) =>
			{
				string valueToCheck = substitutes == null ? "" : substitutes.ToString();
				bool inConfection = valueToCheck.Contains(Language.GetTextValue("Mods.TheConfectionRebirth.Biomes.ConfectionBiome.TownNPCDialogueName"));
				bool nurse = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_Nurse";
				bool bartender = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_DD2Bartender";
				bool partyGrill = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_PartyGirl";
				bool wizard = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_Wizard";
				bool clothier = textKeyInCategory == "DislikeBiome" && targetNPC == "TownNPCMood_Clothier";
				bool witchDoctor = textKeyInCategory == "DislikeBiome" && targetNPC == "TownNPCMood_WitchDoctor";
				bool taxCollector = textKeyInCategory == "DislikeBiome" && targetNPC == "TownNPCMood_TaxCollector";

				if ((nurse || bartender || partyGrill || wizard || clothier || witchDoctor || taxCollector) && inConfection)
				{
					textValueWith = Language.GetTextValueWith("Mods.TheConfectionRebirth." + targetNPC + "." + textKeyInCategory + "_Confection", substitutes);
				}
			});
		}
	}
}
