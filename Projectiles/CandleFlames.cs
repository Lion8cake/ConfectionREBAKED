using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Buffs;

namespace TheConfectionRebirth.Projectiles
{
	public class CandleFlames : ModProjectile
	{
		public override void SetDefaults()
		{
			Projectile.width = 6;
			Projectile.height = 6;
			Projectile.alpha = 255; 
			Projectile.friendly = true; 
			Projectile.hostile = false;
			Projectile.alpha = 255;
			Projectile.penetrate = 3; // regular flame thrower has a penetration of 4
			Projectile.timeLeft = 90;
			Projectile.ignoreWater = false;
			Projectile.tileCollide = true;
			Projectile.DamageType = DamageClass.Ranged;
			Projectile.extraUpdates = 2;
			Projectile.usesLocalNPCImmunity = true;
			Projectile.localNPCHitCooldown = -1;
		}

		public override bool? CanDamage()
		{
			if (Projectile.localAI[0] >= 54f)
				return false;

			Rectangle hitbox = Projectile.Damage_GetHitbox();
			if (Projectile.owner == Main.myPlayer)
			{
				bool normalProj = !Projectile.npcProj && !Projectile.trap;
				if (Projectile.damage > 0)
				{
					int[] immunity = Projectile.localNPCImmunity;
					bool lookThroughNPCs = true;
					for (int i = 0; i < 200 && lookThroughNPCs; i++)
					{
						NPC npc = Main.npc[i];
						if (!npc.active)
						{
							continue;
						}
						if (!((!npc.dontTakeDamage || NPCID.Sets.ZappingJellyfish[npc.type]) && 
							((!Projectile.usesLocalNPCImmunity && !Projectile.usesIDStaticNPCImmunity) || (Projectile.usesLocalNPCImmunity && immunity[i] == 0) || (Projectile.usesIDStaticNPCImmunity && Projectile.IsNPCIndexImmuneToProjectileType(Projectile.type, i)))))
						{
							continue;
						}
						bool canHitFlag = false;
						bool? canHitNPCwithProj = CombinedHooks.CanHitNPCWithProj(Projectile, npc);
						if (canHitNPCwithProj.HasValue)
						{
							if (canHitNPCwithProj != true)
							{
								continue;
							}
							canHitFlag = true;
						}
						npc.position += npc.netOffset;
						bool isNotFriendly = !npc.friendly;
						if (Projectile.owner < 255 && !Main.player[Projectile.owner].CanNPCBeHitByPlayerOrPlayerProjectile(npc, Projectile))
						{
							isNotFriendly = false;
						}
						if (canHitFlag || (Projectile.friendly && (isNotFriendly || NPCID.Sets.ZappingJellyfish[npc.type])) || (Projectile.hostile && (npc.friendly && !npc.dontTakeDamageFromHostiles)))
						{
							bool lastPenetrate = Projectile.maxPenetrate == 1 && !Projectile.usesLocalNPCImmunity && !Projectile.usesIDStaticNPCImmunity;
							if (canHitFlag)
							{
								lastPenetrate = true;
							}
							if (Projectile.owner < 0 || npc.immune[Projectile.owner] == 0 || lastPenetrate)
							{
								bool flag10 = false;
								if (Main.npc[i].immortal && Projectile.npcProj)
								{
									flag10 = true;
								}
								if (canHitFlag)
								{
									flag10 = false;
								}
								if (!flag10 && (npc.noTileCollide || !Projectile.ownerHitCheck || Projectile.CanHitWithMeleeWeapon(npc)))
								{
									if (Projectile.Colliding(hitbox, npc.getRect()))
									{
										if (NPCID.Sets.ZappingJellyfish[npc.type])
										{
											if (npc.dontTakeDamage || !isNotFriendly)
											{
												continue;
											}
										}
										NPC.HitModifiers strikeMod = npc.GetIncomingStrikeModifiers(Projectile.DamageType, Projectile.direction);
										strikeMod.ArmorPenetration += Projectile.ArmorPenetration;
										CombinedHooks.ModifyHitNPCWithProj(Projectile, npc, ref strikeMod);
										float knockBack = Projectile.knockBack;
										bool crit = false;
										int penetration = (int)Main.player[Projectile.owner].GetArmorPenetration(DamageClass.Generic);
										float armorPenetrationPercent = 0f;

										// penetration += 15; // Flame thrower has extra penetration points

										if (normalProj)
										{
											if (Projectile.DamageType.UseStandardCritCalcs && Main.rand.Next(100) < Projectile.CritChance)
											{
												crit = true;
											}
										}
										strikeMod.ScalingArmorPenetration += armorPenetrationPercent;
										strikeMod.Knockback *= knockBack / Projectile.knockBack;
										if (normalProj)
										{
											int npcID = Item.NPCtoBanner(npc.BannerID());
											if (npcID >= 0)
											{
												Main.LocalPlayer.lastCreatureHit = npcID;
											}
										}
										if (Main.netMode != NetmodeID.Server && normalProj)
										{
											Main.player[Projectile.owner].ApplyBannerOffenseBuff(npc, ref strikeMod);
										}
										NPC.HitInfo strike = strikeMod.ToHitInfo(Projectile.damage, crit, knockBack, damageVariation: true, normalProj ? Main.player[Projectile.owner].luck : 0f);
										
										// Flamethrower both multiplies the damage by 0.85 and ignights the NPC attacked
										Projectile.damage = (int)(Projectile.damage * 0.75); // Nerfed to 0.75f to balancing reasons
										IgnightNPCs(i); 

										if (normalProj && npc.life > 5)
										{
											Main.player[Projectile.owner].OnHit(npc.Center.X, npc.Center.Y, npc);
										}
										if (ProjectileID.Sets.ImmediatelyUpdatesNPCBuffFlags[Projectile.type])
										{
											npc.UpdateNPC_BuffSetFlags(lowerBuffTime: false);
										}

										NPCKillAttempt killAttempt = new(npc);
										int damage = npc.StrikeNPC(strike, fromNet: false, !normalProj);
										if (normalProj && killAttempt.DidNPCDie())
										{
											Main.player[Projectile.owner].OnKillNPC(ref killAttempt, this);
										}
										if (normalProj && Main.player[Projectile.owner].accDreamCatcher && !npc.HideStrikeDamage)
										{
											Main.player[Projectile.owner].addDPS(damage);
										}
										if (Main.netMode != NetmodeID.SinglePlayer)
										{
											NetMessage.SendStrikeNPC(npc, in strike);
										}
										if (Projectile.usesIDStaticNPCImmunity)
										{
											if (Projectile.penetrate != 1 || Projectile.appliesImmunityTimeOnSingleHits)
											{
												npc.immune[Projectile.owner] = 0;
												Projectile.perIDStaticNPCImmunity[Projectile.type][i] = Main.GameUpdateCount + (uint)Projectile.idStaticNPCHitCooldown;
											}
										}
										if (Projectile.usesLocalNPCImmunity && Projectile.localNPCHitCooldown != -2)
										{
											npc.immune[Projectile.owner] = 0;
											immunity[i] = Projectile.localNPCHitCooldown;
										}
										else if (Projectile.penetrate != 1 || Projectile.appliesImmunityTimeOnSingleHits)
										{
											npc.immune[Projectile.owner] = 10;
										}
										CombinedHooks.OnHitNPCWithProj(Projectile, npc, in strike, damage);
										if (Projectile.penetrate > 0)
										{

											Projectile.penetrate--;
											if (Projectile.penetrate == 0)
											{
												npc.position -= npc.netOffset;
												if (Projectile.stopsDealingDamageAfterPenetrateHits)
												{
													Projectile.penetrate = -1;
													Projectile.damage = 0;
												}
												lookThroughNPCs = false;
											}
										}

										Projectile.numHits++;
									}
								}
							}
						}
						npc.position -=	npc.netOffset;
					}
					if (Main.LocalPlayer.hostile)
					{
						for (int j = 0; j < 255; j++)
						{
							if (j == Projectile.owner)
							{
								continue;
							}
							Player player = Main.player[j];
							if (!player.active || player.dead || player.immune || !player.hostile || Projectile.playerImmune[j] > 0 || (Main.player[Main.myPlayer].team != 0 && Main.player[Main.myPlayer].team == player.team))
							{
								continue;
							}
							bool ownerHitCheck = !Projectile.ownerHitCheck;
							if (Projectile.ownerHitCheck)
							{
								ownerHitCheck |= Projectile.CanHitWithMeleeWeapon(player);
							}
							if (!ownerHitCheck || !Projectile.Colliding(hitbox, player.getRect()) || !CombinedHooks.CanHitPvpWithProj(Projectile, player))
							{
								continue;
							}

							int ownerIndex = Projectile.owner;
							if (ProjectileID.Sets.IsAGravestone[Projectile.type])
							{
								ownerIndex = (int)Projectile.ai[0];
							}
							PlayerDeathReason playerDeathReason = PlayerDeathReason.ByProjectile(ownerIndex, Projectile.whoAmI);

							int dmg = Main.DamageVar((int)((float)Projectile.damage), Main.player[Projectile.owner].luck);
							bool dodgeable = Projectile.IsDamageDodgable();
							if (!player.immune)
							{
								IgnightPlayers(j);
							}
							Main.player[Projectile.owner].OnHit(player.Center.X, player.Center.Y, player);
							int dmg2 = (int)player.Hurt(playerDeathReason, dmg, Projectile.direction, pvp: true, quiet: false, -1, dodgeable);
							if (dmg2 > 0 && Main.player[Projectile.owner].ghostHeal && Projectile.friendly && !Projectile.hostile)
							{
								Projectile.ghostHeal(dmg2, new Vector2(player.Center.X, player.Center.Y), player);
							}

							if (Main.netMode != NetmodeID.SinglePlayer)
							{
								Player.HurtInfo hitInfo = new()
								{
									DamageSource = playerDeathReason,
									Damage = dmg,
									HitDirection = Projectile.direction,
									PvP = true
								};
								NetMessage.SendPlayerHurt(j, hitInfo);
							}
							Projectile.playerImmune[j] = 40;
							if (Projectile.penetrate > 0)
							{
								Projectile.penetrate--;
								if (Projectile.penetrate == 0)
								{
									break;
								}
							}
						}
					}
				}
			}

			// Code here because technically the flamethrower executes it, but does nothing (incase any changes are made later to this weapon that may require this code)
			if (Main.netMode == NetmodeID.Server || !Projectile.hostile || Main.myPlayer >= 255 || Projectile.damage <= 0)
			{
				return false;
			}
			int cooldown = CooldownSlot;

			int localIndex = Main.myPlayer;
			bool afflictPlayer = Main.player[localIndex].active && !Main.player[localIndex].dead && (!Main.player[localIndex].immune || cooldown != -1);
			
			
			if (!afflictPlayer || !Projectile.Colliding(hitbox, Main.player[localIndex].getRect()) || !CombinedHooks.CanBeHitByProjectile(Main.player[localIndex], Projectile))
			{
				return false;
			}
			int projDir = (!(Main.player[localIndex].position.X + (Main.player[localIndex].width / 2) < Projectile.position.X + (Projectile.width / 2))) ? 1 : (-1);
			if (!Main.player[localIndex].CanParryAgainst(Main.player[localIndex].Hitbox, Projectile.Hitbox, Projectile.velocity))
			{
				int dmg = Main.DamageVar(Projectile.damage, 0f - Main.player[Projectile.owner].luck) * 2;
				
				bool canDodge = Projectile.IsDamageDodgable();
				if (Main.player[localIndex].Hurt(PlayerDeathReason.ByProjectile(-1, Projectile.whoAmI), dmg, projDir, pvp: false, quiet: false, cooldown, canDodge, Projectile.ArmorPenetration) > 0.0 && !Main.player[localIndex].dead)
				{
					Projectile.StatusPlayer(localIndex);
				}
			}
			return false;
		}

