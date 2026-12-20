using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Projectiles;

namespace TheConfectionRebirth.Items.Weapons
{
	public class SugarWater : ModItem
	{
		public override void SetStaticDefaults()
		{
			Item.ResearchUnlockCount = 99;
			ItemID.Sets.SortingPriorityTerraforming[Type] = 90;
		}
	
		public override void SetDefaults()
		{
			Item.useStyle = ItemUseStyleID.Swing;
			Item.shootSpeed = 9f;
			Item.rare = ItemRarityID.Orange;
			Item.damage = 20;
			Item.shoot = ModContent.ProjectileType<SugarWaterBottle>();
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
			Item.knockBack = 3f;
			Item.UseSound = SoundID.Item1;
			Item.useAnimation = 15;
			Item.useTime = 15;
			Item.noUseGraphic = true;
			Item.noMelee = true;
			Item.value = 200;
		}
	}
}
