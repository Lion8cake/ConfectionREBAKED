using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Projectiles
{
    public class YoyoCookieYoyo : ModProjectile
    {
        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.YoyosLifeTimeMultiplier[Type] = 15f;
            ProjectileID.Sets.YoyosMaximumRange[Type] = 304f;
            ProjectileID.Sets.YoyosTopSpeed[Type] = 16.5f;
		}

        public override void SetDefaults()
        {
            Projectile.extraUpdates = 0;
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Yoyo;
            Projectile.friendly = true;
            Projectile.penetrate = -1;
            Projectile.DamageType = DamageClass.MeleeNoSpeed;
			Projectile.drawLayer = ProjectileDrawLayerID.HeldProj;
		}
	}
}
