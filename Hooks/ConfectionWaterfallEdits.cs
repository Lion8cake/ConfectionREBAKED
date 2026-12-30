using MonoMod.Cil;
using System.Reflection;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.Tiles;
using static Terraria.WaterfallManager;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionWaterfallEdits
	{
		internal static void PreDrawWaterfallModifier(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_149d = null;

			int dataVarNum = -1;
			int typeVarNum = -1;
			int xVarNum = -1;
			int yVarNum = -1;

			c.GotoNext(
				i => i.MatchStloc(out xVarNum),
				i => i.MatchLdarg(0),
				i => i.MatchLdfld<WaterfallManager>("waterfalls"),
				i => i.MatchLdloc(out dataVarNum),
				i => i.MatchLdelema<WaterfallData>(),
				i => i.MatchLdfld<WaterfallData>(nameof(WaterfallData.y)),
				i => i.MatchStloc(out yVarNum));
			c.GotoNext( //Gets the IL_149d instruction lable
				MoveType.After,
				i => i.MatchLdloc(out typeVarNum),				 //if (Main.drewLava || waterfalls[i].stopAtStep == 0)
				i => i.MatchLdcI4(25),							 //{
				i => i.MatchBneUn(out _),						 //	   continue;
				i => i.MatchLdsfld<Main>(nameof(Main.drewLava)), //}
				i => i.MatchBrtrue(out IL_149d)); //used to get the ILLable from the continue
			c.GotoPrev( //Goes to after the intialisation of variables 3 through to 15. This is just before the drawing of lava, honey and shimmer waterfalls
				MoveType.Before,
				i => i.MatchLdloc(typeVarNum),
				i => i.MatchLdcI4(1),
				i => i.MatchBeq(out _),
				i => i.MatchLdloc(typeVarNum),
				i => i.MatchLdcI4(14),
				i => i.MatchBeq(out _));
			c.EmitLdloc(dataVarNum); //the current waterfall data type
			c.EmitLdloc(typeVarNum); //Type of waterfall
			c.EmitLdloc(xVarNum); //X position of the waterfall
			c.EmitLdloc(yVarNum); //Y position of the waterfall
			c.EmitDelegate((int i, int num4, int num5, int num6) => {											//if (!PreModWaterfallDraw(i, num5, num6, num4, Main.spriteBatch))
				return !ConfectionModWaterfallStyle.PreModWaterfallDraw(i, num5, num6, num4, Main.spriteBatch); //{
			});																									//	continue;
			c.EmitBrtrue(IL_149d);																				//}
		}

		internal static void CloudWaterfalls(ILContext il)
		{
			ILCursor c = new ILCursor(il);

			int iVarNum = -1;
			int jVarNum = -1;

			c.GotoNext(
				MoveType.After,
				i => i.MatchLdloc(out _),
				i => i.MatchStloc(out jVarNum),
				i => i.MatchBr(out _),
				i => i.MatchLdsflda<Main>("tile"),
				i => i.MatchLdloc(out iVarNum),
				i => i.MatchLdloc(jVarNum),
				i => i.MatchCall<Tilemap>("get_Item"),
				i => i.MatchStloc(out _));
			c.EmitLdloc(iVarNum);
			c.EmitLdloc(jVarNum);
			c.EmitLdarg0();
			c.EmitLdflda(typeof(WaterfallManager).GetField("currentMax", BindingFlags.NonPublic | BindingFlags.Instance));
			c.EmitLdarg0();
			c.EmitLdfld(typeof(WaterfallManager).GetField("qualityMax", BindingFlags.NonPublic | BindingFlags.Instance));
			c.EmitLdarg0();
			c.EmitLdfld(typeof(WaterfallManager).GetField("waterfalls", BindingFlags.NonPublic | BindingFlags.Instance));
			c.EmitDelegate((int i, int j, ref int currentMax, int qualityMax, WaterfallData[] waterfalls) => 
			{
				Tile tile2 = Framing.GetTileSafely(i, j - 1);
				if (Main.tile[i, j].TileType == ModContent.TileType<PurpleFairyFloss>())
				{
					Tile tile5 = Framing.GetTileSafely(i, j + 1);
					if (!WorldGen.SolidTile(tile5) && tile5.Slope == 0 && currentMax < qualityMax)
					{
						waterfalls[currentMax].type = ModContent.Find<ModWaterfallStyle>("TheConfectionRebirth/ChocolateRainWaterfallStyle").Slot;
						waterfalls[currentMax].x = i;
						waterfalls[currentMax].y = j + 1;
						currentMax++;
					}
				}
				if (Main.tile[i, j].TileType == ModContent.TileType<BlueFairyFloss>())
				{
					Tile tile6 = Framing.GetTileSafely(i, j + 1);
					if (!WorldGen.SolidTile(tile6) && tile6.Slope == 0 && currentMax < qualityMax)
					{
						waterfalls[currentMax].type = ModContent.Find<ModWaterfallStyle>("TheConfectionRebirth/CreamSnowWaterfallStyle").Slot;
						waterfalls[currentMax].x = i;
						waterfalls[currentMax].y = j + 1;
						currentMax++;
					}
				}
			});
		}
	}
}
