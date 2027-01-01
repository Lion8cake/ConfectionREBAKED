using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using ReLogic.Content;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Animations;
using Terraria.GameContent.Skies.CreditsRoll;
using Terraria.GameContent.UI;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TheConfectionRebirth.NPCs;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionCreditsEdit
	{
		internal static SegmentInforReport PlaySegment_ModdedTextRoll(CreditsRollComposer self, int startTime, string sourceCategory, Vector2 anchorOffset = default(Vector2))
		{
			//We have our own text roll segment due to tmodloader using Hjson instead of json meaning that sometimes the order of names becomes backwards
			//if you want to use vanilla text for some reason i would recomend that you reflect CreditsRollComposer.PlaySegment_TextRoll
			List<IAnimationSegment> _segments = self.GetSegments();
			anchorOffset.Y -= 40f;
			int num = 80;
			LocalizedText[] array = Language.FindAll(Lang.CreateDialogFilter(sourceCategory + "."));
			for (int i = 0; i < array.Length; i++)
			{
				_segments.Add(new Segments.LocalizedTextSegment(startTime + i * num, Language.GetText(sourceCategory + "." + (i + 1)), anchorOffset));
			}
			SegmentInforReport result = default(SegmentInforReport);
			result.totalTime = array.Length * num + num * -1;
			return result;
		}

		internal static SegmentInforReport PlaySegment_LionEightCake_HungryStyalist(CreditsRollComposer self, int startTime, Vector2 sceneAnchorPosition)
		{
			//Our own animation, reffer to the Terraria.GameContent.Skies.Credits.CreditsRollComposer for examples of used and unused animations
			List<IAnimationSegment> _segments = self.GetSegments();
			Vector2 _backgroundOffset = self.GetBackgroundOffset();
			Vector2 _originAtBottom = self.GetOriginAtBottom();
			Vector2 _emoteBubbleOffsetWhenOnRight = self.GetEmoteBubbleOffsetWhenOnRight();
			Vector2 _emoteBubbleOffsetWhenOnLeft = self.GetEmoteBubbleOffsetWhenOnLeft();
			Vector2 GetSceneFixVector = self.GetSceneFixVector();
			//Reflection chunk for all the little trinkets that use it

			sceneAnchorPosition += GetSceneFixVector;
			int duration = startTime; //Set an initial time
			sceneAnchorPosition.X += 10;
			Asset<Texture2D> SceneAsset = ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/ConfectionScene", AssetRequestMode.ImmediateLoad);  //Make sure that its ImmediateLoad otherwise 90% of the time it wont load
			Rectangle SceneAssetFrame = SceneAsset.Frame();
			DrawData SceneAssetDrawData = new DrawData(SceneAsset.Value, Vector2.Zero, SceneAssetFrame, Color.White, 0f, SceneAssetFrame.Size() * new Vector2(0.5f, 1f) + new Vector2((float)10, -42f), 1f, (SpriteEffects)0);
			Segments.AnimationSegmentWithActions<Segments.LooseSprite> SceneAssetSegment = new Segments.SpriteSegment(SceneAsset, duration, SceneAssetDrawData, sceneAnchorPosition + _backgroundOffset).UseShaderEffect(new Segments.SpriteSegment.MaskedFadeEffect()).Then(new Actions.Sprites.Fade(0f)).With(new Actions.Sprites.Fade(1f, 60));
			_segments.Add(SceneAssetSegment); //Spawn the background
			Segments.AnimationSegmentWithActions<NPC> StyalistNPCSegment = new Segments.NPCSegment(startTime, NPCID.Stylist, sceneAnchorPosition + new Vector2(-100f, 0f), _originAtBottom).Then(new Actions.NPCs.Fade(255)).With(new Actions.NPCs.Fade(-5, 51)).Then(new Actions.NPCs.LookAt(1))
				.Then(new Actions.NPCs.Move(new(1.7f, 0f), 170)); //spawn the stylist moving right at a speed of 1.7
			Segments.EmoteSegment HungryEmote = new Segments.EmoteSegment(EmoteID.Hungry, duration, 120, sceneAnchorPosition + new Vector2(-116f, 0f) + _emoteBubbleOffsetWhenOnLeft + new Vector2(1.7f, 0f) * (float)10, (SpriteEffects)1, new Vector2(1.7f, 0f));
			//Emote with hungry (she is very hungry)
			SceneAssetSegment.Then(new Actions.Sprites.Wait((int)StyalistNPCSegment.DedicatedTimeNeeded));
			duration += (int)StyalistNPCSegment.DedicatedTimeNeeded;
			StyalistNPCSegment.Then(new Actions.NPCs.Move(new(0.6f, 0f), 51)).With(new Actions.NPCs.Fade(5, 51)); //Fade and slow in movement after the movement duration
			duration += 51;
			StyalistNPCSegment.Then(new Actions.NPCs.Wait(90)).With(new Actions.NPCs.LookAt(-1)); //Make the styalist look left
			duration += 90; //Wait a second and a half
			StyalistNPCSegment.Then(new Actions.NPCs.Move(new(-1.7f, 0f), 160)).With(new Actions.NPCs.Fade(-5, 51)); //move the the stylist right
			Segments.EmoteSegment RUNEmote = new Segments.EmoteSegment(EmoteID.EmoteRun, duration, 120, sceneAnchorPosition + new Vector2(206f, 0f) + _emoteBubbleOffsetWhenOnRight + new Vector2(1.7f, 0f) * (float)10, (SpriteEffects)0, new Vector2(-1.7f, 0f));
			//Emote with run (she is very scared)
			duration += 30;
			Segments.AnimationSegmentWithActions<NPC> hoardEnemy1 = new Segments.NPCSegment(duration, ModContent.NPCType<SweetGummy>(), sceneAnchorPosition + new Vector2(250f, 0f), _originAtBottom).Then(new Actions.NPCs.Fade(255)).With(new Actions.NPCs.Fade(-5, 51)).Then(new Actions.NPCs.LookAt(-1))
				.Then(new Actions.NPCs.Move(new(-1.7f, 0f), 130));
			hoardEnemy1.Then(new Actions.NPCs.Move(new(-0.6f, 0f), 51)).With(new Actions.NPCs.Fade(5, 51));
			duration += 7; //Spawn a sweet gummy and wait 7 frames
			Segments.AnimationSegmentWithActions<NPC> hoardEnemy2 = new Segments.NPCSegment(duration, ModContent.NPCType<WildWilly>(), sceneAnchorPosition + new Vector2(250f, 0f), _originAtBottom).Then(new Actions.NPCs.Fade(255)).With(new Actions.NPCs.Fade(-5, 51)).Then(new Actions.NPCs.LookAt(-1))
				.Then(new Actions.NPCs.Move(new(-1.7f, 0f), 123));
			hoardEnemy2.Then(new Actions.NPCs.Move(new(-0.6f, 0f), 51)).With(new Actions.NPCs.Fade(5, 51));
			duration += 22; //Spawn a Wild Willy and wait 22 frames
			Segments.AnimationSegmentWithActions<NPC> hoardEnemy3 = new Segments.NPCSegment(duration, ModContent.NPCType<IcecreamGal>(), sceneAnchorPosition + new Vector2(250f, 0f), _originAtBottom).Then(new Actions.NPCs.Fade(255)).With(new Actions.NPCs.Fade(-5, 51)).Then(new Actions.NPCs.LookAt(-1))
				.Then(new Actions.NPCs.Move(new(-1.7f, 0f), 101));
			hoardEnemy3.Then(new Actions.NPCs.Move(new(-0.6f, 0f), 51)).With(new Actions.NPCs.Fade(5, 51));
			duration += 20; //Spawn a Icecream Gal and wait 20 frames
			/*Segments.AnimationSegmentWithActions<NPC> hoardEnemy4 = new Segments.NPCSegment(duration, ModContent.NPCType<NPCs.CreamsandWitchPhase2>(), sceneAnchorPosition + new Vector2(250f, 0f), _originAtBottom).Then(new Actions.NPCs.Fade(255)).With(new Actions.NPCs.Fade(-5, 51)).Then(new Actions.NPCs.LookAt(-1))
				.Then(new Actions.NPCs.Move(new(-1.7f, 0f), 81));
			hoardEnemy4.Then(new Actions.NPCs.Move(new(-0.6f, 0f), 51)).With(new Actions.NPCs.Fade(5, 51));*/
			duration += 24; //Spawn a Creamsand witch (standing npc) and wait 24 frames
			Asset<Texture2D> rollerxCookieTexture = ModContent.Request<Texture2D>("TheConfectionRebirth/NPCs/Rollercookie", AssetRequestMode.ImmediateLoad); //Make sure that its ImmediateLoad otherwise 90% of the time it wont load
			int FrameCountX = 9; //For less repeated code
			int FrameCountY = 4; //For less repeated code
			Rectangle rollerCookieFrame = rollerxCookieTexture.Frame(FrameCountX, FrameCountY, 0, 0);
			DrawData rollerCookieDrawData = new DrawData(rollerxCookieTexture.Value, Vector2.Zero, rollerCookieFrame, Color.White, 0f, (rollerxCookieTexture.Size() / new Vector2(FrameCountX, FrameCountY)) / 2f, 1f, (SpriteEffects)0);
			Segments.AnimationSegmentWithActions<Segments.LooseSprite> hoardEnemy5 = new Segments.SpriteSegment(rollerxCookieTexture, duration, rollerCookieDrawData, sceneAnchorPosition + new Vector2(250f, -28f)).Then(new Actions.Sprites.Fade(0f)).With(new Actions.Sprites.Fade(1f, 51)).Then(new Actions.Sprites.SimulateGravity(new Vector2(-1.7f, 0f), Vector2.Zero, -1.7f * 0.05f, 57));
			hoardEnemy5.Then(new Actions.Sprites.SimulateGravity(new Vector2(-0.8f, 0f), Vector2.Zero, -0.8f * 0.05f, 51)).With(new Actions.Sprites.Fade(0f, 51)); //We use Simulate Gravity to make the Roller cookie rotate and move
			StyalistNPCSegment.Then(new Actions.NPCs.Move(new(-0.6f, 0f), 51)).With(new Actions.NPCs.Fade(5, 51)); //Final bits of movement for the Styalist
			SceneAssetSegment.Then(new Actions.Sprites.Wait(230));
			duration += 60;
			SceneAssetSegment.Then(new Actions.Sprites.Wait(130)).With(new Actions.Sprites.Fade(0f, 127)); //Fade the background frame

			_segments.Add(StyalistNPCSegment); //Spawn each element/segment 
			_segments.Add(HungryEmote);
			_segments.Add(RUNEmote);
			_segments.Add(hoardEnemy1);
			_segments.Add(hoardEnemy2);
			_segments.Add(hoardEnemy3);
			/*_segments.Add(hoardEnemy4);*/
			_segments.Add(hoardEnemy5);
			duration += 120; //Give a final duration time until the next part of the credits loads
			SegmentInforReport FinalDurationTime = default(SegmentInforReport);
			FinalDurationTime.totalTime = duration - startTime;
			return FinalDurationTime; //Return the duration of the animation so the next text or animation can play fluently and straight after
		}

		internal static void FillCreditSegmentILEdit(ILContext il)
		{
			ILCursor c = new ILCursor(il); //place a IL Cursor
			int num_varNum = -1;
			int val2_varNum = -1; //we save the variable IDs to be used
			int num3_varNum = -1; //variable numbers can shift if variables are added by tmodloader, so to prevent the code from being broken, we dynamically get and use the IDs
			c.GotoNext(i => i.MatchLdcI4(210), i => i.MatchStloc(out num3_varNum));
			c.GotoNext(MoveType.Before, i => i.MatchLdloc(out num_varNum), i => i.MatchLdarg0(), i => i.MatchLdloc(num_varNum), i => i.MatchLdstr("CreditsRollCategory_Creator"), i => i.MatchLdloc(out val2_varNum));
			//make sure all instructions match, movetype will place our code before the first instruction once all instructions match
			c.EmitLdarg(0); //Emit ldarg_0 (self)
			c.EmitLdloca(num_varNum); //Emit ldloc_0 (num)
			c.EmitLdloca(num3_varNum); //Emit ldloc_2 (num3)
			c.EmitLdloca(val2_varNum); //Emit ldloc_3 (vector2 or val2)
			c.EmitDelegate((CreditsRollComposer self, ref int num, ref int num3, ref Vector2 vector2) => { //Get the needed variables and instance
																										   //Edit inside here for more text and animations, shown here is just how to add 1 text and 1 animation
				num += PlaySegment_ModdedTextRoll(self, num, "Mods.TheConfectionRebirth.CreditsRollCategory_ConfectionTeam", vector2).totalTime; //Play our credit text
				num += num3; //wait
				num += PlaySegment_LionEightCake_HungryStyalist(self, num, vector2).totalTime; //Play our custom animation
				num += num3; //wait
			});
		}

		internal static void CreditsRollIngameTimeDurationExtention(ILContext il)
		{
			ILCursor c = new ILCursor(il); //place a IL cursor
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(28800)); //Look for a LDC I4 instruction with 28800 (all timers use this)
			c.EmitDelegate((int maxDuration) => maxDuration + 60 * 35); //Adds ontop of the max duration to account for the custom credits
		}
	}
}
