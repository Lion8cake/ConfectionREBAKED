using System;
using Terraria.GameContent.ItemDropRules;
using Terraria.ID;
using Terraria;
using Terraria.ModLoader;
using static Terraria.GameContent.ItemDropRules.Chains;
using static Terraria.GameContent.ItemDropRules.Conditions;
using TheConfectionRebirth.ModSupport;
using TheConfectionRebirth.Items;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.Buffs.NeapoliniteBuffs;
using Microsoft.Xna.Framework;
using Terraria.GameContent.Personalities;
using TheConfectionRebirth.Dusts;
using TheConfectionRebirth.Buffs;
using TheConfectionRebirth.Projectiles;
using Terraria.DataStructures;
using System.Collections.Generic;
using Terraria.GameContent.Events;
using Terraria.Localization;
using System.Net.Http.Headers;
using TheConfectionRebirth.Tiles;

namespace TheConfectionRebirth.NPCs
{
	public class ConfectionGlobalNPC : GlobalNPC
	{
		public override bool InstancePerEntity => true;

		public bool SacchariteLashed;
		public bool candleFire;
		public int candleFlameDelay = 0;
		public bool sacchariteAmmoDebuff;

		public override void ResetEffects(NPC npc)
		{
			if (!candleFire)
			{
				candleFlameDelay = 0;
			}
			SacchariteLashed = false;
			candleFire = false;
			sacchariteAmmoDebuff = false;

			if (npc.noTileCollide)
			{
				if (candleFire && npc.boss && Main.netMode != NetmodeID.MultiplayerClient && Collision.WetCollision(npc.position, npc.width, npc.height))
				{
					for (int k = 0; k < NPC.maxBuffs; k++)
					{
						if (npc.buffType[k] == ModContent.BuffType<HumanCandle>())
						{
							npc.DelBuff(k);
						}
					}
				}
			}
			else
			{
				if (candleFire && Main.netMode != NetmodeID.MultiplayerClient && Collision.WetCollision(npc.position, npc.width, npc.height))
				{
					for (int k = 0; k < NPC.maxBuffs; k++)
					{
						if (npc.buffType[k] == ModContent.BuffType<HumanCandle>())
						{
							npc.DelBuff(k);
						}
					}
				}
			}
		}

		public override void ModifyIncomingHit(NPC npc, ref NPC.HitModifiers modifiers)
		{
			if (SacchariteLashed)
			{
				modifiers.Defense -= 4;
			}
		}

		public override void DrawEffects(NPC npc, ref Color drawColor)
		{
			if (SacchariteLashed)
			{
				if (Main.rand.NextBool(4))
				{
					Dust.NewDust(npc.Center + new Vector2(Main.rand.NextFloat(-(npc.width / 2), npc.width / 2), Main.rand.NextFloat(-(npc.height / 2), npc.height / 2)), 10, 10, ModContent.DustType<SacchariteDust>());
				}
			}
			if (candleFire && candleFlameDelay <= 0)
			{
				if (Main.rand.Next(4) < 3)
				{
					Dust dust = Dust.NewDustDirect(new Vector2(npc.position.X - 2f, npc.position.Y - 2f), npc.width + 4, npc.height + 4, DustID.Torch, npc.velocity.X * 0.4f, npc.velocity.Y * 0.4f, 100, default(Color), 3.5f);
					dust.noGravity = true;
					dust.velocity *= 1.8f;
					dust.velocity.Y -= 0.5f;
					if (Main.rand.NextBool(4))
					{
						dust.noGravity = false;
						dust.scale *= 0.5f;
					}
				}
				Lighting.AddLight((int)(npc.position.X / 16f), (int)(npc.position.Y / 16f + 1f), 1f, 0.3f, 0.1f);
			}
		}

		public override void UpdateLifeRegen(NPC npc, ref int damage)
		{
			if (candleFire && candleFlameDelay <= 0)
			{
				if (npc.lifeRegen > 0)
				{
					npc.lifeRegen = 0;
				}
				npc.lifeRegen -= 8;
			}
			if (npc.oiled && candleFire && candleFlameDelay <= 0)
			{
				if (npc.lifeRegen > 0)
				{
					npc.lifeRegen = 0;
				}
				npc.lifeRegen -= 50;
				if (damage < 10)
				{
					damage = 10;
				}
			}
			if (sacchariteAmmoDebuff)
			{
				if (npc.lifeRegen > 0)
				{
					npc.lifeRegen = 0;
				}

				int count = 0;
				for (int i = 0; i < 1000; i++)
				{
					Projectile projectile = Main.projectile[i];
					if (projectile.active && (projectile.type == ModContent.ProjectileType<SacchariteArrow>() || projectile.type == ModContent.ProjectileType<SacchariteBullet>()) && projectile.ai[1] == npc.whoAmI)
					{
						count++;
					}
				}

				float count2 = count * 0.2f;
				npc.lifeRegen -= (int)(count2 * 4 * 20);
				if (damage < count2 * 20)
				{
					damage = (int)(count2 * 20);
				}
			}
		}

		public override void EditSpawnRate(Player player, ref int spawnRate, ref int maxSpawns)
		{
			if (player.InModBiome(ModContent.GetInstance<ConfectionBiome>()) && (double)player.position.Y > Main.rockLayer * 16.0 + (double)NPC.sHeight)
			{
				spawnRate = (int)((double)spawnRate * 0.65);
				maxSpawns = (int)((float)maxSpawns * 1.3f);
			}
		}

