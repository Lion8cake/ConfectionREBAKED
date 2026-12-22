using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using TheConfectionRebirth.Biomes;

namespace TheConfectionRebirth.Tiles
{
    public class ConfectionTorch : ModTile
    {
        private Asset<Texture2D> flameTexture;

        public override void SetStaticDefaults()
        {
            Main.tileLighted[Type] = true;
            Main.tileFrameImportant[Type] = true;
            Main.tileSolid[Type] = false;
            Main.tileNoAttach[Type] = true;
            Main.tileNoFail[Type] = true;
            Main.tileWaterDeath[Type] = true;
            TileID.Sets.FramesOnKillWall[Type] = true;
            TileID.Sets.DisableSmartCursor[Type] = true;
			TileID.Sets.DisableSmartInteract[Type] = true;
			TileID.Sets.Torches[Type] = true;

			DustType = DustID.IceTorch;
            AdjTiles = new int[] { TileID.Torches };

			TileID.Sets.RoomNeeds.CountsAsTorch[Type] = true;

			TileObjectData.newTile.CopyFrom(TileObjectData.GetTileData(TileID.Torches, 0));
			TileObjectData.addTile(Type);

            AddMapEntry(new Color(253, 221, 3), Language.GetText("ItemName.Torch"));

            if (!Main.dedServ)
            {
                flameTexture = ModContent.Request<Texture2D>("TheConfectionRebirth/Tiles/ConfectionTorch_Flame");
            }
        }

		public override void MouseOver(int i, int j) {
			Player player = Main.LocalPlayer;
			player.noThrow = 2;
			player.cursorItemIconEnabled = true;
			player.cursorItemIconID = ModContent.ItemType<Items.Placeable.ConfectionTorch>();
		}

		public override float GetTorchLuck(Player player)
        {
            bool inConfectionUndergroundBiome = Main.LocalPlayer.InModBiome(ModContent.GetInstance<ConfectionBiome>());
            return inConfectionUndergroundBiome ? 1f : -0.1f;
        }

        public override void NumDust(int i, int j, bool fail, ref int num) => num = Main.rand.Next(1, 3);

        public override void ModifyLight(int i, int j, ref float r, ref float g, ref float b) {
			Tile tile = Main.tile[i, j];

			if (tile.TileFrameX < 66) {
				r = 1.45f;
				g = 2.41f;
				b = 2.47f;
            }
        }

		public override void SetDrawPositions(int i, int j, ref int width, ref int offsetY, ref int height, ref short tileFrameX, ref short tileFrameY)
		{
			offsetY = 0;

			if (WorldGen.SolidTile(i, j - 1))
			{
				offsetY = 4;
			}
		}

		public override void PostDraw(int i, int j, SpriteBatch spriteBatch)
		{
			var tile = Main.tile[i, j];

			if (!TileDrawing.IsVisible(tile))
			{
				return;
			}

			int offsetY = 0;

			if (WorldGen.SolidTile(i, j - 1))
			{
				offsetY = 4;
			}

			Vector2 zero = new Vector2(Main.offScreenRange);

			ulong randSeed = Main.TileFrameSeed ^ (ulong)((long)j << 32 | (long)(uint)i);
			Color color = new Color(100, 100, 100, 0);
			int width = 20;
			int height = 20;
			int frameX = tile.TileFrameX;
			int frameY = tile.TileFrameY;

			for (int k = 0; k < 7; k++)
			{
				float xx = Utils.RandomInt(ref randSeed, -10, 11) * 0.15f;
				float yy = Utils.RandomInt(ref randSeed, -10, 1) * 0.35f;

				spriteBatch.Draw(flameTexture.Value, new Vector2(i * 16 - (int)Main.screenPosition.X - (width - 16f) / 2f + xx, j * 16 - (int)Main.screenPosition.Y + offsetY + yy) + zero, new Rectangle(frameX, frameY, width, height), color, 0f, default, 1f, SpriteEffects.None, 0f);
			}
		}

		public override void EmitParticles(int i, int j, Tile tileCache, short tileFrameX, short tileFrameY, Color tileLight, bool visible)
		{
			if (!visible)
			{
				return;
			}

			if (Main.rand.NextBool(40) && tileFrameX < 66)
			{
				int dustChoice = DustID.IceTorch;
				Dust dust;
				Vector2 spawnPosition = tileFrameX switch
				{
					22 => new Vector2(i * 16 + 6, j * 16),
					44 => new Vector2(i * 16 + 2, j * 16),
					_ => new Vector2(i * 16 + 4, j * 16)
				};

				dust = Dust.NewDustDirect(new Vector2(i * 16 + 4, j * 16), 4, 4, dustChoice, 0f, 0f, 100);

				if (!Main.rand.NextBool(3))
				{
					dust.noGravity = true;
				}

				dust.velocity *= 0.3f;
				dust.velocity.Y -= 1.5f;
			}
		}
	}
}