using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Buffs
{
	public class DudlingPet : ModBuff
	{
		public override void SetStaticDefaults() 
		{
			Main.buffNoTimeDisplay[Type] = true;
			Main.vanityPet[Type] = true;
		}

		public override void Update(Player player, ref int buffIndex) 
		{
			player.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ModContent.ProjectileType<Projectiles.DudlingPet>());
		}
	}
}
