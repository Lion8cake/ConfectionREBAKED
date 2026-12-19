using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Biomes;

namespace TheConfectionRebirth.Items
{
	public class EnchantedSaccharite : ModItem
	{
		public override void SetStaticDefaults() {
			Item.ResearchUnlockCount = 3;
			ItemID.Sets.SortingPriorityMiscImportants[Type] = 12;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.rare = ItemRarityID.LightPurple;
			Item.useAnimation = 30;
			Item.useTime = 30;
			Item.useStyle = ItemUseStyleID.HoldUp;
			Item.consumable = true;
		}

		public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
		{
			itemGroup = ContentSamples.CreativeHelper.ItemGroup.BossSpawners;
		}

		public override bool CanUseItem(Player player) {
			return !NPC.AnyNPCs(NPCID.QueenSlimeBoss) && player.InModBiome<ConfectionBiome>();
		}

		public override bool? UseItem(Player player) {
			if (player.whoAmI == Main.myPlayer && player.InModBiome<ConfectionBiome>()) {
				SoundEngine.PlaySound(SoundID.Roar, player.position);

				if (Main.netMode != NetmodeID.MultiplayerClient) {
					NPC.SpawnOnPlayer(player.whoAmI, NPCID.QueenSlimeBoss);
				}
				else {
					NetMessage.SendData(MessageID.SpawnBossUseLicenseStartEvent, number: player.whoAmI, number2: NPCID.QueenSlimeBoss);
				}
			}
			return true;
		}
	}
}