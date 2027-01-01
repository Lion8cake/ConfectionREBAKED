using MonoMod.Cil;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Hooks
{
	internal static class DryadPercentageEdits
	{
		internal static void SettmodvilsandGoods(ILContext il)
		{
			ILCursor c = new(il);
			c.GotoNext(MoveType.After, i => i.MatchLdsfld<WorldGen>("totalGood2"), i => i.MatchStsfld<WorldGen>("totalGood"));
			c.EmitDelegate(() =>
			{
				ConfectionWorldGeneration.totalCandy = ConfectionWorldGeneration.totalCandy2;
			});
			c.GotoNext(MoveType.After, i => i.MatchCall("System.Math", "Round"), i => i.MatchConvU1(), i => i.MatchStsfld<WorldGen>("tBlood"));
			c.EmitDelegate(() =>
			{
				ConfectionWorldGeneration.tCandy = (byte)Math.Round((double)ConfectionWorldGeneration.totalCandy / (double)WorldGen.totalSolid * 100.0);
				if (ConfectionWorldGeneration.tCandy == 0 && ConfectionWorldGeneration.totalCandy > 0)
				{
					ConfectionWorldGeneration.tCandy = 1;
				}
			});
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(0), i => i.MatchStsfld<WorldGen>("totalGood2"));
			c.EmitDelegate(() =>
			{
				ConfectionWorldGeneration.totalCandy2 = 0;
			});
		}

		internal static void AddUpAligmenttmodEvilsandGoods(ILContext il)
		{
			ILCursor c = new(il);
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(0), i => i.MatchStsfld<WorldGen>("totalBlood2"));
			c.EmitDelegate(() =>
			{
				ConfectionWorldGeneration.totalCandy2 = 0;
			});
			c.GotoNext(MoveType.After, i => i.MatchLdloc(out _), i => i.MatchLdsfld("Terraria.ID.TileID/Sets", "CrimsonCountCollection"), i => i.MatchCallvirt<List<int>>("get_Count"), i => i.MatchBlt(out _));
			c.EmitDelegate(() =>
			{
				for (int l = 0; l < ConfectionIDs.Sets.ConfectCountCollection.Count; l++)
				{
					ConfectionWorldGeneration.totalCandy2 += WorldGen.tileCounts[ConfectionIDs.Sets.ConfectCountCollection[l]];
				}
			});
			c.GotoNext(MoveType.Before, i => i.MatchLdsfld<WorldGen>("tileCounts"), i => i.MatchLdcI4(0), i => i.MatchLdsfld<WorldGen>("tileCounts"));
			c.EmitDelegate(() =>
			{
				for (int i = 0; i < TileLoader.TileCount; i++)
				{
					if (ConfectionIDs.Sets.IsConfectionPercentTile[i])
						WorldGen.totalSolid2 += WorldGen.tileCounts[i];
				}
			});
		}

		internal static void DryadWorldStatusEdit(ILContext il)
		{
			ILCursor c = new(il);

			ILLabel IL_01b2 = c.DefineLabel();
			ILLabel IL_013f = c.DefineLabel();

			int returnTextVarNum = -1;
			int goodPercentVarNum = -1;
			int evilPercentVarNum = -1;
			int bloodPercentVarNum = -1;
			int messageTextVarNum = -1;

			c.GotoNext(MoveType.Before, i => i.MatchLdloc(out returnTextVarNum), i => i.MatchRet());
			c.EmitBr(IL_013f);
			c.GotoNext(MoveType.After, i => i.MatchLdstr("DryadSpecialText.WorldStatusHallow"), i => i.MatchLdsfld<Main>("worldName"), i => i.MatchLdloc(out goodPercentVarNum), i => i.MatchBox(out _), i => i.MatchCall("Terraria.Localization.Language", "GetTextValue"), i => i.MatchStloc(returnTextVarNum));
			c.MarkLabel(IL_013f);
			c.GotoNext(MoveType.Before, i => i.MatchLdloc(returnTextVarNum), i => i.MatchLdstr(" "), i => i.MatchLdloc(4));
			c.EmitLdarg0();
			c.EmitLdindU1();
			c.EmitBrfalse(IL_01b2);
			c.EmitLdloc(returnTextVarNum);
			c.EmitRet();
			c.MarkLabel(IL_01b2);
			c.Goto(0);

			// Makes sure that this gets the appropriate variable indecies
			c.GotoNext(i => i.MatchLdsfld<WorldGen>(nameof(WorldGen.tEvil)), i => i.MatchStloc(out evilPercentVarNum), i => i.MatchLdsfld<WorldGen>(nameof(WorldGen.tBlood)), i => i.MatchStloc(out bloodPercentVarNum));
			//This adds the tgoods and tbads to the dialogs so dialogs such as "the world is in balance" or "you have more work to do" can function properly with modded edits to the dryad dialog system
			c.GotoNext(MoveType.Before, i => i.MatchConvR8(), i => i.MatchLdcR8(1.2), i => i.MatchMul());
			c.EmitDelegate(() =>
			{
				return tmodGoodCount() * 1.2;
			});
			c.EmitConvR8();
			c.EmitAdd(); //(tGood + tmodGood) * 1.2
			c.GotoNext(MoveType.Before, i => i.MatchConvR8(), i => i.MatchLdcR8(0.8), i => i.MatchMul());
			c.EmitDelegate(() =>
			{
				return tmodGoodCount() * 0.8;
			});
			c.EmitConvR8();
			c.EmitAdd(); //(tGood + tmodGood) * 0.8

			//This commented out code is for the 'fairy tale' dialog, confection has its own text so we wont be needing to add the confection's onto the hallow's total
			//Uncomment this code to allow your tGood to count towards the fairy tale dialog

			//c.GotoNext(MoveType.After, i => i.MatchAdd(), i => i.MatchConvR8(), i => i.MatchBle(out _), i => i.MatchLdloc(1));
			//c.EmitDelegate(tmodGoodCount);
			//c.EmitAdd(); //(tGood + tmodGood) >= tEvil + tBlood 

			c.GotoNext(MoveType.After, i => i.MatchLdloc(goodPercentVarNum), i => i.MatchLdcI4(20), i => i.MatchAdd());
			c.EmitDelegate(tmodGoodCount);
			c.EmitAdd(); //(tEvil + tBlood > tGood + 20 + tmodGood)
			c.Goto(0);

			//Applies the addition of tmodEvil to tEvil and tBlood for each boolean check
			for (int j = 0; j < 5; j++)
			{
				c.GotoNext(MoveType.After, i => i.MatchLdloc(evilPercentVarNum), i => i.MatchLdloc(bloodPercentVarNum), i => i.MatchAdd());
				c.EmitDelegate(tmodEvilCount);
				c.EmitAdd();
			}

			//We add extra code for both the percentages display but also displaying our own world description too
			c.GotoNext(MoveType.After, i => i.MatchLdstr("DryadSpecialText.WorldDescriptionBalanced"), i => i.MatchCall("Terraria.Localization.Language", "GetTextValue"), i => i.MatchStloc(out messageTextVarNum));
			c.EmitLdarg(0);
			c.EmitLdloca(returnTextVarNum);
			c.EmitLdarg(0);
			c.EmitLdindU1();
			//Percentage adder/editor
			c.EmitDelegate((ref string text, bool worldIsEntirelyPure) =>
			{
				int tCandy = ConfectionWorldGeneration.tCandy;
				bool flag = worldIsEntirelyPure;
				if (flag)
				{
					if (tCandy > 0)
					{
						text = Language.GetTextValue("Mods.TheConfectionRebirth.DryadSpecialText.WorldStatusCandy", Main.worldName, tCandy);
						flag = false;
					}
				}
				else
				{
					if (tCandy > 0)
					{
						string localText;
						string textStart = Main.worldName + Language.GetTextValue("Mods.TheConfectionRebirth.DryadSpecialText.WorldStatusWorldNameIs");
						string textEnd = text.Substring(textStart.Length);
						if (text.Contains(Language.GetTextValue("Mods.TheConfectionRebirth.DryadSpecialText.WorldStatusContainsAnd")))
						{
							localText = Language.GetTextValue("Mods.TheConfectionRebirth.DryadSpecialText.WorldStatusCandyComma", tCandy);
						}
						else
						{
							localText = Language.GetTextValue("Mods.TheConfectionRebirth.DryadSpecialText.WorldStatusCandyAnd", tCandy);
						}
						text = textStart + localText + " " + textEnd;
					}
				}
				return flag;
			});
			c.EmitStindI1();
			c.EmitLdloca(messageTextVarNum);
			//description editor
			c.EmitDelegate((ref string arg) =>
			{
				int tCandy = ConfectionWorldGeneration.tCandy;
				int tEvil = WorldGen.tEvil;
				int tBlood = WorldGen.tBlood;
				if (arg != Language.GetTextValue("DryadSpecialText.WorldDescriptionBalanced") && (tCandy >= tEvil + tBlood + 1))
				{
					arg = Language.GetTextValue("Mods.TheConfectionRebirth.DryadSpecialText.WorldDescriptionSweeterAir");
				}
			});
		}

		private static int tmodEvilCount()
		{
			//How this works is that you combine all your tmodEvil stats into the return
			//for example:
			//return tEvil2 + tSick + tSpicy + tBlood2;
			return 0;
		}

		private static int tmodGoodCount()
		{
			int tCandy = ConfectionWorldGeneration.tCandy;
			return tCandy;
		}
	}
}
