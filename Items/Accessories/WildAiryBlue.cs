using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Items.Accessories
{
    [AutoloadEquip(EquipType.Wings )]
    public class WildAiryBlue : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
            ArmorIDs.Wing.Sets.Stats[Item.wingSlot] = new WingStats(180, 8f, 1f, hasHoldDownHoverFeatures: true, 10f, 10f);
        }

        public override void SetDefaults()
        {
            Item.value = 400000;
            Item.rare = ItemRarityID.Yellow;
            Item.accessory = true;
        }

        public override void VerticalWingSpeeds(Player player, ref float ascentWhenFalling, ref float ascentWhenRising, ref float maxCanAscendMultiplier, ref float maxAscentMultiplier, ref float constantAscend)
        {
            maxAscentMultiplier = 2.5f;
			if (player.TryingToHoverDown && !player.controlLeft && !player.controlRight)
			{
				player.wingTime += 0.5f; //-= 1 is normally applied, but we want -= 0.5f, so we add += 0.5f instead to combat -= 1
			}
            //Hovering itself is found in ConfectionPlayer.PreUpdateMovement
		}

        public override bool WingUpdate(Player player, bool inUse)
        {
			bool newInUse = (player.controlJump && player.TryingToHoverDown && player.wingTime > 0f) ? true : inUse;
			player.wingFrameCounter++;
            if (player.wingFrameCounter > ((!newInUse) ? 8 : 6))
            {
                player.wingFrame++;
                player.wingFrameCounter = 0;
                if (player.wingFrame >= 3)
                {
                    player.wingFrame = 0;
                }
            }
			//Manual rendering is split off into a detour in TheConfectionRebirth.cs and PlayerDrawLayer class, ConfectionWingRenderer
			return true;
        }

		public override bool ModifyEquipTextureDraw(ref PlayerDrawSet drawInfo, ref DrawData drawData, EquipTexture equipTexture, string methodName)
		{
			// Ported from the now newly retired ConfectionWingRenderer.cs file. Might be small inconsistencies with how this is rendered but as far as I can tell, this is fine?

			Player drawPlayer = drawInfo.drawPlayer;
			Vector2 directions = drawPlayer.Directions;
			Vector2 vector = drawInfo.Position - Main.screenPosition + drawPlayer.Size / 2f;
			vector = drawInfo.Position - Main.screenPosition + new Vector2((float)(drawPlayer.width / 2), (float)(drawPlayer.height - drawPlayer.bodyFrame.Height / 2)) + new Vector2(0f, 7f);

			if (!drawPlayer.ShouldDrawWingsThatAreAlwaysAnimated())
			{
				return false;
			}
			DrawAiryBlueTrail(ref drawInfo, directions);
			if (Main.rand.NextBool(2))
			{
				int variant = Main.rand.Next(4);
				bool grav = directions.Y < 0;
				bool dir = directions.X < 0;
				Vector2 pos = drawPlayer.position + new Vector2(-34 * drawPlayer.direction, grav ? -8 : 22);
				pos += variant switch
				{
					0 => new Vector2(dir ? -8 : 18, grav ? 12 : 0),
					1 => new Vector2(dir ? -4 : 16, grav ? 8 : 4),
					2 => new Vector2(dir ? -2 : 10, grav ? 4 : 8),
					_ => new Vector2(dir ? 4 : 8, grav ? 0 : 12)
				};
				Vector2 spawn = variant switch
				{
					0 => new Vector2(4, 8),
					1 => new Vector2(4, 8),
					2 => new Vector2(4, 8),
					_ => new Vector2(4, 14)
				};
				Color color = variant switch
				{
					0 => new Color(162, 119, 249), //purple
					1 => new Color(157, 253, 186), //green
					2 => new Color(254, 249, 214), //yellow
					_ => new Color(254, 169, 231)  //pink
				};
				Dust dust = Dust.NewDustDirect(pos, (int)spawn.X, (int)spawn.Y, ModContent.DustType<WildAiryTintDust>());
				dust.color = color;
				dust.fadeIn = 1f;
				dust.shader = GameShaders.Armor.GetSecondaryShader(drawPlayer.cWings, drawPlayer);
				dust.velocity = Vector2.Zero;
				dust.velocity.X = dir ? 2f : -2f;
				drawInfo.DustCache.Add(dust.dustIndex);
			}
			DrawData wing = new DrawData(TextureAssets.Wings[drawPlayer.wings].Value, (vector + new Vector2(-9, 2) * directions).Floor(), (Rectangle?)new Rectangle(0, TextureAssets.Wings[drawPlayer.wings].Height() / 4 * drawPlayer.wingFrame, TextureAssets.Wings[drawPlayer.wings].Width(), TextureAssets.Wings[drawPlayer.wings].Height() / 4), drawInfo.colorArmorBody, drawPlayer.bodyRotation, new Vector2((float)(TextureAssets.Wings[drawPlayer.wings].Width() / 2), (float)(TextureAssets.Wings[drawPlayer.wings].Height() / 4 / 2)), 1f, drawInfo.playerEffect, 0f);
			wing.shader = drawInfo.cWings;
			drawInfo.DrawDataCache.Add(wing);
			Texture2D glow = (Texture2D)ModContent.Request<Texture2D>("TheConfectionRebirth/Items/Accessories/WildAiryBlue_Wings_Glow");
			DrawData wing2 = new DrawData(glow, (vector + new Vector2(-9, 2) * directions).Floor(), (Rectangle?)new Rectangle(0, TextureAssets.Wings[drawPlayer.wings].Height() / 4 * drawPlayer.wingFrame, TextureAssets.Wings[drawPlayer.wings].Width(), TextureAssets.Wings[drawPlayer.wings].Height() / 4), Color.White, drawPlayer.bodyRotation, new Vector2((float)(TextureAssets.Wings[drawPlayer.wings].Width() / 2), (float)(TextureAssets.Wings[drawPlayer.wings].Height() / 4 / 2)), 1f, drawInfo.playerEffect, 0f);
			wing2.shader = drawInfo.cWings;
			drawInfo.DrawDataCache.Add(wing2);
			return false;
		}

		public static void DrawAiryBlueTrail(ref PlayerDrawSet drawinfo, Vector2 dirsVec)
		{
			if (drawinfo.shadow != 0f)
			{
				return;
			}
			int num = Math.Min(drawinfo.drawPlayer.availableAdvancedShadowsCount - 1, 30);
			float num2 = 0f;
			for (int num3 = num; num3 > 0; num3--)
			{
				EntityShadowInfo advancedShadow = drawinfo.drawPlayer.GetAdvancedShadow(num3);
				float num10 = num2;
				Vector2 position = drawinfo.drawPlayer.GetAdvancedShadow(num3 - 1).Position;
				num2 = num10 + Vector2.Distance(advancedShadow.Position, position);
			}
			float num4 = MathHelper.Clamp(num2 / 160f, 0f, 1f);
			Texture2D value = (Texture2D)ModContent.Request<Texture2D>("TheConfectionRebirth/Items/Accessories/WildAiryBlue_Trail");
			float x = 1.7f;
			Vector2 origin = new((float)(value.Width / 2), (float)(value.Height / 2));
			Vector2 val = new Vector2((float)drawinfo.drawPlayer.width, (float)drawinfo.drawPlayer.height) / 2f;
			Color white = Color.White;
			white.A = 64;
			Vector2 vector2 = val;
			vector2 = drawinfo.drawPlayer.DefaultSize * new Vector2(0.5f, 1f) + new Vector2(-34f * drawinfo.drawPlayer.direction, -4f);
			if (dirsVec.Y < 0f)
			{
				vector2 = drawinfo.drawPlayer.DefaultSize * new Vector2(0.5f, 0f) + new Vector2(-34f * drawinfo.drawPlayer.direction, 0f);
			}
			Vector2 scale = default(Vector2);
			for (int num5 = num; num5 > 0; num5--)
			{
				EntityShadowInfo advancedShadow2 = drawinfo.drawPlayer.GetAdvancedShadow(num5);
				EntityShadowInfo advancedShadow3 = drawinfo.drawPlayer.GetAdvancedShadow(num5 - 1);
				Vector2 pos = advancedShadow2.Position + vector2 + advancedShadow2.HeadgearOffset;
				Vector2 pos2 = advancedShadow3.Position + vector2 + advancedShadow3.HeadgearOffset;
				pos = drawinfo.drawPlayer.RotatedRelativePoint(pos, reverseRotation: true, addGfxOffY: false);
				pos2 = drawinfo.drawPlayer.RotatedRelativePoint(pos2, reverseRotation: true, addGfxOffY: false);
				float num6 = (pos2 - pos).ToRotation() - (float)Math.PI / 2f;
				num6 = (float)Math.PI / 2f * (float)drawinfo.drawPlayer.direction;
				float num7 = Math.Abs(pos2.X - pos.X);
				scale = new(x, num7 / (float)value.Height);
				scale.X *= 0.75f;
				float num8 = 1f - (float)num5 / (float)num;
				num8 *= num8;
				num8 *= Utils.GetLerpValue(0f, 4f, num7, clamped: true);
				num8 *= 0.5f;
				num8 *= num8;
				Color color = white * num8 * num4;
				SpriteEffects effects = dirsVec.Y < 0f ? dirsVec.X > 0f ? SpriteEffects.FlipHorizontally : SpriteEffects.None : drawinfo.playerEffect;
				if (!(color == Color.Transparent))
				{
					DrawData item = new DrawData(value, pos - Main.screenPosition, null, color, num6, origin, scale, effects);
					item.shader = drawinfo.cWings;
					drawinfo.DrawDataCache.Add(item);
					for (float num9 = 0.25f; num9 < 1f; num9 += 0.25f)
					{
						item = new DrawData(value, Vector2.Lerp(pos, pos2, num9) - Main.screenPosition, null, color, num6, origin, scale, effects);
						item.shader = drawinfo.cWings;
						drawinfo.DrawDataCache.Add(item);
					}
				}
			}
		}
	}
}