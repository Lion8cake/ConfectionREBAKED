using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using ReLogic.Content;
using ReLogic.Peripherals.RGB;
using System;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Animations;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Events;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.RGB;
using Terraria.GameContent.Skies.CreditsRoll;
using Terraria.GameContent.UI;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.Graphics;
using Terraria.Graphics.Capture;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.Localization;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;
using TheConfectionRebirth.Achievements;
using TheConfectionRebirth.Backgrounds;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.Hooks;
using TheConfectionRebirth.Items.Weapons;
using TheConfectionRebirth.ModSupport;
using TheConfectionRebirth.NPCs;
using TheConfectionRebirth.RGB;
using static Terraria.Graphics.Capture.CaptureInterface;
using static Terraria.Graphics.FinalFractalHelper;

namespace TheConfectionRebirth
{
	public class TheConfectionRebirth : Mod
	{
		internal static Asset<Texture2D> texOuterHallow;
		internal static Asset<Texture2D> texOuterConfection;

		internal Dictionary<int, bool> ZenithSeedWorlds = new Dictionary<int, bool>();

		public int sherbertStyle;

		public float sherbertStyleTimer;

		public static int SherbR;

		public static int SherbG;

		public static int SherbB;

		public static bool easter;

		public static bool isConfectionerBirthday;

		public static Color SherbertColor => new Color(SherbR, SherbG, SherbB);

		public static TheConfectionRebirth instance = null;

		public static ShaderData GummyWyrmShaderData { get; private set; }

