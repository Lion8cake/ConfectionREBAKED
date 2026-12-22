using Microsoft.CodeAnalysis;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Achievements;
using Terraria.GameContent.Drawing;
using Terraria.ID;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.Testing;
using Terraria.WorldBuilding;
using TheConfectionRebirth.Buffs;
using static System.Net.Mime.MediaTypeNames;
using static Terraria.GameContent.Animations.IL_Actions.Sprites;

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
			// aistyle = 193;
		}

		public override void ModifyDamageHitbox(ref Rectangle hitbox)
		{
			int newSize = (int)Utils.Remap(Projectile.localAI[0], 0f, 72f, 10f, 40f);
			hitbox.Inflate(newSize, newSize);
		}

		public override bool? CanHitNPC(NPC target)
		{
			Rectangle projRectangle = Projectile.Damage_GetHitbox();
			int victimIndex = target.whoAmI;
			int[] immuneArray = Projectile.localNPCImmunity;

			bool ownedBySomeone = Projectile.OwnedBySomeone;
			bool flag2 = !target.friendly;
			if (Projectile.owner < 255 && !Main.player[Projectile.owner].CanNPCBeHitByPlayerOrPlayerProjectile(target, Projectile))
			{
				flag2 = false;
			}
			bool flag3 = target.friendly && !target.dontTakeDamageFromHostiles;
			if ((!Projectile.friendly || (!flag2 && !NPCID.Sets.ZappingJellyfish[target.type])) && !(Projectile.hostile && flag3))
			{
				return false;
			}
			bool flag4 = Projectile.maxPenetrate == 1 && !Projectile.usesLocalNPCImmunity && !Projectile.usesIDStaticNPCImmunity;
			if (!(Projectile.owner < 0 || target.immune[Projectile.owner] == 0 || flag4))
			{
				return false;
			}
			bool flag5 = false;

			if (target.trapImmune && Projectile.trap)
			{
				flag5 = true;
			}
			else if (target.immortal && Projectile.npcProj)
			{
				flag5 = true;
			}
			if (flag5 || (!target.noTileCollide && Projectile.ownerHitCheck && !Projectile.CanHitWithMeleeWeapon(target)))
			{
				return false;
			}
			bool flag6 = false;
			if (target.type == NPCID.SolarCrawltipedeTail)
			{
				Rectangle rect = target.getRect();
				int num = 8;
				rect.X -= num;
				rect.Y -= num;
				rect.Width += num * 2;
				rect.Height += num * 2;
				flag6 = Projectile.Colliding(projRectangle, rect);
			}
			else
			{
				flag6 = Projectile.Colliding(projRectangle, target.getRect());
			}
			if (!flag6)
			{
				return false;
			}
			if (NPCID.Sets.ZappingJellyfish[target.type])
			{
				if ((target.dontTakeDamage || !Main.player[Projectile.owner].CanNPCBeHitByPlayerOrPlayerProjectile(target, Projectile)) && (ProjectileID.Sets.IsAWhip[Projectile.type] || ProjectileID.Sets.AllowsContactDamageFromJellyfish[Projectile.type]))
				{
					Main.player[Projectile.owner].TakeDamageFromJellyfish(victimIndex);
				}
				if (target.dontTakeDamage || !flag2)
				{
					return false;
				}
			}
			bool flag7 = target.reflectsProjectiles;
			if (flag7 && Projectile.CanBeReflected() && target.CanReflectProjectile(Projectile))
			{
				target.ReflectProjectile(Projectile);
				// keepIterating = false; // what are we doing tmod...
				return false;
			}
			bool flag9 = !target.immortal;
			bool flag10 = false;
			bool flag11 = false;
			NPC.HitModifiers modifiers = target.GetIncomingStrikeModifiers(Projectile.DamageType, Projectile.direction);
			modifiers.ArmorPenetration += Projectile.ArmorPenetration;
			CombinedHooks.ModifyHitNPCWithProj(Projectile, target, ref modifiers);
			float num5 = 1f;
			bool crit = false;
			float armorPenetrationPercent = 0f;
			float num7 = 1000f;
			if (ownedBySomeone)
			{
				if (Projectile.DamageType.UseStandardCritCalcs && Main.rand.Next(100) < Projectile.CritChance)
				{
					crit = true;
				}
				Main.player[Projectile.owner].TryConsumingTimerCrit(target.Hitbox, ref crit);
			}
			modifiers.SourceDamage *= num7 / 1000f;
			var changes = new
			{
				AddProjectileTagDamage = Main.player[Projectile.owner].TagEffectStack.IsTaggedHit(Projectile, target)
			};
			if (changes.AddProjectileTagDamage)
			{
				modifiers.FlatBonusDamage += (float)Projectile.bonusTagDamage * ProjectileID.Sets.SummonTagDamageMultiplier[Projectile.type];
			}
			Main.player[Projectile.owner].TagEffectStack.ModifyHit(Projectile, target, ref modifiers);
			float dmg = 1000f;
			if (Projectile.trap && NPCID.Sets.BelongsToInvasionOldOnesArmy[target.type])
			{
				dmg /= 2f;
			}
			Vector2 center;
			if (ownedBySomeone)
			{
				Vector2 positionInWorld = Main.rand.NextVector2FromRectangle(target.Hitbox);
				ParticleOrchestraSettings settings = new ParticleOrchestraSettings
				{
					PositionInWorld = positionInWorld
				};
			}
			if (ownedBySomeone)
			{
				int num27 = BannerSystem.NPCtoBanner(target.BannerID());
				if (num27 >= 0)
				{
					Main.player[Main.myPlayer].lastCreatureHit = num27;
				}
			}
			if (Main.netMode != 2 && ownedBySomeone && Main.player[Projectile.owner].GetBannerBuffEffect(target, out var effect))
			{
				Main.player[Projectile.owner].ApplyBannerOffenseBuff(effect, ref modifiers);
			}
			
			if (Projectile.DamageType == DamageClass.Ranged && ownedBySomeone && Main.player[Projectile.owner].accPyroclast)
			{
				Projectile.TryMakingSnappingStoneStrike(new EntitySource_Parent(Projectile), Projectile, Projectile.owner, target, ref modifiers, 1);
			}
			if (Projectile.DamageType == DamageClass.Ranged && ownedBySomeone && Main.player[Projectile.owner].accSnappingStone)
			{
				Projectile.TryMakingSnappingStoneStrike(new EntitySource_Parent(Projectile), Projectile, Projectile.owner, target, ref modifiers, 0);
			}
			if (changes.AddProjectileTagDamage && ownedBySomeone && Main.player[Projectile.owner].accArmletOfRuin)
			{
				Projectile.TryMakingSnappingStoneStrike(new EntitySource_Parent(Projectile), Projectile, Projectile.owner, target, ref modifiers, 2);
			}
			int? num40 = null;
			modifiers.ScalingArmorPenetration += armorPenetrationPercent;
			modifiers.Knockback *= num5;
			modifiers.TargetDamageMultiplier *= dmg / 1000f;
			if (num40.HasValue)
			{
				modifiers.HitDirectionOverride = num40;
			}
			NPC.HitInfo strike = modifiers.ToHitInfo(Projectile.damage, crit, Projectile.knockBack, damageVariation: true, ownedBySomeone ? Main.player[Projectile.owner].luck : 0f);
			num40 = strike.HitDirection;

			Projectile.damage = (int)(Projectile.damage * 0.75); // Usually this is 0.85f, though here for balancing reasons we set it to 0.75
			IgnightNPCs(victimIndex); // Inflicts the NPC with the debuff we want 

			if (ownedBySomeone && Projectile.tagEffectType > 0)
			{
				Main.player[Projectile.owner].TagEffectStack.TryApplyTagToNPC(Projectile.tagEffectType, target);
			}
			if (ownedBySomeone && target.life > 5)
			{
				Projectile.TryDoingOnHitEffects(target);
			}
			if (ProjectileID.Sets.ImmediatelyUpdatesNPCBuffFlags[Projectile.type])
			{
				target.UpdateNPC_BuffSetFlags(lowerBuffTime: false);
			}
			NPCKillAttempt attempt = new NPCKillAttempt(target);
			NPCDamageTracker.SetSourceForNextHit(target, PlayerNPCHitSource.FromProjectile(Projectile.type));
			Invariant.Assert(Main.netMode == NetmodeID.SinglePlayer || Projectile.owner == Main.myPlayer, "Cannot simulate someone else's projectile dealing damage. ({0})", this);
			Invariant.Assert(Main.netMode != NetmodeID.MultiplayerClient || ownedBySomeone, "Must be ownedBySomeone to do damage on client. ({0})", this);
			int num50 = target.StrikeNPC(strike, fromNet: false, !ownedBySomeone);
			if (ownedBySomeone && attempt.DidNPCDie())
			{
				Main.player[Projectile.owner].OnKillNPC(ref attempt, this);
			}
			if (ownedBySomeone && Main.player[Projectile.owner].accDreamCatcher && !target.HideStrikeDamage)
			{
				Main.player[Projectile.owner].addDPS(num50);
			}
			Main.player[Projectile.owner].TagEffectStack.OnHit(Projectile, target, strike);
			flag11 |= num50 > 0 && target.lifeMax > 5 && Projectile.friendly && !Projectile.hostile;
			
			if (flag9 && Projectile.active && Projectile.timeLeft > 10 && target.active && target.type == NPCID.ShimmerSlime && Projectile.CanBeReflected())
			{
				target.ReflectProjectile(Projectile);
				Projectile.penetrate++;
			}
			if (ownedBySomeone && flag9)
			{
				if ((flag10 || target.value > 0f) && Main.player[Projectile.owner].hasLuckyCoin && Main.rand.Next(5) == 0)
				{
					int num51 = 71;
					if (Main.rand.Next(10) == 0)
					{
						num51 = 72;
					}
					if (Main.rand.Next(100) == 0)
					{
						num51 = 73;
					}
					Main.rand.Next(1, 11);
					Item.RequestNewItem(velocity: (Vector2?)new Vector2((float)Main.rand.Next(10, 31) * 0.2f * (float)num40.Value, (float)Main.rand.Next(-20, 1) * 0.2f), source: new EntitySource_OnHit(Projectile, target, "LuckyCoin"), center: target.Center, type: num51, stack: 1, prefix: 0, ownership: NewItemOwnership.ReserveForLocalPlayer, modifier: (Item.NewItemModifier)null);
				}
				
				if (flag11)
				{
					if (target.canGhostHeal || flag10)
					{
						if (Main.player[Projectile.owner].ghostHeal && !Main.player[Projectile.owner].moonLeech)
						{
							Projectile.ghostHeal(num50, new Vector2(target.Center.X, target.Center.Y), target);
						}
						if (Main.player[Projectile.owner].ghostHurt)
						{
							Projectile.ghostHurt(num50, new Vector2(target.Center.X, target.Center.Y), target);
						}
					}
				}
			}
			
			if (Projectile.usesIDStaticNPCImmunity)
			{
				if (Projectile.penetrate != 1 || Projectile.appliesImmunityTimeOnSingleHits)
				{
					target.immune[Projectile.owner] = 0;
					Projectile.perIDStaticNPCImmunity[Projectile.immunityIdentity, victimIndex] = Main.GameUpdateCount + (uint)Projectile.idStaticNPCHitCooldown;
				}
			}
				
			if (Projectile.usesLocalNPCImmunity && Projectile.localNPCHitCooldown != -2)
			{
				target.immune[Projectile.owner] = 0;
				immuneArray[victimIndex] = Projectile.localNPCHitCooldown;
			}
			else if (Projectile.penetrate != 1 || Projectile.appliesImmunityTimeOnSingleHits)
			{
				target.immune[Projectile.owner] = 10;
			}
			
			if (Projectile.penetrate > 0)
			{
				Projectile.penetrate--;
				if (Projectile.penetrate == 0)
				{
					if (Projectile.stopsDealingDamageAfterPenetrateHits)
					{
						Projectile.penetrate = -1;
						Projectile.damage = 0;
					}
					// keepIterating = false; // Please tmod, add this to the hook params
				}
			}

			Projectile.numHits++;
			if (Projectile.CareForAttackCD)
			{
				Main.player[Projectile.owner].SetMeleeHitCooldown(victimIndex, Main.player[Projectile.owner].itemAnimation);
			}
			return false;
		}

		public override bool CanHitPvp(Player target)
		{
			float projectileSpecificDamageMultiplier = 1f;

			int playerIndex = Projectile.owner;
			PlayerDeathReason playerDeathReason = PlayerDeathReason.ByProjectile(playerIndex, Projectile.whoAmI);
			int num = Main.DamageVar((int)((float)Projectile.damage * projectileSpecificDamageMultiplier), Main.player[Projectile.owner].luck);
			bool dodgeable = Projectile.IsDamageDodgeable();
			if (!target.immune)
			{
				IgnightPlayers(target.whoAmI);
			}
			Projectile.TryDoingOnHitEffects(target);
			int num2 = (int)target.Hurt(playerDeathReason, num, Projectile.direction, pvp: true, quiet: false, cooldownCounter: -1, dodgeable: dodgeable);
			if (num2 > 0 && Main.player[Projectile.owner].ghostHeal && Projectile.friendly && !Projectile.hostile)
			{
				Projectile.ghostHeal(num2, new Vector2(target.Center.X, target.Center.Y), target);
			}
			if (Main.netMode != NetmodeID.SinglePlayer)
			{
				Player.HurtInfo info = new Player.HurtInfo
				{
					DamageSource = playerDeathReason,
					Damage = num,
					HitDirection = Projectile.direction,
					PvP = true
				};
				_ = ImmunityCooldownID.General;
				NetMessage.SendPlayerHurt(target.whoAmI, info);
			}
			Projectile.playerImmune[target.whoAmI] = 40;
			if (Projectile.penetrate > 0)
			{
				Projectile.penetrate--;
				if (Projectile.penetrate == 0)
				{
					return false;
				}
			}
			return false;
		}

		public override bool CanHitPlayer(Player target)
		{
			int num2 = Projectile.direction;
			num2 = ((!(Main.player[Main.myPlayer].position.X + (float)(Main.player[Main.myPlayer].width / 2) < Projectile.position.X + (float)(Projectile.width / 2))) ? 1 : (-1));
			bool flag2 = Main.player[Main.myPlayer].CanParryAgainst(Main.player[Main.myPlayer].Hitbox, Projectile.Hitbox, Projectile.velocity);
			if (!flag2)
			{
				int num3 = Main.DamageVar(Projectile.damage, 0f - Main.player[Projectile.owner].luck);
				if (!Projectile.reflected)
				{
					num3 = (int)((float)num3 * Projectile.hostileDamageScaling.Sample(Main.Difficulty));
				}
				int num4 = 2;
				num3 *= num4;
				if (Main.player[Main.myPlayer].deadMansSweater && Projectile.trap)
				{
					num3 = (int)((float)num3 * 0.5f);
					num3 = Math.Min(num3, 300);
				}
				int num5 = num3;
				bool dodgeable = Projectile.IsDamageDodgeable();
				int playerIndex = -1;
				if (Main.player[Main.myPlayer].Hurt(PlayerDeathReason.ByProjectile(playerIndex, Projectile.whoAmI), num5, num2, pvp: false, quiet: false, cooldownCounter: num, dodgeable: dodgeable, armorPenetration: Projectile.ArmorPenetration) > 0.0 && !Main.player[Main.myPlayer].dead)
				{
					IgnightPlayers(Main.myPlayer);
				}
				if (Projectile.trap)
				{
					Main.player[Main.myPlayer].trapDebuffSource = true;
					if (Main.player[Main.myPlayer].dead)
					{
						AchievementsHelper.HandleSpecialEvent(Main.player[Main.myPlayer], 4);
					}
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
			Main.player[i].AddBuff(ModContent.BuffType<HumanCandle>(), 1200);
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

		public override bool PreDraw(Player player, ref Color lightColor) 
		{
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