		public override void EditSpawnPool(IDictionary<int, float> pool, NPC.Spawner spawner)
		{
			SpawnAnConfectionNPC(spawner, 0, out bool doVanillaSpawns);
			if (!doVanillaSpawns)
			{
				if (pool.ContainsKey(0))
				{
					pool[0] = 0f;
				}
			}
		}

		/// <summary>
		/// Used to repeat less code and to have all the spawn conditions in 1 place, this is to get as close as possible to vanilla spawning
		/// </summary>
		/// <param name="spawnInfo"></param>
		/// <param name="npcType"></param>
		/// <returns></returns>
		public static float SpawnAnConfectionNPC(NPC.Spawner spawner, int npcType)
		{
			return SpawnAnConfectionNPC(spawner, npcType, out _);
		}

		/// <summary>
		/// Used to repeat less code and to have all the spawn conditions in 1 place, this is to get as close as possible to vanilla spawning
		/// </summary>
		/// <param name="spawnInfo"></param>
		/// <param name="npcType"></param>
		/// <param name="blockVanillaSpawn"></param>
		/// <returns></returns>
		public static float SpawnAnConfectionNPC(NPC.Spawner spawner, int npcType, out bool doVanillaSpawn)
		{
			// TODO: Test when done to see if current spawns actually spawn and vanilla spawns are blocked
			// Current NPCs that do not spawn but call this method:
			// Chocolate Bunny
			// Chocolate Frog
			// Crazy Cone
			// Creamsand Witch
			// Dudley
			// Foamin' Float
			// Gummy Worm
			// Icecream Gal
			// Icecreamer
			// Prickster
			// Wild Willy
			// Unfirm...?
			//
			// based on the Terraria.NPC.Spawner.SpawnAnNPC method, use that as a guide to implement certain NPCs
			// Also make sure to optimise conditions

			doVanillaSpawn = true;

			if (spawner.ZoneTowerNebula)
			{
			}
			else if (spawner.ZoneTowerVortex)
			{
			}
			else if (spawner.ZoneTowerStardust)
			{
			}
			else if (spawner.ZoneTowerSolar)
			{
			}
			else if (spawner.skyMob)
			{
			}
			else if (spawner.invaders)
			{
			}
			else if (spawner.SpawnWallType == WallID.LivingWoodUnsafe && !Main.remixWorld)
			{
			}
			else if ((Main.tile[spawner.SpawnTileX, spawner.SpawnTileY].WallType == WallID.SpiderUnsafe || spawner.spawnSpider) && spawner.CheckToSpawnSpider(spawner.SpawnTileX, spawner.SpawnTileY))
			{
			}
			else if ((NPC.Spawner.SpawnTileOrAboveHasAnyWallInSet(spawner.SpawnTileX, spawner.SpawnTileY, WallID.Sets.AllowsUndergroundDesertEnemiesToSpawn) || spawner.spawnUndergroundDesert) && WorldGen.checkUnderground(spawner.SpawnTileX, spawner.SpawnTileY))
			{
				if (Main.hardMode && Main.rand.Next(5) != 0)
				{
					List<int> list = new List<int>();
					
					if (spawner.ZoneCorrupt)
					{
						list.Add(NPCID.DesertGhoulCorruption);
						list.Add(NPCID.DesertGhoulCorruption);
					}
					if (spawner.ZoneCrimson)
					{
						list.Add(NPCID.DesertGhoulCrimson);
						list.Add(NPCID.DesertGhoulCrimson);
					}
					if (spawner.ZoneHallow)
					{
						list.Add(NPCID.DesertGhoulHallow);
						list.Add(NPCID.DesertGhoulHallow);
					}
					if (spawner.Player.InModBiome<ConfectionBiome>())
					{
						list.Add(ModContent.NPCType<SugarGhoul>());
						list.Add(ModContent.NPCType<SugarGhoul>());
					}
					if (list.Count == 0)
					{
						list.Add(NPCID.DesertGhoul);
						list.Add(NPCID.DesertGhoul);
					}
					if (spawner.ZoneCorrupt || spawner.ZoneCrimson)
					{
						list.Add(NPCID.DesertDjinn);
						list.Add(NPCID.DesertLamiaDark);
					}
					else
					{
						list.Add(NPCID.DesertScorpionWalk);
						list.Add(NPCID.DesertLamiaLight);
					}
					list.Add(NPCID.DesertBeast);
					int type = Utils.SelectRandom(Main.rand, list.ToArray());
					float spawnChance = 0f;
					if (type >= NPCID.Count)
					{
						doVanillaSpawn = false;
					}
					if (type == npcType)
					{
						spawnChance = 1f;
					}
					list.Clear();
					return spawnChance;
				}
			}
			else if ((!spawner.spawnFriendly || (!NPC.savedAngler && !NPC.AnyNPCs(376))) && spawner.waterTile && spawner.isOcean)
			{
			}
			else if (!spawner.waterTile && !NPC.savedAngler && !NPC.AnyNPCs(376) && (spawner.SpawnTileX < WorldGen.beachDistance || spawner.SpawnTileX > Main.maxTilesX - WorldGen.beachDistance) && Main.tileSand[spawner.SpawnTileType] && ((double)spawner.SpawnTileY < Main.worldSurface || Main.remixWorld))
			{
			}
			else if (spawner.spawnFriendly)
			{
			}
			else if (spawner.ZoneDungeon)
			{
			}
			else if (spawner.ZoneMeteor)
			{
			}
			else
			{
				if (DD2Event.Ongoing && spawner.ZoneOldOneArmy)
				{
					return 0f;
				}
				if ((Main.remixWorld || (double)spawner.SpawnTileY <= Main.worldSurface) && !Main.dayTime && Main.snowMoon)
				{
				}
				else if ((Main.remixWorld || (double)spawner.SpawnTileY <= Main.worldSurface) && !Main.dayTime && Main.pumpkinMoon)
				{
				}
				else if (((double)spawner.SpawnTileY <= Main.worldSurface || (Main.remixWorld && (double)spawner.SpawnTileY > Main.rockLayer)) && Main.dayTime && Main.eclipse)
				{
				}
				else if (spawner.CheckToSpawnUndergroundFairy(spawner.SpawnTileX, spawner.SpawnTileY))
				{
				}
				else if (Main.hardMode && spawner.SpawnTileType == TileID.MushroomGrass && spawner.waterTile)
				{
				}
				else if (Main.hardMode && (double)spawner.SpawnTileY > Main.worldSurface && spawner.RollLuck(Main.tenthAnniversaryWorld ? 50 : 75) == 0)
				{
					if (spawner.Player.InModBiome<ConfectionBiome>() && !NPC.AnyNPCs(ModContent.NPCType<BigMimicConfection>()))
					{
						doVanillaSpawn = false;
						if (Main.rand.Next(2) == 0  && npcType == ModContent.NPCType<BigMimicConfection>())
							return 1f;
					}
				}
				else if (((spawner.SpawnTileType == TileID.LihzahrdBrick || spawner.SpawnTileType == TileID.WoodenSpikes) && spawner.ZoneLihzhardTemple) || (Main.remixWorld && spawner.ZoneLihzhardTemple))
				{
				}
				else if (Sandstorm.Happening && spawner.ZoneSandstorm && TileID.Sets.Conversion.Sand[spawner.SpawnTileType] && NPC.Spawner.Spawning_SandstoneCheck(spawner.SpawnTileX, spawner.SpawnTileY))
				{
					if (!NPC.downedBoss1 && !Main.hardMode)
					{
					}
					else if (Main.hardMode && !spawner.noWorms && Main.rand.Next(2) == 0)
					{
						if (ConfectionIDs.Sets.Confection[spawner.SpawnTileType])
						{
							doVanillaSpawn = false;
							if (npcType == ModContent.NPCType<SacchariteSharpnose>())
							{
								return 1f;
							}
						}
					}
				}
				else if (((Main.hardMode && spawner.underGround) || (Main.remixWorld && Main.rand.Next(2) == 0)) && !spawner.waterTile && (spawner.SpawnTileType == ModContent.TileType<Creamsand>() || spawner.SpawnTileType == ModContent.TileType<Creamstone>() || spawner.SpawnTileType == ModContent.TileType<CreamGrass>() || spawner.SpawnTileType == ModContent.TileType<OrangeIce>()))
				{
					doVanillaSpawn = false;
					if (NPC.downedPlantBoss && (Main.remixWorld || (!Main.dayTime && Main.time < 16200.0)) && spawner.surfaceSpawn && spawner.RollLuck(10) == 0 && !NPC.AnyNPCs(ModContent.NPCType<RoyalCherryBug>()))
					{
						if (npcType == ModContent.NPCType<RoyalCherryBug>())
						{
							return 1f;
						}
					}
					else if (spawner.raining && !NPC.AnyNPCs(ModContent.NPCType<SherbetSlime>()) && spawner.RollLuck(10) == 0)
					{
						if (npcType == ModContent.NPCType<SherbetSlime>())
						{
							return 1f;
						}
					}
					else if (!Main.dayTime && Main.rand.Next(2) == 0)
					{
						if (npcType == ModContent.NPCType<Meowzer>())
						{
							return 1f;
						}
					}
					else if (Main.rand.Next(10) == 0 || (spawner.ZoneWaterCandle && Main.rand.Next(10) == 0))
					{
						if (npcType == ModContent.NPCType<Rollercookie>())
						{
							return 1f;
						}
					}
					else
					{
						if (npcType == ModContent.NPCType<Sprinkler>() || npcType == ModContent.NPCType<Sprinkling>())
						{
							return 1f;
						}
					}
				}
				else if ((spawner.SpawnTileType == TileID.Crimtane && spawner.ZoneCrimson) || spawner.SpawnTileType == TileID.CrimsonGrass || spawner.SpawnTileType == TileID.FleshIce || spawner.SpawnTileType == TileID.Crimstone || spawner.SpawnTileType == TileID.Crimsand || spawner.SpawnTileType == TileID.CrimsonJungleGrass || (Main.remixWorld && spawner.SpawnTileType == TileID.FleshBlock))
				{
				}
				else if ((spawner.SpawnTileType == TileID.Demonite && spawner.ZoneCorrupt) || spawner.SpawnTileType == TileID.CorruptGrass || spawner.SpawnTileType == TileID.Ebonstone || spawner.SpawnTileType == TileID.Ebonsand || spawner.SpawnTileType == TileID.CorruptIce || spawner.SpawnTileType == TileID.CorruptJungleGrass || (Main.remixWorld && spawner.SpawnTileType == TileID.LesionBlock))
				{
				}
				else if (spawner.surfaceSpawn)
				{
					bool flag17 = (float)Math.Abs(spawner.SpawnTileX - Main.maxTilesX / 2) / (float)(Main.maxTilesX / 2) > 0.33f;
					if (flag17 && NPC.AnyDanger())
					{
						flag17 = false;
					}
					if (!spawner.ZoneGraveyard && Main.dayTime)
					{
						int num45 = Math.Abs(spawner.SpawnTileX - Main.spawnTileX);
						if (!spawner.waterTile && num45 < Main.maxTilesX / 2 && Main.rand.Next(15) == 0 && (spawner.SpawnTileType == ModContent.TileType<CreamGrass>() || spawner.SpawnTileType == ModContent.TileType<GolfGrassConfected>() || spawner.SpawnTileType == ModContent.TileType<CreamBlock>()))
						{
							if (spawner.SpawnTileType == TileID.SnowBlock || spawner.SpawnTileType == TileID.IceBlock)
							{
							}
							else if (!NPC.TooWindyForButterflies && !spawner.raining && Main.dayTime && Main.rand.Next(NPC.butterflyChance) == 0 && spawner.surfaceSpawn)
							{
								doVanillaSpawn = false;
								if (npcType == ModContent.NPCType<GrumbleBee>())
								{
									return 1f;
								}
							}
						}
						else if (!spawner.waterTile && num45 < Main.maxTilesX / 3 && Main.dayTime && Main.time < 18000.0 && (spawner.SpawnTileType == ModContent.TileType<CreamGrass>() || spawner.SpawnTileType == ModContent.TileType<GolfGrassConfected>()) && Main.rand.Next(4) == 0 && (double)spawner.SpawnTileY <= Main.worldSurface && NPC.CountNPCS(ModContent.NPCType<Pip>()) + NPC.CountNPCS(ModContent.NPCType<Birdnana>()) < 6)
						{
							doVanillaSpawn = false;
							if (npcType == ModContent.NPCType<Pip>() || npcType == ModContent.NPCType<Birdnana>())
							{
								return 1f;
							}
						}
						else if (!spawner.waterTile && num45 < Main.maxTilesX / 3 && Main.rand.Next(15) == 0 && (spawner.SpawnTileType == ModContent.TileType<CreamGrass>() || spawner.SpawnTileType == ModContent.TileType<GolfGrassConfected>() || spawner.SpawnTileType == ModContent.TileType<CreamBlock>()))
						{
							doVanillaSpawn = false;
							if (npcType == ModContent.NPCType<Pip>() || npcType == ModContent.NPCType<Birdnana>())
							{
								return 1f;
							}
						}
						else if (!spawner.SafeRangeX && spawner.SpawnTileType == TileID.Sand && (spawner.SpawnTileX < WorldGen.beachDistance || spawner.SpawnTileX > Main.maxTilesX - WorldGen.beachDistance))
						{
						}
						else if (spawner.SpawnTileType == TileID.Sand && !spawner.waterTile)
						{
						}
						else if (!spawner.waterTile)
						{
						}
						return 0f;
					}
					if (!spawner.ZoneGraveyard && !NPC.TooWindyForButterflies && (spawner.SpawnTileType == ModContent.TileType<CreamGrass>() || spawner.SpawnTileType == ModContent.TileType<GolfGrassConfected>()) && !spawner.raining && Main.rand.Next(NPC.fireFlyChance) == 0 && (double)spawner.SpawnTileY <= Main.worldSurface)
					{
						if (spawner.SpawnTileType == ModContent.TileType<CreamGrass>())
						{
							if (npcType == ModContent.NPCType<CherryBug>())
							{
								return 1f;
							}
						}
						return 0f;
					}
				}
				else if (spawner.underGround)
				{
				}
				else if (spawner.SpawnTileY > Main.maxTilesY - 190)
				{
				}
				else if (spawner.CheckToSpawnRockGolem(spawner.SpawnTileX, spawner.SpawnTileY, spawner.SpawnTileType))
				{
				}
				else if (!spawner.noWorms && Main.rand.Next(100) == 0 && spawner.Player.InModBiome<ConfectionBiome>())
				{
					if (Main.hardMode)
					{
						doVanillaSpawn = false;
						if (ModContent.NPCType<GummyWyrmHead>() == npcType)
						{
							return 1f;
						}
					}
				}
				else if (Main.hardMode && (spawner.Player.InModBiome<ConfectionBiome>() & (Main.rand.Next(2) == 0)))
				{
					doVanillaSpawn = false;
					if (npcType == ModContent.NPCType<ParfaitSlime>())
					{
						return 1f;
					}
				}
			}
			return 0f;
		}

