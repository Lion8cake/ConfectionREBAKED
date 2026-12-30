using MonoMod.Cil;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class CreamSeaOatsEdits
	{
		internal static void PlaceOasisPlant(ILContext il)
		{
			ILCursor c = new(il);

			int canPlaceVarNum = -1;
			int iVarNum = -1;
			int jVarNum = -1;

			c.GotoNext(
				i => i.MatchLdsflda<Main>(nameof(Main.tile)),
				i => i.MatchLdloc(out iVarNum),
				i => i.MatchLdloc(out jVarNum));
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdcI4(529),
				i => i.MatchBeq(out _),
				i => i.MatchLdcI4(0),
				i => i.MatchStloc(out canPlaceVarNum));
			c.EmitLdloc(iVarNum); //i
			c.EmitLdloc(jVarNum); //j
			c.EmitLdloca(canPlaceVarNum); //ref flag
			c.EmitDelegate((int i, int j, ref bool flag) => 
			{
				if (Main.tile[i, j].TileType == ModContent.TileType<CreamSeaOats>() && !flag)
				{
					flag = true;
				}
			});
		}

		internal static void PlantSeaOatEdit(ILContext il)
		{
			ILCursor c = new(il);
			c.GotoNext(
				MoveType.After,
				i => i.MatchLdcI4(529),
				i => i.MatchStindI2(),
				i => i.MatchLdsflda<Main>("tile"),
				i => i.MatchLdarg(0),
				i => i.MatchLdarg(1),
				i => i.MatchCall<Tilemap>("get_Item"),
				i => i.MatchStloc(out _));
			c.EmitLdarg(0); //x
			c.EmitLdarg(1); //y
			c.EmitDelegate((int x, int y) =>
			{
				if (Main.tile[x, y + 1].TileType == ModContent.TileType<Creamsand>())
				{
					Main.tile[x, y].TileType = (ushort)ModContent.TileType<CreamSeaOats>();
				}
			});
		}
	}
}