		public override void Load() 
		{
			instance = this;
			ConfectionReflectionUtilities.Load();

			if (!Main.dedServ)
			{
				texOuterHallow = Assets.Request<Texture2D>("Assets/Loading/Outer_Hallow");
				texOuterConfection = Assets.Request<Texture2D>("Assets/Loading/Outer_Confection");
				GummyWyrmShaderData = new(ModContent.Request<Effect>("TheConfectionRebirth/Shaders/GummyWyrmShader", AssetRequestMode.ImmediateLoad), "GummyWyrmPass");
				Main.Chroma.RegisterShader(new ConfectionSurfaceShader(), ConfectionConditions.InConfectionMenu, ShaderLayer.Menu);
				Main.Chroma.RegisterShader(new ConfectionSurfaceShader(), ConfectionConditions.SurfaceBiome.Confection, ShaderLayer.BiomeModifier);
				Main.Chroma.RegisterShader(new UndergroundConfectionShader(), ConfectionConditions.UndergroundBiome.Confection, ShaderLayer.Biome);
				Main.Chroma.RegisterShader(new IceShader(new Color(60, 25, 10), new Color(230, 90, 20)), ConfectionConditions.UndergroundBiome.ConfectionIce, ShaderLayer.BiomeModifier);
				Main.Chroma.RegisterShader(new DesertShader(new Color(17, 11, 10), new Color(200, 90, 50)), ConfectionConditions.UndergroundBiome.ConfectionDesert, ShaderLayer.BiomeModifier);
			}

			var fractalProfiles = (Dictionary<int, FinalFractalProfile>)typeof(FinalFractalHelper).GetField("_fractalProfiles", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
			fractalProfiles.Add(ModContent.ItemType<TrueSucrosa>(), new FinalFractalProfile(70f, new Color(224, 92, 165))); //Add the True Sucrosa with a pink trail
			fractalProfiles.Add(ModContent.ItemType<Sucrosa>(), new FinalFractalProfile(70f, new Color(224, 92, 165))); //Add the Sucrosa with a pink trail

			// Grass edits
			On_Player.DoesPickTargetTransformOnKill += CreamGrassEdits.PickaxeKillTile;
			IL_Liquid.DelWater += CreamGrassEdits.BurnGrass;
			On_WorldGen.PlantCheck_TryGetNewType += CreamGrassEdits.ConfectionMushroomAndGrassEdit;
			On_WorldGen.PlantCheck_IsBadTypeMatch += CreamGrassEdits.ConfectionGrassBadMatchEdit;
			On_WorldGen.IsFitToPlaceFlowerIn += CreamGrassEdits.Flowerplacement;
			On_WorldGen.PlaceTile += CreamGrassEdits.PlaceLilypadsOatsAndCattails;
			On_Player.MowGrassTile += CreamGrassEdits.LAWWWWNNNNMOOOWWWWWWAAAAAA;
			On_SmartCursorHelper.Step_LawnMower += CreamGrassEdits.SMARTLAWWWWWWNNNNNMOWWWWAAAAASSSSS;
			IL_NPC.Spawner.PostCheckChosenSpawnTile += CreamGrassEdits.LawnSpawnPrevention;
			On_SmartCursorHelper.Step_GrassSeeds += CreamGrassEdits.CreamBeansSmartCursor;

			// Map edits
			IL_MapHelper.GetTileType += ConfectionMapEdits.CactusMapColor;
			On_Main.DrawMapFullscreenBackground += ConfectionMapEdits.On_Main_DrawMapFullscreenBackground;

			// Cattail Edits
			On_WorldGen.PlaceLilyPad += CreamCattailsEdit.LilyPadPreventer;
			IL_WorldGen.CheckCatTail += CreamCattailsEdit.CheckCattailEdit;
			IL_WorldGen.PlaceCatTail += CreamCattailsEdit.PlaceCattailEdit;
			On_WorldGen.GrowCatTail += CreamCattailsEdit.GrowCattailEdit;

			// Lilypad Edits
			IL_WorldGen.CheckLilyPad += CreamLilyPadEdits.CheckLilyPadEdit;
			IL_WorldGen.PlaceLilyPad += CreamLilyPadEdits.PlaceLilyPadEdit;
			On_TileDrawing.DrawSingleTile += CreamLilyPadEdits.LilyPadDrawingPreventer;
			On_Liquid.DelWater += CreamLilyPadEdits.LilyPadCheck;
			On_Main.DrawTileInWater += CreamLilyPadEdits.LilyPadDrawing;

			// Sea oats Edits
			IL_WorldGen.PlantSeaOat += CreamSeaOatsEdits.PlantSeaOatEdit;
			IL_WorldGen.PlaceOasisPlant += CreamSeaOatsEdits.PlaceOasisPlant;

			// Oasis Plant Edits
			On_TileDrawing.DrawMultiTileGrassInWind += OasisPlantsEdit.MultiTileGrassDetour;
			On_WorldGen.PlaceOasisPlant += OasisPlantsEdit.PlantOasisPlantEdit;

			// Waterfall Edits
			IL_WaterfallManager.DrawWaterfall_int_float += ConfectionWaterfallEdits.PreDrawWaterfallModifier;
			IL_WaterfallManager.FindWaterfalls += ConfectionWaterfallEdits.CloudWaterfalls;

			// General Tile Rendering Edits
			IL_TileDrawing.DrawTiles_EmitParticles += TileRenderingEdits.TintTileSparkle;
			On_TileDrawing.DrawMultiTileVinesInWind += TileRenderingEdits.On_TileDrawing_DrawMultiTileVinesInWind;

			// Sandstorm Edits
			IL_Sandstorm.EmitDust += SandstormEdits.CreamsandSandstorm;
			On_Sandstorm.ShowSandstormVisuals += SandstormEdits.ShowSandstormVisuals;

			// Scraper Edits
			On_Player.PlaceThing_PaintScraper_LongMoss += PaintScraperEdits.MossScapper;

			if (ConfectionModCalling.AltLibrary == null)
			{
				// World Creation UI edits
				IL_UIWorldCreation.BuildPage += ConfectionSelectionMenu.ILBuildPage;
				IL_UIWorldCreation.MakeInfoMenu += ConfectionSelectionMenu.ILMakeInfoMenu;
				IL_UIWorldCreation.ShowOptionDescription += ConfectionSelectionMenu.ILShowOptionDescription;
				On_UIWorldCreation.SetDefaultOptions += ConfectionSelectionMenu.OnSetDefaultOptions;
				IL_UIWorldCreation.SetupGamepadPoints += ConfectionSelectionMenu.ILSetUpGamepadPoints;

				// Solution Conversion edits
				On_WorldGen.Convert_int_int_int_bool_bool += SolutionConversionEdits.Convert;

				// World icon edits
				On_UIWorldListItem.ctor += GeneralUIEdits.ConfectionWorldIconEdit;

				// Dryad world% edits
				IL_Lang.GetDryadWorldStatusDialog += DryadPercentageEdits.DryadWorldStatusEdit;
				IL_WorldGen.AddUpAlignmentCounts += DryadPercentageEdits.AddUpAligmenttmodEvilsandGoods;
				IL_WorldGen.CountTiles += DryadPercentageEdits.SettmodvilsandGoods;
			}

			// Worldgen bar edits
			IL_UIGenProgressBar.DrawSelf += GeneralUIEdits.AddGoodToWorldgenBar;
			
			// Loottable Edits
			On_ItemDropDatabase.RegisterBoss_Twins += ConfectionLoottableEdits.On_ItemDropDatabase_RegisterBoss_Twins;
			On_CommonCode.ModifyItemDropFromNPC += ConfectionLoottableEdits.ItemDropColors;
			IL_ItemDropDatabase.GetRulesForItemID += ConfectionLoottableEdits.EditHemoCrateDrops;
			IL_Player.TryGettingDevArmor += ConfectionLoottableEdits.ConfectionDevSets;

			// Background and sky color edits 
			IL_Main.SetBackColor += ConfectionBackgroundEdits.ConfectionBiomeLightColor;
			On_WorldGen.RandomizeBackgroundBasedOnPlayer += ConfectionBackgroundEdits.PreventOtherBackgroundChanges;

			// Shimmer Edits
			IL_Projectile.Damage_PVE_Inner += ShimmerEdits.CosmicCookieReflection;
			On_Projectile.CanBeReflected += ShimmerEdits.CosmicCookieCanBeReflect;
			On_Projectile.Shimmer += ShimmerEdits.OnShimmer;
			On_Item.CanShimmer += ShimmerEdits.CanLSShimmer;

			// Mimic Edit
			IL_NPC.BigMimicSummonCheck += EvilBigMimicEdits.PreventCrimsonMimics;

			// Sherbet Edits
			IL_PlayerDrawLayers.DrawPlayer_27_HeldItem += SherbetDustEdits.SherbertTorchHeldFlameEdit;
			On_Player.ItemCheck_ApplyHoldStyle_Inner += SherbetDustEdits.FlareGunHoldStyle;
			
			// Mount Edits
			On_Mount.Hover += ConfectionMountsEdit.RotatePixieMountHover;

			// NPC Happiness Edits
			IL_ShopHelper.AddHappinessReportText += NPCHappinessTextEdits.EditNPCHappiness;

			// Date and Time Edits
			On_Main.UpdateTime_StartDay += TimeAndDateEdits.StartDay_SpecialDates;

			// NPC Variantion Edits
			On_NPC.BannerID += NPCVariantFixes.VariantBanners;
			On_Main.DrawInfoAccs += NPCVariantFixes.ReplaceCounterLastHit;
			On_NPCKillsTracker.GetKillCount_NPC += NPCVariantFixes.SyncKillCount;

			// Credits Edits
			IL_CreditsRollComposer.FillSegments += ConfectionCreditsEdit.FillCreditSegmentILEdit;
			IL_CreditsRollEvent.TryStartingCreditsRoll += ConfectionCreditsEdit.CreditsRollIngameTimeDurationExtention;
			IL_CreditsRollEvent.UpdateTime += ConfectionCreditsEdit.CreditsRollIngameTimeDurationExtention;
			IL_CreditsRollEvent.SetRemainingTimeDirect += ConfectionCreditsEdit.CreditsRollIngameTimeDurationExtention;
			

			IL_NPC.UpdateCollision += preventModdedSandsharkCollision;
			On_NPC.ApplyTileCollision += SandsharkCollision;
			
			IL_CaptureInterface.ModeChangeSettings.DrawWaterChoices += DrawModdedCaptureIcons;
			On_CaptureBiome.GetCaptureBiome += makeCaptureBiomeSlot;
			On_CaptureInterface.ModeChangeSettings.GetRect += increaseCaptureSettingsHeight;
			IL_CaptureInterface.ModeChangeSettings.Draw += moveCaptureDefaultsText;
			IL_CaptureInterface.ModeChangeSettings.Update += moveCaptureDefaultsHitbox;
			On_NPC.UpdateNPC_CritterSounds += ModNPCCritterSounds;
			
			

			On_AchievementAdvisorCard.IsAchievableInWorld += IsAchieveableInConfectionWorld;
			IL_Recipe.UpdateWhichItemsAreMaterials += RemoveMaterialFromUnusedRecipeGroups;
		}

		public override void Unload() 
		{
			IL_NPC.UpdateCollision -= preventModdedSandsharkCollision;
			On_NPC.ApplyTileCollision -= SandsharkCollision;
			IL_CaptureInterface.ModeChangeSettings.DrawWaterChoices -= DrawModdedCaptureIcons;
			On_CaptureBiome.GetCaptureBiome -= makeCaptureBiomeSlot;
			On_CaptureInterface.ModeChangeSettings.GetRect -= increaseCaptureSettingsHeight;
			IL_CaptureInterface.ModeChangeSettings.Draw -= moveCaptureDefaultsText;
			IL_CaptureInterface.ModeChangeSettings.Update -= moveCaptureDefaultsHitbox;
			On_NPC.UpdateNPC_CritterSounds -= ModNPCCritterSounds;

			On_AchievementAdvisorCard.IsAchievableInWorld -= IsAchieveableInConfectionWorld;
			IL_Recipe.UpdateWhichItemsAreMaterials -= RemoveMaterialFromUnusedRecipeGroups;

			var fractalProfiles = (Dictionary<int, FinalFractalProfile>)typeof(FinalFractalHelper).GetField("_fractalProfiles", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);
			fractalProfiles.Remove(ModContent.ItemType<TrueSucrosa>());
			fractalProfiles.Remove(ModContent.ItemType<Sucrosa>());

			ConfectionReflectionUtilities.Unload();
		}


		public override object Call(params object[] args)
		{
			//For Content creators: Message me (Lion8cake) on discord if you have any mod call suggestions
			return args switch
			{
			["confectionorHallow"] => ConfectionWorldGeneration.confection,
			["SetconfectionorHallow", bool boolean] => ConfectionWorldGeneration.confection = boolean,
			["GetConfection"] => ConfectionWorldGeneration.confection,
			["SetConfection", bool boolean] => ConfectionWorldGeneration.confection = boolean,

			//IDs
			["ConvertsToConfection", int tileID, int num] => ConfectionIDs.Sets.ConvertsToConfection[tileID] = num,
			["SoulofLightOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.SoulofLightOnlyItem[itemID] = flag,
			["SoulofNightOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.SoulofNightOnlyItem[itemID] = flag,
			["DarkShardOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.DarkShardOnlyItem[itemID] = flag,
			["PixieDustOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.PixieDustOnlyItem[itemID] = flag,
			["UnicornHornOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.UnicornHornOnlyItem[itemID] = flag,
			["CrystalShardOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.CrystalShardOnlyItem[itemID] = flag,
			["HallowedBarOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.HallowedBarOnlyItem[itemID] = flag,
			["PrincessFishOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.PrincessFishOnlyItem[itemID] = flag,
			["PrismiteOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.PrismiteOnlyItem[itemID] = flag,
			["ChaosFishOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.ChaosFishOnlyItem[itemID] = flag,
			["HallowedSeedsOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.HallowedSeedsOnlyItem[itemID] = flag,
			["PearlstoneOnlyItem", int itemID, bool flag] => ConfectionIDs.Sets.RecipeBlacklist.PearlstoneOnlyItem[itemID] = flag,
				_ => throw new Exception("TheConfectionRebirth: Unknown mod call, make sure you are calling the right method/field with the right parameters!")
			};
		}

		public static void checkBirthdays()
		{
			DateTime now = DateTime.Now;
			int day = now.Day;
			int month = now.Month;

			bool confectionBirthday = day == 3 && month == 12;
			bool lionsBirthday = day == 2 && month == 10;
			bool darkBirthday = day == 21 && month == 10;
			bool larfBirthday = day == 19 && month == 8;
			bool snickerBirthday = day == 9 && month == 9;
			bool redsBirthday = day == 12 && month == 11;
			bool cenxBirthday = day == 29 && month == 11;

			if (confectionBirthday || lionsBirthday || darkBirthday || larfBirthday || snickerBirthday || redsBirthday || cenxBirthday)
			{
				isConfectionerBirthday = true;
			}
			else
			{
				isConfectionerBirthday = false;
			}
		}

		public static void checkEaster()
		{
			DateTime now = DateTime.Now;
			int year = now.Year;
			int dayOfYear = now.DayOfYear;
			FindEasterTime(year, out int dedDay, out int dedMonth);
			int daySince0 = 0;
			while (dedMonth > 0)
			{
				daySince0 = DateTime.DaysInMonth(year, dedMonth);
				dedMonth--;
			}
			daySince0 += dedDay;
			int rangeAround = 7; //puts a week surrounding before and after easter
			int minDays = daySince0 - rangeAround;
			int maxDays = daySince0 + rangeAround;

			bool isFestiveDay = dayOfYear >= minDays && dayOfYear <= maxDays;

			if (isFestiveDay)
			{
				easter = true;
			}
			else
			{
				easter = false;
			}
		}

		public static void FindEasterTime(int year, out int easterDay, out int easterMonth)
		{
			//Used wikipedia for the calculations over this
			//good greif
			int a = year % 19;
			int b = year % 4;
			int c = year % 7;
			int k = year / 100;
			int p = (13 + 8 * k) / 25;
			int q = k / 4;
			int M = (15 - p + k - q) % 30;
			int N = (4 + k - q) % 7;

			int d = (19 * a + M) % 30;
			int e = (2 * b + 4 * c + 6 * d + N) % 7;

			easterDay = 22 + d + e;
			easterMonth = 3;
			if (easterDay > 31)
			{
				easterMonth++;
				easterDay = d + e - 9;
			}
		}

		#region RecipeGroupMaterialTextPatcher
		private void RemoveMaterialFromUnusedRecipeGroups(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_0099 = null;
			int groupItem_varNum = -1;
			int recipeGround_varNum = -1;

			c.GotoNext(MoveType.After, i => i.MatchLdfld<RecipeGroup>("ValidItems"), i => i.MatchCallvirt(out _), i => i.MatchStloc(out _), i => i.MatchBr(out IL_0099), i => i.MatchLdloca(out recipeGround_varNum), i => i.MatchCall(out _), i => i.MatchStloc(out groupItem_varNum));
			c.EmitLdloca(groupItem_varNum);
			c.EmitLdloca(recipeGround_varNum);
			c.EmitDelegate((ref int item, ref RecipeGroup value) =>
			{
				bool isActuallyUsed = false;
				for (int i = 0; i < Recipe.numRecipes; i++)
				{
					if (Main.recipe[i].HasRecipeGroup(value))
					{
						isActuallyUsed = true;
						break;
					}
				}
				if (isActuallyUsed)
				{
					ItemID.Sets.IsAMaterial[item] = true;
				}
			});
			c.EmitBr(IL_0099);
		}
		#endregion

		#region Achievement edits
		private bool IsAchieveableInConfectionWorld(On_AchievementAdvisorCard.orig_IsAchievableInWorld orig, AchievementAdvisorCard self)
		{
			if (self.achievement.Name == ModContent.GetInstance<DrixerMixer>().Achievement.Name)
			{
				return ConfectionWorldGeneration.confection;
			}
			else if (self.achievement.Name == "DRAX_ATTAX")
			{
				return !ConfectionWorldGeneration.confection;
			}
			return orig.Invoke(self);
		}
		#endregion

		#region Friendly NPC Sounds
		private void ModNPCCritterSounds(On_NPC.orig_UpdateNPC_CritterSounds orig, NPC self)
		{
			orig.Invoke(self);
			if (self.type == ModContent.NPCType<NPCs.Birdnana>() || self.type == ModContent.NPCType<NPCs.Pip>())
			{
				if (!Main.dayTime || !(Main.time < 18000.0))
				{
					return;
				}
				int maxValue = 400;
				if (!Main.rand.NextBool(maxValue))
				{
					return;
				}
				if (!Main.rand.NextBool(3))
				{
					SoundEngine.PlaySound(SoundID.Bird, self.position); //style 14, styles dont exist for sound ID 32 (bird)
				}
				else
				{
					SoundEngine.PlaySound(SoundID.Bird, self.position); //style 18, styles dont exist for sound ID 32 (bird)
				}
			}
			else if (self.type == ModContent.NPCType<NPCs.ChocolateFrog>())
			{
				if ((double)Math.Abs(self.velocity.X) < 0.5 && (!Main.dayTime || (double)self.position.Y > Main.worldSurface * 16.0) && Main.rand.NextBool(200))
				{
					SoundEngine.PlaySound(SoundID.Frog, self.position);
				}
			}
		}
		#endregion

		//TODO: (patch Il edits to be dynamic)
		#region Capture Biome Icons 
		internal static int biomeCaptureCount = 1; //Confection, Confection Desert

		internal static int[] biomeCapturesIndexs = new int[biomeCaptureCount];

		/// <summary>
		/// Sets the Icon texture, the texture's frame's X position, and the icon text. Make sure you check if the captureIconID is yours before editing the icon/frame X
		/// </summary>
		/// <param name="captureIconID"></param>
		/// <param name="iconHitbox"></param>
		/// <param name="mouse"></param>
		/// <param name="iconTexture"></param>
		/// <param name="textureXposition"></param>
		internal void CaptureIconSetInfo(int captureIconID, Rectangle iconHitbox, Point mouse, ref Texture2D iconTexture, ref int textureXposition)
		{
			if (captureIconID == biomeCapturesIndexs[0]) //if icon is our 1st icon
			{
				iconTexture = (Texture2D)Assets.Request<Texture2D>("Assets/ConfectionCaptureBiomeIcon"); //edit texture to be ours
				textureXposition = 0; //frame X for our texture
				if (iconHitbox.Contains(mouse))
				{
					Main.instance.MouseText(Language.GetTextValue("Mods.TheConfectionRebirth.CaptureBiomeChoice.Confection"), 0, 0); //text for our icon
				}
			}
		}

		/// <summary>
		/// returns the capture biome of the current icon loaded. Use chosenbiome to get the icon ID of the icon selected. Return null to set to the default capture biome.
		/// </summary>
		/// <param name="chosenBiome"></param>
		/// <returns></returns>
		internal CaptureBiome? CaptureIconBiomeSettings(int chosenBiome)
		{
			if (chosenBiome == biomeCapturesIndexs[0]) //biomeChoice is bacially the icon ID
			{
				return new CaptureBiome(ModContent.GetInstance<ConfectionSurfaceBackgroundStyle>().Slot, ModContent.GetInstance<CreamWaterStyle>().Slot); //create a new capture biome
			}
			return null;
		}

		private static int maxModdedCaptureCounts = 0;

		private void moveCaptureDefaultsHitbox(ILContext il)
		{
			//offsets the hitbox of the reset to defaults button
			ILCursor c = new(il);
			c.GotoNext(MoveType.After, i => i.MatchMul(), i => i.MatchAdd(), i => i.MatchStfld<Rectangle>("Y"));
			c.EmitLdloc(3); //i
			c.EmitLdloca(1); //ref rect
			c.EmitLdloc(2);
			c.EmitDelegate((int i, ref Rectangle rectangle, int y) =>
			{
				int y2 = y + i * 20;
				if (i == 6)
				{
					rectangle.Y = y2 + 24 * ((int)Math.Ceiling(((double)maxModdedCaptureCounts + 13.00) / 7.00) - 2);
				}
			});
		}

		private void moveCaptureDefaultsText(ILContext il)
		{
			ILCursor c = new(il);
			c.GotoNext(MoveType.After, i => i.MatchCall<Color>("get_White"), i => i.MatchStloc(4)); //offsets the visual placement of the reset to defaults button
			c.EmitLdloc(1); //i
			c.EmitLdloca(0); //ref rect
			c.EmitLdarg(0);
			c.EmitDelegate((int i, ref Rectangle rect, object self) =>
			{
				Rectangle rect2 = GetRect();
				if (i == 6)
				{
					rect.Y = rect2.Y + 24 * ((int)Math.Ceiling(((double)maxModdedCaptureCounts + 13.00) / 7.00) - 2);
				}
			});
			//in code, the icons for the biome settings is actually placed AFTER the reset to defaults button but is visually displaced to be above
			//so here we have to reset back to the original Y so the icons aren't offset
			//c.GotoNext(MoveType.After, i => i.MatchCall("Terraria.UI.Chat.ChatManager", "DrawColorCodedStringWithShadow"), i => i.MatchPop()); //due to an issue with monomod, we are unable to match to these instructions
			c.GotoNext(MoveType.Before, i => i.MatchLdloc1(), i => i.MatchLdcI4(1), i => i.MatchAdd(), i => i.MatchStloc(1));
			c.EmitLdloc(1);
			c.EmitLdloca(0);
			c.EmitLdarg(0);
			c.EmitDelegate((int i, ref Rectangle rect, object self) =>
			{
				Rectangle rect2 = GetRect();
				if (i == 6)
				{
					rect.Y = rect2.Y;
				}
			});
		}

		private Rectangle GetRect()
		{
			Rectangle result = new(0, 0, 224, 170);
			if (Settings.ScreenAnchor == 0)
			{
				result.X = 227 - result.Width / 2;
				result.Y = 80;
			}
			if (maxModdedCaptureCounts > 0)
			{
				result.Height = 170 + 24 * ((int)Math.Ceiling(((double)maxModdedCaptureCounts + 13.00) / 7.00) - 2); //offset the back panel
			}
			return result;
		}

		private Rectangle increaseCaptureSettingsHeight(On_CaptureInterface.ModeChangeSettings.orig_GetRect orig, object self)
		{
			Rectangle rect = orig.Invoke(self);
			if (maxModdedCaptureCounts > 0)
			{
				rect.Height = 170 + 24 * ((int)Math.Ceiling(((double)maxModdedCaptureCounts + 13.00) / 7.00) - 2); //offset the back panel
			}
			return rect;
		}

		private CaptureBiome makeCaptureBiomeSlot(On_CaptureBiome.orig_GetCaptureBiome orig, int biomeChoice)
		{
			CaptureBiome? capture = CaptureIconBiomeSettings(biomeChoice);
			if (capture != null)
			{
				return capture;
			}
			return orig.Invoke(biomeChoice);
		}

		private void DrawModdedCaptureIcons(ILContext il)
		{
			ILCursor c = new ILCursor(il);
			ILLabel IL_01ca = c.DefineLabel();
			ILLabel IL_0000 = c.DefineLabel();

			//add your mod's icons
			//Bit choppy as it uses X of the icon frame to get the mod icon count from all the mods, any other mod that doesnt use this solution may break this edit
			c.GotoNext(MoveType.After, i => i.MatchCall<Rectangle>(".ctor")); //go after the rectangle to save the modded icons to the X, the X gets rewritten down the line but this allows us to get a full collection of all the modded icons added by other mods
			c.EmitLdloca(0); //ref r
			c.EmitDelegate((ref Rectangle r) =>
			{
				int prevCount = r.X; //get the current modded icon count from the rectangle's X
				if (biomeCaptureCount > 0) //check if this mod has more than 0 icons
				{
					for (int p = 0; p < biomeCaptureCount; p++)
					{
						r.X++; //incriment the modded icon count for every icon added
						biomeCapturesIndexs[p] = r.X + 12; //index is saved as modded icon number + 12 (12 is the vanilla icon count
					}
				}
			});

			//add continue loop
			c.GotoNext(MoveType.After, i => i.MatchBeq(out IL_01ca)); //get the continue (ie the step the continue jumps to
			c.MarkLabel(IL_0000); //mark the lable for where the if statement should jump out to 
			c.GotoPrev(MoveType.Before, i => i.MatchLdcI4(1), i => i.MatchBneUn(out _)); //find the i == 1 condition, seperate the i from the i == 1, use the i in the delegate and then inject a new i to not break opcodes
			c.EmitLdloc(0); //r
			c.EmitLdloc(2); //j (or x)
			c.EmitDelegate((int i, Rectangle r, int j) => {
				return i >= ((int)Math.Ceiling(((double)r.X + 13.00) / 7.00) - 1) && j >= (r.X + 13) - (i * 7); //the if statement for the continue statement, this makes all other icons outside of the bounds of whats added to be not drawn
			});
			c.EmitBrtrue(IL_01ca); //if the return was true, continue
			c.EmitBr(IL_0000); //jump to the rest of the code, skipping the 'if (i == 1 && j == 6) { continue; }'
			c.EmitLdloc(1); //readd the i used by the delegate to not break opcodes, despite this code now being unreachable

			//save icon count
			c.GotoNext(MoveType.Before, i => i.MatchLdloca(0), i => i.MatchLdarg(2), i => i.MatchLdfld<Point>("X")); //before r.X is overritten
			c.EmitLdloc(0); //r
			c.EmitDelegate((Rectangle r) =>
			{
				maxModdedCaptureCounts = r.X; //save the maximum number of modded icons, this is to readd this number later as well as to get a local count of all modded icons added
			});

			//Add offset
			//This is to manually add an offset for added icons, vanilla manually adds a 12 pixel offset for the second row but here we use a calculation to offset the X if there is not enough in a row
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(12), i => i.MatchLdloc1(), i => i.MatchMul()); //find where 12 * i is in the r.X calculation
			c.EmitLdloc(1); //i (or y)
			c.EmitDelegate((int outdatedOffset, int i) => //the old offset is here, this is for any other mod as their offset delegate will be used here if modded icons are already added
			{
				if (i >= (int)Math.Ceiling(((double)maxModdedCaptureCounts + 13.00) / 7.00) - 1) //if at the last row
				{
					return (int)(24 * ((double)(7 - ((maxModdedCaptureCounts + 13) - (i * 7))) / 2.00)); //return offset based on the final row count
				}
				return 0; //otherwise return 0 to not offset
			});

			//Modify Textures
			//here mods modify their assets, text and their frame X position of the image, frame X is included for any mod that was to string their icons in a row like Extra 130
			c.GotoNext(MoveType.After, i => i.MatchCall<Color>("get_White"), i => i.MatchPop()); //go after the unused color local variable
			c.EmitLdloc(3); //num2
			c.EmitLdloc(0); //r
			c.EmitLdarg(3); //mouse
			c.EmitLdloca(5); //value
			c.EmitLdloca(6); //x
			c.EmitDelegate((int captureIconID, Rectangle iconHitbox, Point mouse, ref Texture2D iconTexture, ref int textureXposition) =>
			{
				CaptureIconSetInfo(captureIconID, iconHitbox, mouse, ref iconTexture, ref textureXposition);
			});

			//reset mod icon count
			//c.GotoNext(MoveType.After, i => i.MatchCall<Color>("op_Multiply"), i => i.MatchCallvirt<SpriteBatch>("Draw")); //after the last draw call //due to a monomod issue, these instruction matchings do not work well
			c.GotoNext(MoveType.Before, i => i.MatchLdloc2(), i => i.MatchLdcI4(1), i => i.MatchAdd(), i => i.MatchStloc2());
			c.EmitLdloca(0); //ref r
			c.EmitDelegate((ref Rectangle r) =>
			{
				r.X = maxModdedCaptureCounts; //readd the modded icon count to the r.X
			});

			//modify the Y loop
			c.GotoNext(MoveType.After, i => i.MatchLdloc(1), i => i.MatchLdcI4(2)); //find the i < 2
			c.EmitLdloc(0); //r
			c.EmitDelegate((int oldMaxY, Rectangle r) => //as the same as the offset, we get the old maximum Y number as it will also get other mod maximum Y's
			{
				return (int)Math.Ceiling(((double)r.X + 13.00) / 7.00); //calculate the number of rows there are depending on the count of icons
			});
		}
		#endregion

		#region SandsharkEdits
		private void preventModdedSandsharkCollision(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_0175 = c.DefineLabel();
			c.GotoNext(MoveType.After, i => i.MatchLdarg(0), i => i.MatchLdfld<NPC>("type"), i => i.MatchLdcI4(72), i => i.MatchBeq(out IL_0175));
			c.EmitLdarg0();
			c.EmitDelegate((NPC self) =>
			{
				return self.type == ModContent.NPCType<SacchariteSharpnose>();
			});
			c.EmitBrtrue(IL_0175);
		}

		private void SandsharkCollision(On_NPC.orig_ApplyTileCollision orig, NPC self, bool fall, Vector2 cPosition, int cWidth, int cHeight)
		{
			if (self.type == ModContent.NPCType<SacchariteSharpnose>())
			{
				typeof(NPC).GetMethod("Collision_MoveSandshark", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(self, new object[] { fall, cPosition, cWidth, cHeight });
			}
			else
			{
				orig.Invoke(self, fall, cPosition, cWidth, cHeight);
			}
		}
		#endregion
	}
}