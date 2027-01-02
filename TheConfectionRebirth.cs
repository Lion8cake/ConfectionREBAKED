using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using ReLogic.Peripherals.RGB;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Bestiary;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Events;
using Terraria.GameContent.Generation.Dungeon.Features;
using Terraria.GameContent.ItemDropRules;
using Terraria.GameContent.RGB;
using Terraria.GameContent.Skies.CreditsRoll;
using Terraria.GameContent.UI.Elements;
using Terraria.GameContent.UI.States;
using Terraria.Graphics.Capture;
using Terraria.Graphics.Shaders;
using Terraria.Map;
using Terraria.ModLoader;
using Terraria.UI;
using TheConfectionRebirth.Hooks;
using TheConfectionRebirth.Items.Weapons;
using TheConfectionRebirth.ModSupport;
using TheConfectionRebirth.RGB;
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

			var fractalProfiles = ConfectionReflectionUtilities.GetFractaProfiles();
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

				// Normal hardmode V Worldgen Edits
				On_WorldGen.GERunner += ConfectionWorldgenEdits.GERunnerEditer;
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
			
			// Sandshark Edits
			IL_NPC.UpdateCollision += SandSharkEdits.preventModdedSandsharkCollision;
			On_NPC.ApplyTileCollision += SandSharkEdits.SandsharkCollision;
			
			// Capture Setting Edits
			IL_CaptureInterface.ModeChangeSettings.DrawWaterChoices += ConfectionCaptureButtonEdit.DrawModdedCaptureIcons;
			On_CaptureBiome.GetCaptureBiome += ConfectionCaptureButtonEdit.makeCaptureBiomeSlot;
			On_CaptureInterface.ModeChangeSettings.GetRect += ConfectionCaptureButtonEdit.increaseCaptureSettingsHeight;
			IL_CaptureInterface.ModeChangeSettings.Draw += ConfectionCaptureButtonEdit.moveCaptureDefaultsText;
			IL_CaptureInterface.ModeChangeSettings.Update += ConfectionCaptureButtonEdit.moveCaptureDefaultsHitbox;

			// NPC Edits
			On_NPC.UpdateNPC_CritterSounds += ConfectionNPCEdits.ModNPCCritterSounds;
			
			// Achievement Edits
			On_AchievementAdvisorCard.IsAchievableInWorld += ConfectionAchievementEdits.IsAchieveableInConfectionWorld;

			// Recipe Edits
			IL_Recipe.UpdateWhichItemsAreMaterials += ConfectionRecipeEdits.RemoveMaterialFromUnusedRecipeGroups;

			// Tree Edits
			On_WorldGen.GetTileVisualHitbox += ConfectionTreeEdits.HookVisualDisplacement;

			// Worldgen Edits
			On_WorldGen.ConvertSkyIslands += ConfectionWorldgenEdits.On_WorldGen_ConvertSkyIslands;
			On_WorldGen.hardUpdateWorld += ConfectionWorldgenEdits.On_WorldGen_hardUpdateWorld;
			On_WorldGen.UpdateWorld_OvergroundTile += ConfectionWorldgenEdits.On_WorldGen_UpdateWorld_OvergroundTile;
			On_WorldGen.UpdateWorld_UndergroundTile += ConfectionWorldgenEdits.On_WorldGen_UpdateWorld_UndergroundTile;
			On_WorldGen.SpreadDesertWalls += ConfectionWorldgenEdits.On_WorldGen_SpreadDesertWalls;
			On_DungeonGlobalPaintings.Paintings_RandomDungeonPainting += ConfectionWorldgenEdits.NewImpactGen;
			On_WorldGen.nearPicture2 += ConfectionWorldgenEdits.nearImpact2;
			On_WorldGen.PlaceTile += ConfectionWorldgenEdits.placeImpact;
			IL_DungeonGlobalBiomeChests.BiomeChests += ConfectionWorldgenEdits.BiomeChestGen;
		}

		public override void Unload() 
		{
			var fractalProfiles = ConfectionReflectionUtilities.GetFractaProfiles();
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
	}
}