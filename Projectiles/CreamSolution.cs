using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.ModSupport;

namespace TheConfectionRebirth.Projectiles
{
	public class CreamSolution : ModProjectile 
	{
		public ref float Progress => ref Projectile.ai[0];

		public override void SetDefaults() 
		{
			Projectile.width = 6;
			Projectile.height = 6;
			Projectile.friendly = true;
			Projectile.alpha = 255;
			Projectile.penetrate = -1;
			Projectile.extraUpdates = 2;
			Projectile.tileCollide = false;
			Projectile.ignoreWater = true;
		}

		public override bool? CanCutTiles() 
		{
			return false;
		}

		public override bool? CanDamage()
		{
			return false;
		}

		public override void AI() 
		{
			if (Projectile.timeLeft > 133)
				Projectile.timeLeft = 133;

			if (Projectile.owner == Main.myPlayer)
			{
				int size = (Projectile.ai[1] == 1f) ? 3 : 2;
				Point tileCenter = Projectile.Center.ToTileCoordinates();

				if (ConfectionModCalling.AltLibrary == null)
					WorldGen.Convert((int)(Projectile.position.X + Projectile.width / 2) / 16, (int)(Projectile.position.Y + Projectile.height / 2) / 16, ModContent.GetInstance<ConfectionBiomeConversion>().Type, 2, true, true);
				else
					ConfectionModCalling.ConfectionSolutionConvert(Projectile);
			}

			int spawnDustTreshold = 7;
			if (Projectile.ai[1] == 1f)
				spawnDustTreshold = 3;

			if (Progress > (float)spawnDustTreshold)
			{
				float dustScale = 1f;
				int dustType = ModContent.DustType<Dusts.CreamSolution>();

				if (Progress == spawnDustTreshold + 1)
					dustScale = 0.2f;
				else if (Progress == spawnDustTreshold + 2)
					dustScale = 0.4f;
				else if (Progress == spawnDustTreshold + 3)
					dustScale = 0.6f;
				else if (Progress == spawnDustTreshold + 4)
					dustScale = 0.8f;

				int dustArea = 0;
				if (Projectile.ai[1] == 1f)
				{
					dustScale *= 1.2f;
					dustArea = (int)(12f * dustScale);
				}

				Dust sprayDust = Dust.NewDustDirect(new Vector2(Projectile.position.X - dustArea, Projectile.position.Y - dustArea), Projectile.width + dustArea * 2, Projectile.height + dustArea * 2, dustType, Projectile.velocity.X * 0.4f, Projectile.velocity.Y * 0.4f, 100);
				sprayDust.noGravity = true;
				sprayDust.scale *= 1.75f * dustScale;
			}

			Progress++;
			Projectile.rotation += 0.3f * Projectile.direction;
		}
    }
}
