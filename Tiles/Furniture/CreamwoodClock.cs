using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.ObjectInteractions;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Tiles.Furniture
{
    public class CreamwoodClock : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.Clock[Type] = true;
			TileID.Sets.HasOutlines[Type] = true;

			DustType = ModContent.DustType<CreamwoodDust>();
            AdjTiles = new int[] { TileID.GrandfatherClocks };

            TileObjectData.newTile.CopyFrom(TileObjectData.Style2xX);
            TileObjectData.newTile.Height = 5;
            TileObjectData.newTile.CoordinateHeights = new[] { 16, 16, 16, 16, 16 };
            TileObjectData.addTile(Type);

            AddMapEntry(new Color(106, 65, 51), CreateMapEntryName());
        }

		public override bool HasSmartInteract(int i, int j, SmartInteractScanSettings settings) => true;

		public override void MouseOver(int i, int j)
		{
			Player player = Main.player[Main.myPlayer];
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = ModContent.ItemType<Items.Placeable.Furniture.CreamwoodClock>();
		}

		public override bool RightClick(int x, int y)
        {
			string morningOrEvening = Language.GetTextValue("GameUI.TimeAtMorning");
			double time = Main.time;
            if (!Main.dayTime)
            {
                time += 54000.0;
            }

            time = (time / 86400.0) * 24.0;
            time = time - 7.5 - 12.0;
            if (time < 0.0)
            {
                time += 24.0;
            }

            if (time >= 12.0)
            {
				morningOrEvening = Language.GetTextValue("GameUI.TimePastMorning");
			}

            int hours = (int)time;
            double deltaTime = time - hours;
            deltaTime = (int)(deltaTime * 60.0);
			string minutes = string.Concat(deltaTime);
			if (deltaTime < 10.0)
            {
				minutes = "0" + minutes;
            }

            if (hours > 12)
            {
				hours -= 12;
            }

            if (hours == 0)
            {
				hours = 12;
            }

            Main.NewText($"Time: {hours}:{minutes} {morningOrEvening}", 255, 240, 20);
            return true;
        }

        public override void NumDust(int i, int j, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }
    }
}