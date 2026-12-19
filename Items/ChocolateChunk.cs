using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.GameContent.Creative;
using Terraria.ModLoader;
using Newtonsoft.Json.Linq;

namespace TheConfectionRebirth.Items
{
	public class ChocolateChunk : ModItem
	{
		public override void SetStaticDefaults() {
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;
		}

		public override void SetDefaults()
		{
			Item.useStyle = ItemUseStyleID.Swing;
			Item.UseSound = SoundID.Item2;
			Item.useAnimation = 20;
			Item.useTime = 20;
			Item.rare = ItemRarityID.Orange;
			Item.noMelee = true;
			Item.shoot = ModContent.ProjectileType<Projectiles.RollerCookiePet>();
			Item.value = Item.sellPrice(0, 2, 0, 0);
			Item.buffType = ModContent.BuffType<Buffs.RollerCookiePetBuff>();
		}

		public override bool? UseItem(Player player)
		{
			if (player.whoAmI == Main.myPlayer)
			{
				player.AddBuff(Item.buffType, 3600);
			}
			return true;
		}
	}
}