		internal static void IgnightNPCs(int i)
		{
			Main.npc[i].AddBuff(ModContent.BuffType<HumanCandle>(), 1200);
		}

		internal static void IgnightPlayers(int i)
		{
			Main.player[i].AddBuff(ModContent.BuffType<HumanCandle>(), 1200, quiet: false);
		}

		public override void ModifyDamageHitbox(ref Rectangle hitbox)
		{
			int newSize = (int)Utils.Remap(Projectile.localAI[0], 0f, 72f, 10f, 40f);
			hitbox.Inflate(newSize, newSize);
		}

		public override void AI() {

			Projectile.localAI[0] += 1f;
			int flameDist = 60;
			int extraDist = 12;
			int maxdist = flameDist + extraDist;
			if (Projectile.localAI[0] >= maxdist)
			{
				Projectile.Kill();
			}
			if (Projectile.localAI[0] >= flameDist)
			{
				Projectile.velocity *= 0.95f;
			}
			int smokeDist = 50;
			int smokeMaxDist = smokeDist;
			if (Projectile.localAI[0] < smokeMaxDist && Main.rand.NextFloat() < 0.25f)
			{
				Dust flameDust = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(60f, 60f) * Utils.Remap(Projectile.localAI[0], 0f, 72f, 0.5f, 1f), 4, 4, DustID.Torch, Projectile.velocity.X * 0.2f, Projectile.velocity.Y * 0.2f, 100);
				if (Main.rand.NextBool(4))
				{
					flameDust.noGravity = true;
					flameDust.scale *= 3f;
					flameDust.velocity.X *= 2f;
					flameDust.velocity.Y *= 2f;
				}
				else
				{
					flameDust.scale *= 1.5f;
				}
				flameDust.scale *= 1.5f;
				flameDust.velocity *= 1.2f;
				flameDust.velocity += Projectile.velocity * 1f * Utils.Remap(Projectile.localAI[0], 0f, flameDist * 0.75f, 1f, 0.1f) * Utils.Remap(Projectile.localAI[0], 0f, flameDist * 0.1f, 0.1f, 1f);
				flameDust.customData = 1;
			}
			if (smokeDist > 0 && Projectile.localAI[0] >= smokeDist && Main.rand.NextFloat() < 0.5f)
			{
				Vector2 center = Main.player[Projectile.owner].Center;
				Vector2 vel = (Projectile.Center - center).SafeNormalize(Vector2.Zero).RotatedByRandom(0.19634954631328583) * 7f;
				Dust smokeDust = Dust.NewDustDirect(Projectile.Center + Main.rand.NextVector2Circular(50f, 50f) - vel * 2f, 4, 4, DustID.Smoke, 0f, 0f, 150, new Color(80, 80, 80));
				smokeDust.noGravity = true;
				smokeDust.velocity = vel;
				smokeDust.scale *= 1.1f + Main.rand.NextFloat() * 0.2f;
				smokeDust.customData = -0.3f - 0.15f * Main.rand.NextFloat();
			}
		}

