using Microsoft.Xna.Framework;
using MonoMod.Cil;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.GameContent.Bestiary;
using Terraria.ID;
using Terraria.ModLoader;
using Terraria.ModLoader.Utilities;

namespace TheConfectionRebirth.Items
{
	[LegacyName("BirdnanaItem")]
	public class Birdnana : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 5;
			ItemID.Sets.PlaceTileOnAltUse[Type] = true; // May or may not work, idk
		}

		public override void SetDefaults() {
			Item.useStyle = 1;
			Item.autoReuse = true;
			Item.useTurn = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.maxStack = 9999;
			Item.consumable = true;
			Item.noUseGraphic = true;
			Item.makeNPC = ModContent.NPCType<NPCs.Birdnana>();
			Item.value = Item.sellPrice(0, 0, 5);
		}
	}
}
