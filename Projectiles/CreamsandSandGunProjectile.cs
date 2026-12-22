using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.Projectiles {
	public class CreamsandSandGunProjectile : ModProjectile {
		public override string Texture => "TheConfectionRebirth/Projectiles/CreamsandProjectile";

		public override void SetStaticDefaults() {
			ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Type] = true;
			ProjectileID.Sets.ForcePlateDetection[Type] = true;
			ProjectileID.Sets.FallingBlockTileItem[Type] = new(ModContent.TileType<Creamsand>(), ModContent.ItemType<Items.Placeable.Creamsand>());
		}

		public override void SetDefaults() {
			Projectile.knockBack = 6f;
			Projectile.width = 10;
			Projectile.height = 10;
			Projectile.aiStyle = -1;
			Projectile.friendly = true;
			Projectile.penetrate = -1;
			Projectile.extraUpdates = 1;
		}

		public override void AI() {
			if (Main.rand.NextBool(2)) {
				int i = Dust.NewDust(Projectile.position, Projectile.width, Projectile.height, ModContent.DustType<Dusts.CreamsandDust>(), 0f, Projectile.velocity.Y * 0.5f);
				Main.dust[i].velocity.X *= 0.2f;
			}
			Projectile.ai[1]++;
			if (Projectile.ai[1] >= 60) {
				Projectile.ai[1] = 60;
				Projectile.velocity.Y += 0.2f;
			}
			Projectile.rotation += 0.1f;
			if (Projectile.velocity.Y > 10f) {
				Projectile.velocity.Y = 10f;
			}
		}

		public override void OnKill(int timeLeft) 
		{
			int num15 = (int)(Projectile.position.X + (float)(Projectile.width / 2)) / 16;
			int num16 = (int)(Projectile.position.Y + (float)(Projectile.height / 2)) / 16;
			int num17 = 0;
			int num18 = 2;
			ProjectileID.Sets.FallingBlockTileItemInfo data = ProjectileID.Sets.FallingBlockTileItem[Projectile.type];
			if (data != null)
			{
				num17 = data.TileType;
				num18 = data.ItemType;
			}
			if (Main.tile[num15, num16].HasUnactuatedTile && Main.tile[num15, num16].IsHalfBlock && Projectile.velocity.Y > 0f && Math.Abs(Projectile.velocity.Y) > Math.Abs(Projectile.velocity.X))
			{
				num16--;
			}
			if (!Main.tile[num15, num16].HasTile && num17 >= 0)
			{
				bool flag = false;
				bool flag2 = false;
				if (num16 < Main.maxTilesY - 2)
				{
					Tile tile = Main.tile[num15, num16 + 1];
					if (tile.HasTile)
					{
						if (WorldGen.BlockBelowMakesSandFall(num15, num16))
						{
							flag2 = true;
						}
					}
				}
				if (!flag2)
				{
					flag = WorldGen.PlaceTile(num15, num16, num17, mute: false, forced: true);
				}
				if (!flag2 && Main.tile[num15, num16].HasTile && Main.tile[num15, num16].TileType == num17)
				{
					if (Main.tile[num15, num16 + 1].IsHalfBlock || Main.tile[num15, num16 + 1].Slope != 0)
					{
						WorldGen.SlopeTile(num15, num16 + 1);
						if (Main.netMode != NetmodeID.SinglePlayer)
						{
							NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 14, num15, num16 + 1);
						}
					}
					if (Main.netMode != NetmodeID.SinglePlayer)
					{
						NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 1, num15, num16, num17);
					}
				}
				else if (!flag && num18 > 0)
				{
					Item.RequestNewItem(new EntitySource_DropAsItem(Projectile), Projectile.Center + new Vector2(0f, -2f), num18);
				}
			}
			else if (num18 > 0)
			{
				Item.RequestNewItem(new EntitySource_DropAsItem(Projectile), Projectile.Center, num18);
			}
		}

		public override bool TileCollideStyle(ref int width, ref int height, ref bool fallThrough, ref Vector2 hitboxCenterFrac) {
			fallThrough = !ProjectileID.Sets.FallingBlockDoesNotFallThroughPlatforms[Projectile.type];
			return true;
		}
		public override bool? CanDamage() => Projectile.localAI[1] != -1f;
	}
}
