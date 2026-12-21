using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Projectiles;

namespace TheConfectionRebirth.Buffs
{
	public class BirdnanaLightPetBuff : ModBuff
	{
		public override void SetStaticDefaults() 
		{
			Main.buffNoTimeDisplay[Type] = true;
			Main.lightPet[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) 
		{
			player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ModContent.ProjectileType<BirdnanaLightPet>());
		}
	}
}