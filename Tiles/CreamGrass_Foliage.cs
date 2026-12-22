using Microsoft.Xna.Framework;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Tiles
{
	public class CreamGrass_Foliage : ModTile
	{
		public override void SetStaticDefaults()
		{
			Main.tileShine[Type] = 9000;
			Main.tileFrameImportant[Type] = true;
			Main.tileCut[Type] = true;
			Main.tileSolid[Type] = false;
			Main.tileNoAttach[Type] = true;
			Main.tileNoFail[Type] = true;
			Main.tileLavaDeath[Type] = true;
			Main.tileLighted[Type] = true;
			TileID.Sets.TileCutIgnore.Regrowth[Type] = true;
			TileID.Sets.ReplaceTileBreakUp[Type] = true;
			TileID.Sets.SlowlyDiesInWater[Type] = true;
			TileID.Sets.SwaysInWindBasic[Type] = true;
			TileID.Sets.DrawFlipMode[Type] = 1;
			TileID.Sets.IgnoredByGrowingSaplings[Type] = true;
			ConfectionIDs.Sets.ConfectionBiomeSight[Type] = true;

			AddMapEntry(new Color(200, 170, 108));
			DustType = ModContent.DustType<CreamGrassDust>();
			HitSound = SoundID.Grass;
		}

		public override void SickleDropHay(int i, int j, ref int hayStack)
		{
			hayStack = Main.rand.Next(1, 3); // This plant drops 1-2 hay when cut with a sickle, like other 1 tile tall plants.
		}

		public override void DropCritterChance(int i, int j, ref int wormChance, ref int grassHopperChance, ref int jungleGrubChance, ref int luckyCloverChance, ref int lavaCritterChance)
		{
			wormChance = 400;
			grassHopperChance = 100;

			int playerIndex = Player.FindClosest(new Vector2(i * 16, j * 16), 16, 16);
			if (Main.player[playerIndex].flowerBoots && Main.tile[i, j].TileFrameX >= 6 * 18)
			{
				wormChance *= 10000;
				grassHopperChance *= 10000;
			}
		}

		public override bool TileFrame(int i, int j, ref bool resetFrame, ref bool noBreak) 
		{
			WorldGen.PlantCheck(i, j);
			return false;
		}

		public override IEnumerable<Item> GetItemDrops(int i, int j) 
		{
			if (Main.tile[i, j].TileFrameX == 144) {
				yield return new Item(ModContent.ItemType<Items.Placeable.YumDrop>());
			}
		}
	}
}
