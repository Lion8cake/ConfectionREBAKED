using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Hooks
{
	internal static class PaintScraperEdits
	{
		internal static void MossScapper(On_Player.orig_PlaceThing_PaintScraper_LongMoss orig, Player self, int x, int y)
		{
			orig.Invoke(self, x, y);
			Tile tile = Main.tile[x, y];
			ushort type = tile.TileType;
			if (
				type != ModContent.TileType<CreamstoneMossGreen>() &&
				type != ModContent.TileType<CreamstoneMossBrown>() &&
				type != ModContent.TileType<CreamstoneMossRed>() &&
				type != ModContent.TileType<CreamstoneMossBlue>() &&
				type != ModContent.TileType<CreamstoneMossPurple>() &&
				type != ModContent.TileType<CreamstoneMossLava>() &&
				type != ModContent.TileType<CreamstoneMossKrypton>() &&
				type != ModContent.TileType<CreamstoneMossXenon>() &&
				type != ModContent.TileType<CreamstoneMossArgon>() &&
				type != ModContent.TileType<CreamstoneMossNeon>() &&
				type != ModContent.TileType<CreamstoneMossHelium>())
			{
				return;
			}
			self.cursorItemIconEnabled = true;
			if (!self.ItemTimeIsZero || self.itemAnimation <= 0 || !self.controlUseItem)
			{
				return;
			}
			WorldGen.KillTile(x, y, true, false);
			self.ApplyItemTime(self.inventory[self.selectedItem]);
			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, x, y);
			}
			int itemType = 0;
			if (type == ModContent.TileType<CreamstoneMossGreen>())
			{
				itemType = ItemID.GreenMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossBrown>())
			{
				itemType = ItemID.BrownMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossRed>())
			{
				itemType = ItemID.RedMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossBlue>())
			{
				itemType = ItemID.BlueMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossPurple>())
			{
				itemType = ItemID.PurpleMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossLava>())
			{
				itemType = ItemID.LavaMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossKrypton>())
			{
				itemType = ItemID.KryptonMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossXenon>())
			{
				itemType = ItemID.XenonMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossArgon>())
			{
				itemType = ItemID.ArgonMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossNeon>())
			{
				itemType = ItemID.VioletMoss;
			}
			else if (type == ModContent.TileType<CreamstoneMossHelium>())
			{
				itemType = ItemID.RainbowMoss;
			}
			Item.RequestNewItem(WorldGen.GetItemSource_FromTileBreak(x, y), Utils.ToWorldCoordinates(new Point(x, y), 8f, 8f), itemType, 1, 0, NewItemOwnership.ReserveForLocalPlayer);
		}
	}
}
