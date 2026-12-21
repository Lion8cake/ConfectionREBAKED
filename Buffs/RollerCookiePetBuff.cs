using TheConfectionRebirth.Projectiles;
using Terraria;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Buffs
{
	public class RollerCookiePetBuff : ModBuff
	{
		public override void SetStaticDefaults() 
		{
			Main.buffNoTimeDisplay[Type] = true;
			Main.vanityPet[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) 
		{
			player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ModContent.ProjectileType<RollerCookiePet>());
		}
	}
}
