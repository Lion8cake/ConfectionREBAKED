using MonoMod.Cil;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Items;
using TheConfectionRebirth.NPCs;

namespace TheConfectionRebirth.Hooks
{
	internal static class EvilBigMimicEdits
	{
		internal static void PreventCrimsonMimics(ILContext il)
		{
			ILCursor c = new(il);

			ILLabel breakFromFirstLoopLable = null;

			int chestVarNum = -1;
			int itemIndexVarNum = -1;
			int goodCheckVarNum = -1;
			int evilCheckVarNum = -1;
			int npcIDVarNum = -1;
			int noMimicFoundCheckVarNum = -1;

			c.GotoNext(i => i.MatchRet(), i => i.MatchLdcI4(0), i => i.MatchStloc(out goodCheckVarNum), i => i.MatchLdcI4(0), i => i.MatchStloc(out evilCheckVarNum));
			c.GotoNext(i => i.MatchLdloc(out chestVarNum), i => i.MatchLdfld<Chest>(nameof(Chest.item)), i => i.MatchLdloc(out itemIndexVarNum), i => i.MatchLdelemRef(), i => i.MatchLdfld<Item>(nameof(Item.type)), i => i.MatchLdcI4(3091));

			c.GotoNext(MoveType.After, i => i.MatchStloc(evilCheckVarNum), i => i.MatchBr(out breakFromFirstLoopLable), i => i.MatchLdloc(out noMimicFoundCheckVarNum));
			c.EmitLdloc(chestVarNum);
			c.EmitLdloc(itemIndexVarNum);
			c.EmitLdloca(evilCheckVarNum); //evil check
			c.EmitLdloca(goodCheckVarNum); //good check
			c.EmitLdarg(2);
			c.EmitDelegate((int ignoreMe, Chest chest, int i, ref int isEvilMimic, ref int isGoodMimic, Player user) =>
			{
				if (chest.item[i].type == ModContent.ItemType<KeyofDelight>())
				{
					isGoodMimic += chest.item[i].stack;
					Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType = chest.item[i].type;
					return true;
				}
				if (chest.item[i].type == ModContent.ItemType<KeyofSpite>())
				{
					isEvilMimic += chest.item[i].stack;
					Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType = chest.item[i].type;
					return true;
				}
				return false;
			});
			c.EmitBrtrue(breakFromFirstLoopLable);
			c.EmitLdloc(noMimicFoundCheckVarNum);

			c.GotoNext(MoveType.After, i => i.MatchLdcI4(475), i => i.MatchStloc(out npcIDVarNum));
			c.EmitLdloca(npcIDVarNum); //NPC type
			c.EmitLdloca(evilCheckVarNum); //evil check
			c.EmitLdloca(goodCheckVarNum); //good check
			c.EmitLdarg(2);
			c.EmitDelegate((ref int npcType, ref int isEvilMimic, ref int isGoodMimic, Player user) =>
			{
				if (isEvilMimic == 1)
				{
					npcType = NPCID.BigMimicCorruption;
				}
				if (isGoodMimic == 1 && Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType > ItemID.None) //all modded keys go here because of weird logic the key of night's IL code is done by preventing easy access to making an 'or' statement
				{
					npcType = Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType == ModContent.ItemType<KeyofSpite>() ? NPCID.BigMimicCrimson : ModContent.NPCType<BigMimicConfection>();
				}
				isEvilMimic = 0;
			});
		}
	}
}