		public override void OnSpawn(NPC npc, IEntitySource source)
		{
			if (TheConfectionRebirth.easter)
			{
				if (npc.type == NPCID.Bunny)
				{
					npc.Transform(ModContent.NPCType<ChocolateBunny>());
				}
				else if (npc.type == NPCID.Frog)
				{
					npc.Transform(ModContent.NPCType<ChocolateFrog>());
				}
			}
			if (npc.type == NPCID.SandShark)
			{
				if (ConfectionIDs.Sets.Confection[Main.tile[(int)((npc.position.X - 8) / 16), (int)(npc.position.Y / 16)].TileType])
				{
					npc.Transform(ModContent.NPCType<SacchariteSharpnose>());
				}
			}
		}

		public override bool PreAI(NPC npc)
		{
			if (candleFire && Main.rand.NextBool(200))
			{
				candleFlameDelay = Main.rand.Next(40, 100);
			}
			if (candleFlameDelay > 0)
			{
				candleFlameDelay--;
			}
			return true;
		}

		public override void SetStaticDefaults()
		{
			var nurseHappiness = NPCHappiness.Get(NPCID.Nurse);
			var wizardHappiness = NPCHappiness.Get(NPCID.Wizard);
			var partygirlHappiness = NPCHappiness.Get(NPCID.PartyGirl);
			var tavernkeepHappiness = NPCHappiness.Get(NPCID.DD2Bartender);

			var clothierHappiness = NPCHappiness.Get(NPCID.Clothier);
			var witchdoctorHappiness = NPCHappiness.Get(NPCID.WitchDoctor);
			var taxcollectorHappiness = NPCHappiness.Get(NPCID.TaxCollector);

			nurseHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Like);
			wizardHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Like);
			partygirlHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Like);
			tavernkeepHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Like);

			clothierHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Dislike);
			witchdoctorHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Dislike);
			taxcollectorHappiness.SetBiomeAffection<ConfectionBiome>(AffectionLevel.Dislike);
		}

		#region Global Drop Conditions
		public class SoulOfDelight : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				if (SoulOfWhateverConditionCanDrop(info))
				{
					return info.player.InModBiome<ConfectionBiome>();
				}
				return false;
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return Language.GetTextValue("Mods.TheConfectionRebirth.Bestiary_ItemDropConditions.SoulOfDelight");
			}
		}

		public class SoulOfNightCorrupt : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				if (SoulOfWhateverConditionCanDrop(info))
				{
					return info.player.ZoneCorrupt;
				}
				return false;
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return Language.GetTextValue("Mods.TheConfectionRebirth.Bestiary_ItemDropConditions.SoulOfSpite");
			}
		}

		public class SoulOfSpite : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				if (SoulOfWhateverConditionCanDrop(info))
				{
					return info.player.ZoneCrimson;
				}
				return false;
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return Language.GetTextValue("Mods.TheConfectionRebirth.Bestiary_ItemDropConditions.SoulOfNight");
			}
		}

		public class ConfectionKeyCondition : IItemDropRuleCondition, IProvideItemConditionDescription
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				if (info.npc.value > 0f && Main.hardMode && !info.IsInSimulation)
				{
					return info.player.InModBiome<ConfectionBiome>();
				}
				return false;
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return Language.GetTextValue("Mods.TheConfectionRebirth.Bestiary_ItemDropConditions.ConfectionKeyCondition");
			}
		}
		#endregion

		#region ConfectionDropRule
		public class ConfectionDropRule : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				return ConfectionWorldGeneration.confection;
			}

			public bool CanShowItemDropInUI()
			{
				return false;
			}

			public string GetConditionDescription()
			{
				return null;
			}
		}
		#endregion

		#region HallowDropRule
		public class HallowDropRule : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				return !ConfectionWorldGeneration.confection;
			}

			public bool CanShowItemDropInUI()
			{
				return false;
			}

			public string GetConditionDescription()
			{
				return null;
			}
		}

		#endregion

		#region 50/50
		public class oneInTwo : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				return Main.rand.NextBool(2);
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return null;
			}
		}
		#endregion

		#region notexpertordrunk
		public class NotDrunkandExpert : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				return (!Main.drunkWorld || !ConfectionModCalling.FargoBoBW) && !Main.expertMode;
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return null;
			}
		}
		#endregion

		#region drunkactive
		public class DrunkWorldIsActive : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				ConfectionModCalling.UpdateFargoBoBW();
				return (Main.drunkWorld || ConfectionModCalling.FargoBoBW);
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return null;
			}
		}
		#endregion

		#region NotDrunkActive
		public class DrunkWorldIsNotActive : IItemDropRuleCondition
		{
			public bool CanDrop(DropAttemptInfo info)
			{
				ConfectionModCalling.UpdateFargoBoBW();
				return (!Main.drunkWorld || !ConfectionModCalling.FargoBoBW);
			}

			public bool CanShowItemDropInUI()
			{
				return true;
			}

			public string GetConditionDescription()
			{
				return null;
			}
		}
		#endregion

		public override void ModifyGlobalLoot(GlobalLoot globalLoot)
		{
			globalLoot.Add(new ItemDropWithConditionRule(ModContent.ItemType<SoulofDelight>(), 5, 1, 1, new SoulOfDelight()));
			globalLoot.Add(new ItemDropWithConditionRule(ModContent.ItemType<SoulofSpite>(), 5, 1, 1, new SoulOfSpite()));
			globalLoot.Add(new ItemDropWithConditionRule(ItemID.SoulofNight, 5, 1, 1, new SoulOfNightCorrupt()));
			globalLoot.Add(new ItemDropWithConditionRule(ModContent.ItemType<ConfectionBiomeKey>(), 2500, 1, 1, new ConfectionKeyCondition()));

			globalLoot.RemoveWhere(
				rule => rule is ItemDropWithConditionRule drop
					&& drop.itemId == ItemID.SoulofNight
					&& drop.condition is SoulOfNight
			);
		}

		public override void ModifyNPCLoot(NPC npc, NPCLoot npcLoot)
		{
			if (npc.type == NPCID.Retinazer || npc.type == NPCID.Spazmatism)
			{
				try
				{
					IItemDropRule obj9 = npcLoot.Get(false).Find(delegate (IItemDropRule rule) {
						LeadingConditionRule val19 = (LeadingConditionRule)(object)((rule is LeadingConditionRule) ? rule : null);
						return val19 != null && val19.condition is MissingTwin;
					});
					LeadingConditionRule LCR_LTS = (LeadingConditionRule)(object)((obj9 is LeadingConditionRule) ? obj9 : null);
					if (LCR_LTS != null)
					{
						IItemDropRule ruleToChain2 = LCR_LTS.ChainedRules.Find(delegate (IItemDropRuleChainAttempt chainAttempt) {
							TryIfSucceeded val17 = (TryIfSucceeded)(object)((chainAttempt is TryIfSucceeded) ? chainAttempt : null);
							if (val17 != null)
							{
								IItemDropRule ruleToChain7 = val17.RuleToChain;
								LeadingConditionRule val18 = (LeadingConditionRule)(object)((ruleToChain7 is LeadingConditionRule) ? ruleToChain7 : null);
								if (val18 != null)
								{
									return val18.condition is NotExpert;
								}
							}
							return false;
						}).RuleToChain;
						LeadingConditionRule LCR_NotExpert10 = (LeadingConditionRule)(object)((ruleToChain2 is LeadingConditionRule) ? ruleToChain2 : null);
						if (LCR_NotExpert10 != null)
						{
							LCR_NotExpert10.ChainedRules.RemoveAll(delegate (IItemDropRuleChainAttempt chainAttempt) {
								TryIfSucceeded val15 = (TryIfSucceeded)(object)((chainAttempt is TryIfSucceeded) ? chainAttempt : null);
								if (val15 != null)
								{
									IItemDropRule ruleToChain6 = val15.RuleToChain;
									CommonDrop val16 = (CommonDrop)(object)((ruleToChain6 is CommonDrop) ? ruleToChain6 : null);
									if (val16 != null)
									{
										return val16.itemId == ItemID.HallowedBar;
									}
								}
								return false;
							});
						}
					}
				}
				catch (ArgumentNullException)
				{
				}
			}

			if (npc.type == NPCID.Gastropod)
			{
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.ShellBlock> (), 2, 15, 25));
			}

			if (npc.type == NPCID.BloodMummy)
			{
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CanofMeat>(), 10));
			}
			if (npc.type == NPCID.DesertGhoulCrimson)
			{
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CanofMeat>(), 15));
			}
			if (npc.type == NPCID.SandsharkCrimson)
			{
				npcLoot.Add(ItemDropRule.Common(ModContent.ItemType<CanofMeat>(), 25));
			}

			var entries = npcLoot.Get(false);
			if (npc.type == NPCID.WallofFlesh && ConfectionModCalling.AltLibrary == null)
			{
				foreach (var entry in entries)
				{
					if (entry is ItemDropWithConditionRule rule && rule.itemId == ItemID.Pwnhammer)
					{
						npcLoot.Remove(rule);
						break;
					}
				}

				DrunkWorldIsNotActive NotDrunkWorld = new DrunkWorldIsNotActive();
				DrunkWorldIsActive DrunkWorld = new DrunkWorldIsActive();

				LeadingConditionRule ConfectionHammer = new LeadingConditionRule(new ConfectionDropRule());
				ConfectionHammer.OnSuccess(ItemDropRule.ByCondition(NotDrunkWorld, ModContent.ItemType<Items.Weapons.GrandSlammer>()));
				npcLoot.Add(ConfectionHammer);

				LeadingConditionRule HallowHammer = new LeadingConditionRule(new HallowDropRule());
				HallowHammer.OnSuccess(ItemDropRule.ByCondition(NotDrunkWorld, ItemID.Pwnhammer));
				npcLoot.Add(HallowHammer);

				LeadingConditionRule fiftyfifty = new LeadingConditionRule(new oneInTwo());
				fiftyfifty.OnSuccess(ItemDropRule.ByCondition(DrunkWorld, ModContent.ItemType<Items.Weapons.GrandSlammer>()));
				fiftyfifty.OnFailedConditions(ItemDropRule.ByCondition(DrunkWorld, ItemID.Pwnhammer));
				npcLoot.Add(fiftyfifty);

			}

			if (npc.type == NPCID.TheDestroyer || npc.type == NPCID.SkeletronPrime)
			{
				npcLoot.RemoveWhere(
				rule => rule is ItemDropWithConditionRule drop
					&& drop.itemId == ItemID.HallowedBar
				);
			}

			if (npc.type == NPCID.TheDestroyer || npc.type == NPCID.SkeletronPrime)
			{
				NotDrunkandExpert ExpertDrunkmode = new NotDrunkandExpert();
				NotExpert Expertmode = new NotExpert();

				LeadingConditionRule ConfectionCondition = new LeadingConditionRule(new ConfectionDropRule());
				ConfectionCondition.OnSuccess(ItemDropRule.ByCondition(ExpertDrunkmode, ModContent.ItemType<Items.Placeable.NeapoliniteOre>(), 1, 15 * 5, 30 * 5));
				npcLoot.Add(ConfectionCondition);

				LeadingConditionRule HallowCondition = new LeadingConditionRule(new HallowDropRule());
				HallowCondition.OnSuccess(ItemDropRule.ByCondition(ExpertDrunkmode, ModContent.ItemType<Items.Placeable.HallowedOre>(), 1, 15 * 5, 30 * 5));
				npcLoot.Add(HallowCondition);

				LeadingConditionRule DrunkCondition = new LeadingConditionRule(new DrunkWorldIsActive());
				DrunkCondition.OnSuccess(ItemDropRule.ByCondition(Expertmode, ModContent.ItemType<Items.Placeable.HallowedOre>(), 1, 8 * 5, 15 * 5));
				ConfectionCondition.OnSuccess(ItemDropRule.ByCondition(Expertmode, ModContent.ItemType<Items.Placeable.NeapoliniteOre>(), 1, 8 * 5, 15 * 5));
				npcLoot.Add(DrunkCondition);
			}
			if (npc.type == NPCID.BloodMummy || npc.type == NPCID.DesertGhoulCrimson || npc.type == NPCID.SandsharkCrimson)
			{
				npcLoot.Remove(FindDarkShard(npcLoot));
			}
		}

		private static CommonDrop FindDarkShard(NPCLoot loot)
		{
			foreach (IItemDropRule item in loot.Get(false))
			{
				CommonDrop c = (CommonDrop)(object)((item is CommonDrop) ? item : null);
				if (c != null && c.itemId == ItemID.DarkShard)
				{
					return c;
				}
			}
			return null;
		}

		// TODO: check to see if this code is nessisary anymore, whip tag damage has been completely reworked

		//public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		//{
		//	if (Main.player[projectile.owner].HasBuff(ModContent.BuffType<VanillaValorV>()) && !ConfectionIDs.Sets.IsEnemyVanillaCritImmune[npc.type])
		//	{
		//		modifiers.HideCombatText();
		//		modifiers.Defense *= 0;
		//	}

		//	if (!projectile.npcProj && !projectile.trap && projectile.IsMinionOrSentryRelated)
		//	{
		//		float projTagMultiplier = ProjectileID.Sets.SummonTagDamageMultiplier[projectile.type];
		//		if (npc.HasBuff<SacchariteLashTagDamage>())
		//		{
		//			modifiers.FlatBonusDamage += 10 * projTagMultiplier;
		//		}
		//		if (npc.HasBuff<GummyWormWhipTagDamage>())
		//		{
		//			modifiers.FlatBonusDamage += 8 * projTagMultiplier;
		//		}
		//	}
		//}

		public override void ModifyHitByItem(NPC npc, Player player, Item item, ref NPC.HitModifiers modifiers)
		{
			if (player.HasBuff(ModContent.BuffType<VanillaValorV>()) && !ConfectionIDs.Sets.IsEnemyVanillaCritImmune[npc.type])
			{
				modifiers.HideCombatText();
				modifiers.Defense *= 0;
			}
		}

		public override void ModifyHitByProjectile(NPC npc, Projectile projectile, ref NPC.HitModifiers modifiers)
		{
			Player player = Main.player[projectile.owner];
			if (player.active && player.HasBuff(ModContent.BuffType<VanillaValorV>()) && !ConfectionIDs.Sets.IsEnemyVanillaCritImmune[npc.type])
			{
				modifiers.HideCombatText();
				modifiers.Defense *= 0;
			}
		}

		public override void OnHitByItem(NPC npc, Player player, Item item, NPC.HitInfo hit, int damageDone)
		{
			if (!ConfectionIDs.Sets.IsEnemyVanillaCritImmune[npc.type] && player.HasBuff(ModContent.BuffType<VanillaValorV>()))
			{
				if (hit.Crit)
				{
					Color vanillaColor = new(230, 196, 125);
					CombatText.NewText(new Rectangle((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height), vanillaColor, hit.Damage, true);
				}
				else
				{
					HitText(npc, hit);
				}
			}
		}

		public override void OnHitByProjectile(NPC npc, Projectile projectile, NPC.HitInfo hit, int damageDone)
		{
			if (!ConfectionIDs.Sets.IsEnemyVanillaCritImmune[npc.type] && Main.player[projectile.owner].HasBuff(ModContent.BuffType<VanillaValorV>()))
			{
				if (hit.Crit)
				{
					Color vanillaColor = new(230, 196, 125);
					CombatText.NewText(new Rectangle((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height), vanillaColor, hit.Damage, true);
				}
				else
				{
					HitText(npc, hit);
				}
			}
		}

		private static void HitText(NPC npc, NPC.HitInfo hit)
		{
			double num = hit.Damage;
			bool crit = hit.Crit;
			if (hit.InstantKill)
			{
				num = ((npc.realLife > 0) ? Main.npc[npc.realLife].life : npc.life);
			}
			if (!hit.InstantKill && npc.lifeMax > 1 && !npc.HideStrikeDamage)
			{
				if (npc.friendly)
				{
					Color color = (crit ? CombatText.DamagedFriendlyCrit : CombatText.DamagedFriendly);
					CombatText.NewText(new Rectangle((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height), color, (int)num, crit);
				}
				else
				{
					Color color2 = (crit ? CombatText.DamagedHostileCrit : CombatText.DamagedHostile);
					CombatText.NewText(new Rectangle((int)npc.position.X, (int)npc.position.Y, npc.width, npc.height), color2, (int)num, crit);
				}
			}
		}

		public static Condition InConfection = new("Mods.TheConfectionRebirth.InConfection", () => Main.LocalPlayer.InModBiome<ConfectionBiome>());
		public static Condition NotInConfection = new("Mods.TheConfectionRebirth.NotInConfection", () => !Main.LocalPlayer.InModBiome<ConfectionBiome>());

		public static Condition confectionworld = new("Mods.TheConfectionRebirth.TheConfection", () => ConfectionWorldGeneration.confection);

		public static Condition hallowworld = new("Mods.TheConfectionRebirth.TheHallow", () => !ConfectionWorldGeneration.confection);

		public static Condition paintingNotCondition = new("Mods.TheConfectionRebirth.NotInSeveralBiomes", () => (!Main.LocalPlayer.ZoneJungle && !Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneSnow && !Main.bloodMoon));

		public override void ModifyShop(NPCShop shop)
		{
			if (shop.NpcType == NPCID.Dryad)
			{
				shop.InsertAfter(ItemID.HallowedGrassEcho, ModContent.ItemType<Items.Placeable.CreamgrassWall>(), Condition.Hardmode, confectionworld);
				shop.InsertAfter(ItemID.HallowedSeeds, ModContent.ItemType<Items.Placeable.CreamBeans>(), Condition.Hardmode, confectionworld, Condition.NotInGraveyard);
				shop.InsertAfter(ItemID.HallowedSeeds, ModContent.ItemType<Items.Placeable.CreamBeans>(), Condition.Hardmode, hallowworld, Condition.InGraveyard);
				shop.InsertAfter(ItemID.HallowedSeeds, ItemID.HallowedSeeds, Condition.Hardmode, confectionworld, Condition.InGraveyard);

				shop.InsertAfter(ItemID.PottedHallowCedar, ModContent.ItemType<Items.Placeable.PottedConfectionCedar>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseFull);
				shop.InsertAfter(ItemID.PottedHallowCedar, ModContent.ItemType<Items.Placeable.PottedConfectionCedar>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseWaningGibbous);
				shop.InsertAfter(ItemID.PottedHallowTree, ModContent.ItemType<Items.Placeable.PottedConfectionTree>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseThirdQuarter);
				shop.InsertAfter(ItemID.PottedHallowTree, ModContent.ItemType<Items.Placeable.PottedConfectionTree>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseWaningCrescent);
				shop.InsertAfter(ItemID.PottedHallowPalm, ModContent.ItemType<Items.Placeable.PottedConfectionPalm>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseNew);
				shop.InsertAfter(ItemID.PottedHallowPalm, ModContent.ItemType<Items.Placeable.PottedConfectionPalm>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseWaxingCrescent);
				shop.InsertAfter(ItemID.PottedHallowBamboo, ModContent.ItemType<Items.Placeable.PottedConfectionBamboo>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseFirstQuarter);
				shop.InsertAfter(ItemID.PottedHallowBamboo, ModContent.ItemType<Items.Placeable.PottedConfectionBamboo>(), Condition.Hardmode, confectionworld, Condition.MoonPhaseWaxingGibbous);

				if (shop.TryGetEntry(ItemID.HallowedGrassEcho, out NPCShop.Entry entry))
				{
					entry.AddCondition(hallowworld);
				}
				if (shop.TryGetEntry(ItemID.HallowedSeeds, out NPCShop.Entry entry2))
				{
					entry2.AddCondition(hallowworld);
				}

				if (shop.TryGetEntry(ItemID.PottedHallowCedar, out NPCShop.Entry entry4))
				{
					entry4.AddCondition(hallowworld);
				}
				if (shop.TryGetEntry(ItemID.PottedHallowTree, out NPCShop.Entry entry5))
				{
					entry5.AddCondition(hallowworld);
				}
				if (shop.TryGetEntry(ItemID.PottedHallowPalm, out NPCShop.Entry entry6))
				{
					entry6.AddCondition(hallowworld);
				}
				if (shop.TryGetEntry(ItemID.PottedHallowBamboo, out NPCShop.Entry entry7))
				{
					entry7.AddCondition(hallowworld);
				}
			}
			if (shop.NpcType == NPCID.Steampunker)
			{
				shop.InsertAfter(ItemID.BlueSolution, ModContent.ItemType<Items.CreamSolution>(), Condition.Hardmode, InConfection, Condition.NotInGraveyard);
				shop.InsertAfter(ItemID.BlueSolution, ModContent.ItemType<Items.CreamSolution>(), Condition.Hardmode, Condition.InHallow, Condition.InGraveyard);
				shop.InsertAfter(ItemID.BlueSolution, ItemID.BlueSolution, Condition.Hardmode, InConfection, Condition.InGraveyard);
				if (shop.TryGetEntry(ItemID.GreenSolution, out NPCShop.Entry entry8))
				{
					entry8.AddCondition(NotInConfection);
				}
			}
			if (shop.NpcType == NPCID.Wizard)
			{
				shop.InsertAfter(ItemID.Bell, ModContent.ItemType<Items.Kazoo>(), Condition.Hardmode);
			}
			if (shop.NpcType == NPCID.WitchDoctor)
			{
				shop.InsertAfter(ItemID.HallowedWaterFountain, new Item(ModContent.ItemType<Items.Placeable.ConfectionWaterFountain>())
				{
					shopCustomPrice = Item.buyPrice(0, 4, 0, 0)
				});
			}
			if (shop.NpcType == NPCID.BestiaryGirl)
			{
				shop.InsertAfter(ItemID.WorldGlobe, new Item(ModContent.ItemType<Items.HallowedGlobe>())
				{
					shopCustomPrice = Item.buyPrice(0, 3, 0, 0)
				}, Condition.DownedPlantera);
			}
			if (shop.NpcType == NPCID.Painter && shop.Name == "Decor")
			{
				shop.InsertAfter(ItemID.Purity, new Item(ModContent.ItemType<Items.Placeable.ConfectionPainting>())
				{
					shopCustomPrice = Item.buyPrice(0, 1)
				}, InConfection, paintingNotCondition);

				if (shop.TryGetEntry(ItemID.TheLandofDeceivingLooks, out NPCShop.Entry entry))
				{
					entry.AddCondition(NotInConfection);
				}
			}
		}
	}
}
