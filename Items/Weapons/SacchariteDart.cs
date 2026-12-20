using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Weapons
{
    public class SacchariteDart : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 99;
        }

        public override void SetDefaults()
        {

            Item.damage = 10;
            Item.DamageType = DamageClass.Ranged;
            Item.maxStack = Item.CommonMaxStack;
            Item.consumable = true;

            Item.shoot = ModContent.ProjectileType<Projectiles.SacchariteDart>();
            Item.shootSpeed = 22f;
            Item.knockBack = 4;
            Item.value = 10;
            Item.rare = ItemRarityID.Orange;
            Item.ammo = 283;
        }
    }
}