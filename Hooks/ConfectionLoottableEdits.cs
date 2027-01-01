using Microsoft.Xna.Framework;
using MonoMod.Cil;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Items;
using TheConfectionRebirth.NPCs;
using static TheConfectionRebirth.NPCs.ConfectionGlobalNPC;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionLoottableEdits
	{
		internal static void ItemDropColors(On_CommonCode.orig_ModifyItemDropFromNPC orig, NPC npc, int itemIndex)
		{
			WorldItem item = Main.item[itemIndex];
			if (item.type == ItemID.SharkFin && npc.type == ModContent.NPCType<SacchariteSharpnose>())
			{
				item.color = new Color(182, 115, 82, 255);
				NetMessage.SendData(MessageID.ItemTweaker, -1, -1, null, itemIndex, 1f);
			}
			else
			{
				orig.Invoke(npc, itemIndex);
			}
		}

		internal static void EditHemoCrateDrops(ILContext il)
		{
			ILCursor c = new(il);
			int iItemDropRule_locVar = -1;
			c.GotoNext(MoveType.Before, i => i.MatchLdloc(out _), i => i.MatchLdloc(out iItemDropRule_locVar), i => i.MatchCallvirt<List<IItemDropRule>>(nameof(List<IItemDropRule>.AddRange)));
			c.EmitLdloca(iItemDropRule_locVar);
			c.EmitLdarg(1);
			c.EmitDelegate((ref List<IItemDropRule> value, int itemID) =>
			{
				List<IItemDropRule> value2 = [.. value];
				if (itemID == ItemID.CrimsonFishingCrateHard)
				{
					foreach (IItemDropRule dropRule in value)
					{
						if (dropRule is AlwaysAtleastOneSuccessDropRule)
						{
							AlwaysAtleastOneSuccessDropRule drop2 = (AlwaysAtleastOneSuccessDropRule)dropRule;
							for (int i = 0; i < drop2.rules.Length; i++)
							{
								if (drop2.rules[i] is CommonDropNotScalingWithLuck)
								{
									int index = value.IndexOf(dropRule);
									if (((CommonDropNotScalingWithLuck)drop2.rules[i]).itemId == ItemID.SoulofNight)
									{
										((CommonDropNotScalingWithLuck)((AlwaysAtleastOneSuccessDropRule)dropRule).rules[i]).itemId = ModContent.ItemType<SoulofSpite>();
										value2[index] = dropRule;
									}
								}
							}
						}
					}
				}
				value = [.. value2];
			});
		}

		internal static void On_ItemDropDatabase_RegisterBoss_Twins(On_ItemDropDatabase.orig_RegisterBoss_Twins orig, ItemDropDatabase self)
		{
			orig.Invoke(self);
			LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.MissingTwin());
			LeadingConditionRule leadingConditionRule2 = new LeadingConditionRule(new Conditions.NotExpert());
			LeadingConditionRule leadingConditionRule3 = new LeadingConditionRule(new DrunkWorldIsNotActive());
			LeadingConditionRule ConfectionCondition = new LeadingConditionRule(new ConfectionDropRule());
			LeadingConditionRule HallowCondition = new LeadingConditionRule(new HallowDropRule());
			LeadingConditionRule DrunkCondition = new LeadingConditionRule(new DrunkWorldIsActive());
			leadingConditionRule.OnSuccess(leadingConditionRule2);
			leadingConditionRule2.OnSuccess(leadingConditionRule3);
			leadingConditionRule3.OnSuccess(ConfectionCondition);
			leadingConditionRule3.OnSuccess(HallowCondition);
			leadingConditionRule2.OnSuccess(DrunkCondition);
			ConfectionCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.NeapoliniteOre>(), 1, 15 * 5, 30 * 5));
			HallowCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.HallowedOre>(), 1, 15 * 5, 30 * 5));
			DrunkCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.HallowedOre>(), 1, 8 * 5, 15 * 5));
			DrunkCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.NeapoliniteOre>(), 1, 8 * 5, 15 * 5));
			self.RegisterToMultipleNPCs(leadingConditionRule, 126, 125);
		}

		// Should probs rewrite, otherwise it wont work with other mods
		internal static void ConfectionDevSets(ILContext il)
		{
			ILCursor c = new ILCursor(il);
			c.GotoNext(MoveType.After, i => i.MatchCall<Main>("get_rand"), i => i.MatchLdcI4(out _)); // Despite LDCI4 being a great hookpoint for matches, we ignore this one because the number changes almost every update
			c.EmitDelegate((int oldVal) => {
				int currentDevsetCount = 1; //we only have 1 dev set
				return oldVal + currentDevsetCount;
			});
			c.GotoNext(MoveType.After, i => i.MatchLdloc(out _), i => i.MatchSwitch(out _));
			c.EmitLdarg1();
			c.EmitLdarg0();
			c.EmitDelegate((IEntitySource source, Player player) => //emitting this delegate after the switch basically gives the switch a default to land to if no other options are chosen
			{
				//no need for a second switch as we only have 1 dev set
				player.QuickSpawnItem(source, ModContent.ItemType<Items.Armor.SnickerDevOutfit.ConeHead>());
				player.QuickSpawnItem(source, ModContent.ItemType<Items.Armor.SnickerDevOutfit.Knickercobbler>());
				player.QuickSpawnItem(source, ModContent.ItemType<Items.Armor.SnickerDevOutfit.Unicookie>());
			});
		}
	}
}