		public override bool OnTileCollide(Vector2 oldVelocity)
		{
			Projectile.velocity = oldVelocity * 0.95f;
			Projectile.position -= Projectile.velocity;
			return false;
		}

		public override bool PreDraw(ref Color lightColor) {
			bool flag = Projectile.ai[0] == 1f;
			float num = 60f;
			float num10 = 12f;
			float fromMax = num + num10;
			Texture2D value = TextureAssets.Projectile[Projectile.type].Value;
			Color color = new Color(255, 80, 20, 200);
			Color color2 = new Color(255, 255, 20, 70);
			Color color3 = Color.Lerp(new Color(255, 80, 20, 100), color2, 0.25f);
			Color color4 = new Color(80, 80, 80, 100);
			float num11 = 0.35f;
			float num12 = 0.7f;
			float num13 = 0.85f;
			float num14 = ((Projectile.localAI[0] > num - 10f) ? 0.175f : 0.2f);
			if (flag) {
				color = new Color(95, 120, 255, 200);
				color2 = new Color(50, 180, 255, 70);
				color3 = new Color(95, 160, 255, 100);
				color4 = new Color(33, 125, 202, 100);
			}
			int verticalFrames = 7;
			float num15 = Utils.Remap(Projectile.localAI[0], num, fromMax, 1f, 0f);
			float num2 = Math.Min(Projectile.localAI[0], 20f);
			float num3 = Utils.Remap(Projectile.localAI[0], 0f, fromMax, 0f, 1f);
			float num4 = Utils.Remap(num3, 0.2f, 0.5f, 0.25f, 1f);
			Rectangle rectangle = ((!flag) ? value.Frame(1, verticalFrames, 0, 3) : value.Frame(1, verticalFrames, 0, (int)Utils.Remap(num3, 0.5f, 1f, 3f, 5f)));
			/*if (!(num3 < 1f)) {
				return;
			}*/
			for (int i = 0; i < 2; i++) {
				for (float num5 = 1f; num5 >= 0f; num5 -= num14) {
					Color val = ((num3 < 0.1f) ? Color.Lerp(Color.Transparent, color, Utils.GetLerpValue(0f, 0.1f, num3, clamped: true)) : ((num3 < 0.2f) ? Color.Lerp(color, color2, Utils.GetLerpValue(0.1f, 0.2f, num3, clamped: true)) : ((num3 < num11) ? color2 : ((num3 < num12) ? Color.Lerp(color2, color3, Utils.GetLerpValue(num11, num12, num3, clamped: true)) : ((num3 < num13) ? Color.Lerp(color3, color4, Utils.GetLerpValue(num12, num13, num3, clamped: true)) : ((!(num3 < 1f)) ? Color.Transparent : Color.Lerp(color4, Color.Transparent, Utils.GetLerpValue(num13, 1f, num3, clamped: true))))))));
					float num6 = (1f - num5) * Utils.Remap(num3, 0f, 0.2f, 0f, 1f);
					Vector2 vector = Projectile.Center - Main.screenPosition + Projectile.velocity * (0f - num2) * num5;
					Color color5 = val * num6;
					Color color6 = color5;
					if (!flag) {
						color6.G = (byte)(int)(color6.G / 2);
						color6.B = (byte)(int)(color6.B / 2);
						color6.A = ((byte)Math.Min((float)(int)(color5.A) + 80f * num6, 255f));
						Utils.Remap(Projectile.localAI[0], 20f, fromMax, 0f, 1f);
					}
					float num7 = 1f / num14 * (num5 + 1f);
					float num8 = Projectile.rotation + num5 * ((float)Math.PI / 2f) + Main.GlobalTimeWrappedHourly * num7 * 2f;
					float num9 = Projectile.rotation - num5 * ((float)Math.PI / 2f) - Main.GlobalTimeWrappedHourly * num7 * 2f;
					switch (i) {
						case 0:
							Main.EntitySpriteDraw(value, vector + Projectile.velocity * (0f - num2) * num14 * 0.5f, rectangle, color6 * num15 * 0.25f, num8 + (float)Math.PI / 4f, rectangle.Size() / 2f, num4, (SpriteEffects)0);
							Main.EntitySpriteDraw(value, vector, rectangle, color6 * num15, num9, rectangle.Size() / 2f, num4, (SpriteEffects)0);
							break;
						case 1:
							if (!flag) {
								Main.EntitySpriteDraw(value, vector + Projectile.velocity * (0f - num2) * num14 * 0.2f, rectangle, color5 * num15 * 0.25f, num8 + (float)Math.PI / 2f, rectangle.Size() / 2f, num4 * 0.75f, (SpriteEffects)0);
								Main.EntitySpriteDraw(value, vector, rectangle, color5 * num15, num9 + (float)Math.PI / 2f, rectangle.Size() / 2f, num4 * 0.75f, (SpriteEffects)0);
							}
							break;
					}
				}
			}
			return false;
		}
	}
}