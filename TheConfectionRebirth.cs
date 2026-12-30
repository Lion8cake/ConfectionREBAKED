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
using Terraria.Utilities;
using TheConfectionRebirth.Achievements;
using TheConfectionRebirth.Backgrounds;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.Dusts;
using TheConfectionRebirth.Hooks;
using TheConfectionRebirth.Items;
using TheConfectionRebirth.Items.Accessories;
using TheConfectionRebirth.Items.Weapons;
using TheConfectionRebirth.ModSupport;
using TheConfectionRebirth.NPCs;
using TheConfectionRebirth.Projectiles;
using TheConfectionRebirth.RGB;
using static Terraria.Graphics.Capture.CaptureInterface;
using static Terraria.Graphics.FinalFractalHelper;
using static TheConfectionRebirth.NPCs.ConfectionGlobalNPC;

namespace TheConfectionRebirth
{
	public class TheConfectionRebirth : Mod
	{
		//Edit the following
		//WorldGen.cs
		//PlantCheck (done) (i think) - crimson mushrooms dont convert to yumdrops and vise versa for some dogshit reason - doesnt convert some purity grass correctly
		//TileFrame - Vines dont properly convert - works only if fps is lower than 30 //Im not the only one having this issue it seems //Update, issue with tml and the TileFrame method being too big
		//TODO: use tmods conversion set or smth idk havent used it before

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
			
			
			On_ItemDropDatabase.RegisterBoss_Twins += On_ItemDropDatabase_RegisterBoss_Twins;
			
			IL_Main.SetBackColor += ConfectionBiomeLightColor;
			IL_Projectile.Damage += CosmicCookieReflection;
			On_Projectile.CanBeReflected += CosmicCookieCanBeReflect;
			On_Projectile.Shimmer += OnShimmer;
			IL_NPC.BigMimicSummonCheck += PreventCrimsonMimics;
			IL_Player.TryGettingDevArmor += ConfectionDevSets;
			On_PlayerDrawLayers.DrawPlayer_09_Wings += PreventWingDrawing;

			IL_PlayerDrawLayers.DrawPlayer_27_HeldItem += SherbertTorchHeldFlameEdit;
			On_Player.ItemCheck_ApplyHoldStyle_Inner += FlareGunHoldStyle;
			On_WorldGen.RandomizeBackgroundBasedOnPlayer += PreventOtherBackgroundChanges;
			
			On_Mount.Hover += RotatePixieMountHover;
			IL_ShopHelper.AddHappinessReportText += EditNPCHappiness;
			On_Main.UpdateTime_StartDay += StartDay_SpecialDates;
			On_NPC.BannerID += VariantBanners;
			On_Main.DrawInfoAccs += ReplaceCounterLastHit;
			IL_CreditsRollComposer.FillSegments += FillCreditSegmentILEdit;
			IL_CreditsRollEvent.TryStartingCreditsRoll += CreditsRollIngameTimeDurationExtention;
			IL_CreditsRollEvent.UpdateTime += CreditsRollIngameTimeDurationExtention;
			IL_CreditsRollEvent.SetRemainingTimeDirect += CreditsRollIngameTimeDurationExtention;
			On_NPCKillsTracker.GetKillCount_NPC += SyncKillCount;
			IL_NPC.UpdateCollision += preventModdedSandsharkCollision;
			On_NPC.ApplyTileCollision += SandsharkCollision;
			On_CommonCode.ModifyItemDropFromNPC += ItemDropColors;
			IL_CaptureInterface.ModeChangeSettings.DrawWaterChoices += DrawModdedCaptureIcons;
			On_CaptureBiome.GetCaptureBiome += makeCaptureBiomeSlot;
			On_CaptureInterface.ModeChangeSettings.GetRect += increaseCaptureSettingsHeight;
			IL_CaptureInterface.ModeChangeSettings.Draw += moveCaptureDefaultsText;
			IL_CaptureInterface.ModeChangeSettings.Update += moveCaptureDefaultsHitbox;
			On_NPC.UpdateNPC_CritterSounds += ModNPCCritterSounds;
			IL_ItemDropDatabase.GetRulesForItemID += EditHemoCrateDrops;
			On_Item.CanShimmer += CanLSShimmer;

			On_AchievementAdvisorCard.IsAchievableInWorld += IsAchieveableInConfectionWorld;
			IL_Recipe.UpdateWhichItemsAreMaterials += RemoveMaterialFromUnusedRecipeGroups;
		}

		public override void Unload() 
		{
			On_ItemDropDatabase.RegisterBoss_Twins -= On_ItemDropDatabase_RegisterBoss_Twins;
			IL_Main.SetBackColor -= ConfectionBiomeLightColor;
			IL_Projectile.Damage -= CosmicCookieReflection;
			On_Projectile.CanBeReflected -= CosmicCookieCanBeReflect;
			On_Projectile.Shimmer -= OnShimmer;
			IL_NPC.BigMimicSummonCheck -= PreventCrimsonMimics;
			IL_Player.TryGettingDevArmor -= ConfectionDevSets;
			On_PlayerDrawLayers.DrawPlayer_09_Wings -= PreventWingDrawing;
			IL_PlayerDrawLayers.DrawPlayer_27_HeldItem -= SherbertTorchHeldFlameEdit;
			On_Player.ItemCheck_ApplyHoldStyle_Inner -= FlareGunHoldStyle;
			On_WorldGen.RandomizeBackgroundBasedOnPlayer -= PreventOtherBackgroundChanges;
			On_Mount.Hover -= RotatePixieMountHover;
			IL_ShopHelper.AddHappinessReportText -= EditNPCHappiness;
			On_Main.UpdateTime_StartDay -= StartDay_SpecialDates;
			On_NPC.BannerID -= VariantBanners;
			On_Main.DrawInfoAccs -= ReplaceCounterLastHit;
			IL_CreditsRollComposer.FillSegments -= FillCreditSegmentILEdit;
			IL_CreditsRollEvent.TryStartingCreditsRoll -= CreditsRollIngameTimeDurationExtention;
			IL_CreditsRollEvent.UpdateTime -= CreditsRollIngameTimeDurationExtention;
			IL_CreditsRollEvent.SetRemainingTimeDirect -= CreditsRollIngameTimeDurationExtention;
			On_NPCKillsTracker.GetKillCount_NPC -= SyncKillCount;
			IL_NPC.UpdateCollision -= preventModdedSandsharkCollision;
			On_NPC.ApplyTileCollision -= SandsharkCollision;
			On_CommonCode.ModifyItemDropFromNPC -= ItemDropColors;
			IL_CaptureInterface.ModeChangeSettings.DrawWaterChoices -= DrawModdedCaptureIcons;
			On_CaptureBiome.GetCaptureBiome -= makeCaptureBiomeSlot;
			On_CaptureInterface.ModeChangeSettings.GetRect -= increaseCaptureSettingsHeight;
			IL_CaptureInterface.ModeChangeSettings.Draw -= moveCaptureDefaultsText;
			IL_CaptureInterface.ModeChangeSettings.Update -= moveCaptureDefaultsHitbox;
			On_NPC.UpdateNPC_CritterSounds -= ModNPCCritterSounds;
			IL_ItemDropDatabase.GetRulesForItemID -= EditHemoCrateDrops;
			On_Item.CanShimmer -= CanLSShimmer;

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

		#region CanShimmerLSLock
		private bool CanLSShimmer(On_Item.orig_CanShimmer orig, Item self)
		{
			if (self.type == ModContent.ItemType<DimensionSplit>() && !NPC.downedMoonlord)
			{
				return false;
			}
			return orig.Invoke(self);
		}
		#endregion

		#region Hematic crate drop changer
		private void EditHemoCrateDrops(ILContext il)
		{
			ILCursor c = new(il);
			int iItemDropRule_locVar = -1;
			c.GotoNext(MoveType.Before, i => i.MatchLdloc(out _), i => i.MatchLdloc(out iItemDropRule_locVar), i => i.MatchCallvirt<List<IItemDropRule>>(nameof(List<IItemDropRule>.AddRange)));
			c.EmitLdloca(iItemDropRule_locVar);
			c.EmitLdarg(1);
			c.EmitDelegate((ref List<IItemDropRule> value, int itemID) =>
			{
				List<IItemDropRule> value2 = [.. value];
				if (itemID == ItemID.CrimsonFishingCrateHard)
				{
					foreach (IItemDropRule dropRule in value)
					{
						if (dropRule is AlwaysAtleastOneSuccessDropRule)
						{
							AlwaysAtleastOneSuccessDropRule drop2 = (AlwaysAtleastOneSuccessDropRule)dropRule;
							for (int i = 0; i < drop2.rules.Length; i++)
							{
								if (drop2.rules[i] is CommonDropNotScalingWithLuck)
								{
									int index = value.IndexOf(dropRule);
									if (((CommonDropNotScalingWithLuck)drop2.rules[i]).itemId == ItemID.SoulofNight)
									{
										((CommonDropNotScalingWithLuck)((AlwaysAtleastOneSuccessDropRule)dropRule).rules[i]).itemId = ModContent.ItemType<SoulofSpite>();
										value2[index] = dropRule;
									}
								}
							}
						}
					}
				}
				value = [.. value2];
			});
		}
		#endregion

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

		private void ItemDropColors(On_CommonCode.orig_ModifyItemDropFromNPC orig, NPC npc, int itemIndex)
		{
			WorldItem item = Main.item[itemIndex];
			if (item.type == ItemID.SharkFin && npc.type == ModContent.NPCType<SacchariteSharpnose>())
			{
				item.color = new Color(182, 115, 82, 255);
				NetMessage.SendData(MessageID.ItemTweaker, -1, -1, null, itemIndex, 1f);
			}
			else
			{
				orig.Invoke(npc, itemIndex);
			}
		}
		#endregion

		#region credits
		private SegmentInforReport PlaySegment_ModdedTextRoll(CreditsRollComposer self, int startTime, string sourceCategory, Vector2 anchorOffset = default(Vector2))
		{
			//We have our own text roll segment due to tmodloader using Hjson instead of json meaning that sometimes the order of names becomes backwards
			//if you want to use vanilla text for some reason i would recomend that you reflect CreditsRollComposer.PlaySegment_TextRoll
			List<IAnimationSegment> _segments = (List<IAnimationSegment>)typeof(CreditsRollComposer).GetField("_segments", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance).GetValue(self);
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

		private SegmentInforReport PlaySegment_LionEightCake_HungryStyalist(CreditsRollComposer self, int startTime, Vector2 sceneAnchorPosition)
		{
			//Our own animation, reffer to the Terraria.GameContent.Skies.Credits.CreditsRollComposer for examples of used and unused animations
			List<IAnimationSegment> _segments = (List<IAnimationSegment>)typeof(CreditsRollComposer).GetField("_segments", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance).GetValue(self);
			Vector2 _backgroundOffset = (Vector2)typeof(CreditsRollComposer).GetField("_backgroundOffset", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance).GetValue(self);
			Vector2 _originAtBottom = (Vector2)typeof(CreditsRollComposer).GetField("_originAtBottom", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance).GetValue(self);
			Vector2 _emoteBubbleOffsetWhenOnRight = (Vector2)typeof(CreditsRollComposer).GetField("_emoteBubbleOffsetWhenOnRight", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance).GetValue(self);
			Vector2 _emoteBubbleOffsetWhenOnLeft = (Vector2)typeof(CreditsRollComposer).GetField("_emoteBubbleOffsetWhenOnLeft", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance).GetValue(self);
			Vector2 GetSceneFixVector = (Vector2)typeof(CreditsRollComposer).GetMethod("GetSceneFixVector", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static).Invoke(self, new object[] { });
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

		private void FillCreditSegmentILEdit(ILContext il)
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

		private void CreditsRollIngameTimeDurationExtention(ILContext il)
		{
			ILCursor c = new ILCursor(il); //place a IL cursor
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(28800)); //Look for a LDC I4 instruction with 28800 (all timers use this)
			c.EmitDelegate((int maxDuration) => maxDuration + 60 * 35); //Adds ontop of the max duration to account for the custom credits
		}
		#endregion

		//Reminder, may be unstable (idk its been 6 months)
		#region NPCTypeVariantsFixes
		private void ReplaceCounterLastHit(On_Main.orig_DrawInfoAccs orig, Main self)
		{
			int lastHitType = Main.LocalPlayer.lastCreatureHit;
			if (lastHitType == ModContent.NPCType<BirthdayCookie>())
			{
				Main.LocalPlayer.lastCreatureHit = ModContent.NPCType<Rollercookie>();
			}
			if (lastHitType == ModContent.NPCType<Sprinkler>() || 
				lastHitType == ModContent.NPCType<Sprinkling_Halloween1>() || 
				lastHitType == ModContent.NPCType<Sprinkler_Halloween1>() ||
				lastHitType == ModContent.NPCType<Sprinkling_Halloween2>() ||
				lastHitType == ModContent.NPCType<Sprinkler_Halloween2>() ||
				lastHitType == ModContent.NPCType<Sprinkling_Xmas>() ||
				lastHitType == ModContent.NPCType<Sprinkler_Xmas>())
			{
				Main.LocalPlayer.lastCreatureHit = ModContent.NPCType<Sprinkling>();
			}
			orig.Invoke(self);
		}

		private int VariantBanners(On_NPC.orig_BannerID orig, NPC self)
		{
			int currentType = orig.Invoke(self);
			if (currentType == ModContent.NPCType<BirthdayCookie>())
			{
				currentType = ModContent.NPCType<Rollercookie>();
			}
			if (currentType == ModContent.NPCType<Sprinkling_Halloween1>() ||
				currentType == ModContent.NPCType<Sprinkling_Halloween2>() ||
				currentType == ModContent.NPCType<Sprinkling_Xmas>())
			{
				currentType = ModContent.NPCType<Sprinkling>();
			}
			if (currentType == ModContent.NPCType<Sprinkler>() || 
				currentType == ModContent.NPCType<Sprinkler_Halloween1>() || 
				currentType == ModContent.NPCType<Sprinkler_Halloween2>() || 
				currentType == ModContent.NPCType<Sprinkler_Xmas>())
			{
				currentType = NPCID.None; //Prevents sprinklers from counting as a kill for sprinklings when killed
			}
			return currentType;
		}

		private int SyncKillCount(On_NPCKillsTracker.orig_GetKillCount_NPC orig, NPCKillsTracker self, NPC npc)
		{
			int prevKills = orig.Invoke(self, npc);
			if (npc.type == ModContent.NPCType<Sprinkling>() || npc.type == ModContent.NPCType<Sprinkler>())
			{
				return self.GetKillCount(ContentSamples.NpcBestiaryCreditIdsByNpcNetIds[ModContent.NPCType<Sprinkling>()]);
			}
			return prevKills;
		}
		#endregion

		#region SpecialTimesandDates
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

		private void StartDay_SpecialDates(On_Main.orig_UpdateTime_StartDay orig, ref bool stopEvents)
		{
			checkEaster();
			checkBirthdays();
			if (Main.drunkWorld && Main.netMode != NetmodeID.MultiplayerClient)
			{
				ConfectionWorldGeneration.confection = !ConfectionWorldGeneration.confection;
			}
			orig.Invoke(ref stopEvents);
		}
		#endregion

		#region Edit Happiness text
		private void EditNPCHappiness(ILContext il)
		{
			ILCursor c = new(il);
			int textVW_numVar = -1;
			int text_varNum = -1;
			c.GotoNext(i => i.MatchLdloc(out text_varNum), i => i.MatchLdstr("Transformed"));
			c.GotoNext(MoveType.After, i => i.MatchCall("Terraria.Localization.Language", "GetTextValueWith"), i => i.MatchStloc(out textVW_numVar));
			c.EmitLdloca(textVW_numVar);
			c.EmitLdloc(text_varNum);
			c.EmitLdarg(1);
			c.EmitLdarg(2);
			c.EmitDelegate((ref string textValueWith, string targetNPC, string textKeyInCategory, object substitutes) =>
			{
				string valueToCheck = substitutes == null ? "" : substitutes.ToString();
				bool inConfection = valueToCheck.Contains(Language.GetTextValue("Mods.TheConfectionRebirth.Biomes.ConfectionBiome.TownNPCDialogueName"));
				bool nurse = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_Nurse";
				bool bartender = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_DD2Bartender";
				bool partyGrill = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_PartyGirl";
				bool wizard = textKeyInCategory == "LikeBiome" && targetNPC == "TownNPCMood_Wizard";
				bool clothier = textKeyInCategory == "DislikeBiome" && targetNPC == "TownNPCMood_Clothier";
				bool witchDoctor = textKeyInCategory == "DislikeBiome" && targetNPC == "TownNPCMood_WitchDoctor";
				bool taxCollector = textKeyInCategory == "DislikeBiome" && targetNPC == "TownNPCMood_TaxCollector";
				
				if ((nurse || bartender || partyGrill || wizard || clothier || witchDoctor || taxCollector) && inConfection)
				{
					textValueWith = Language.GetTextValueWith("Mods.TheConfectionRebirth." + targetNPC + "." + textKeyInCategory + "_Confection", substitutes);
				}
			});
		}
		#endregion

		#region Pixie Mount
		private bool RotatePixieMountHover(On_Mount.orig_Hover orig, Mount self, Player mountedPlayer)
		{
			bool flag = orig.Invoke(self, mountedPlayer);
			if (self._type == ModContent.MountType<Mounts.PixieStickMount>())
			{
				float value = (0f - mountedPlayer.velocity.Y) / self._data.dashSpeed;
				value = MathHelper.Clamp(value, -1f, 1f);
				float value2 = mountedPlayer.velocity.X / self._data.dashSpeed;
				value2 = MathHelper.Clamp(value2, -1f, 1f);
				float num12 = -(float)Math.PI / 16f * value * (float)mountedPlayer.direction;
				float num3 = (float)Math.PI / 16f * value2;
				float fullRotation3 = num12 + num3;
				mountedPlayer.fullRotation = fullRotation3;
				mountedPlayer.fullRotationOrigin = new Vector2((float)(mountedPlayer.width / 2), (float)mountedPlayer.height);
			}
			return flag;
		}
		#endregion

		#region Prevent forest background randomising when in the confection
		private void PreventOtherBackgroundChanges(On_WorldGen.orig_RandomizeBackgroundBasedOnPlayer orig, UnifiedRandom random, Player player)
		{
			if (player.InModBiome<ConfectionBiome>() && !player.ZoneDesert)
			{
				WorldGen.BackgroundsCache.UpdateCache();
			}
			else
			{
				orig.Invoke(random, player);
			}
		}
		#endregion

		#region Sherbet Flare Flare Gun hold out dust
		private void FlareGunHoldStyle(On_Player.orig_ItemCheck_ApplyHoldStyle_Inner orig, Player self, float mountOffset, Item sItem, Rectangle heldItemFrame)
		{
			orig.Invoke(self, mountOffset, sItem, heldItemFrame);
			if (sItem.holdStyle == 1 && !self.pulley)
			{
				if (!Main.dedServ && sItem.type == ItemID.FlareGun)
				{
					float x = self.position.X + (float)(self.width / 2) + (float)(38 * self.direction);
					if (self.direction == 1)
					{
						x -= 10f;
					}
					float y = self.MountedCenter.Y - 4f * self.gravDir;
					if (self.gravDir == -1f)
					{
						y -= 8f;
					}
					self.RotateRelativePoint(ref x, ref y);
					int num3 = 0;
					for (int i = 54; i < 58; i++)
					{
						if (self.inventory[i].stack > 0 && self.inventory[i].ammo == 931)
						{
							num3 = self.inventory[i].type;
							break;
						}
					}
					if (num3 == 0)
					{
						for (int j = 0; j < 54; j++)
						{
							if (self.inventory[j].stack > 0 && self.inventory[j].ammo == 931)
							{
								num3 = self.inventory[j].type;
								break;
							}
						}
					}
					if (num3 == ModContent.ItemType<Items.Weapons.SherbetFlare>())
					{
						int num4 = Dust.NewDust(new Vector2(x, y + self.gfxOffY), 6, 6, ModContent.DustType<SherbetDust>(), 0f, 0f, 100, default(Color), 1.6f);
						Main.dust[num4].noGravity = true;
						Main.dust[num4].velocity.Y -= 4f * self.gravDir;
						Main.dust[num4].color = SherbertColor;
						Main.dust[num4].scale *= 0.5f;
						Dust obj = Main.dust[num4];
						obj.velocity *= 0.75f;
					}
				}
			}
		}
		#endregion

		#region Sherbert Torch Held Flame Edit
		private void SherbertTorchHeldFlameEdit(ILContext il)
		{
			ILCursor c = new(il);
			int num_varNum = -1;
			int color4_varNum = -1;
			c.GotoNext(i => i.MatchLdloc(out _), i => i.MatchLdfld<Item>("type"), i => i.MatchStloc(out num_varNum));
			c.GotoNext(MoveType.After, i => i.MatchLdloca(out color4_varNum), i => i.MatchLdcI4(100), i => i.MatchLdcI4(100), i => i.MatchLdcI4(100), i => i.MatchLdcI4(0), i => i.MatchCall<Color>(".ctor"), 
				i => i.MatchLdcI4(7), i => i.MatchStloc(out _),
				i => i.MatchLdcR4(1f), i => i.MatchStloc(out _),
				i => i.MatchLdcR4(0), i => i.MatchStloc(out _));
			c.EmitLdloc(num_varNum);
			c.EmitLdloca(color4_varNum);
			c.EmitDelegate((int num, ref Color color4) =>
			{
				if (num == ModContent.ItemType<Items.Placeable.SherbetTorch>())
				{
					color4 = new Color(SherbR, SherbG, SherbB, 0);
				}
			});
		}
		#endregion

		#region Prevent Wing Rendering (WHY DOES TMOD NOT SUPPORT THIS????)
		private void PreventWingDrawing(On_PlayerDrawLayers.orig_DrawPlayer_09_Wings orig, ref PlayerDrawSet drawinfo)
		{
			if (drawinfo.drawPlayer.wings == ModContent.GetInstance<WildAiryBlue>().Item.wingSlot)
			{
				return;
			}
			orig.Invoke(ref drawinfo);
		}
		#endregion

		#region Drop Confection Dev Sets
		private void ConfectionDevSets(ILContext il)
		{
			ILCursor c = new ILCursor(il);
			c.GotoNext(MoveType.After, i => i.MatchCall<Main>("get_rand"), i => i.MatchLdcI4(18));
			c.EmitDelegate((int oldVal) => {
				int currentDevsetCount = 1; //we only have 1 dev set
				return oldVal + currentDevsetCount;
			});
			c.GotoNext(MoveType.After, i => i.MatchLdloc(out _), i => i.MatchSwitch(out _));
			c.EmitLdarg1();
			c.EmitLdarg0();
			c.EmitDelegate((IEntitySource source, Player player) => //emitting this delegate after the switch basically gives the switch a default to land to if no other options are chosen
			{
				//no need for a second switch as we only have 1 dev set
				player.QuickSpawnItem(source, ModContent.ItemType<Items.Armor.SnickerDevOutfit.ConeHead>());
				player.QuickSpawnItem(source, ModContent.ItemType<Items.Armor.SnickerDevOutfit.Knickercobbler>());
				player.QuickSpawnItem(source, ModContent.ItemType<Items.Armor.SnickerDevOutfit.Unicookie>());
			});
		}
		#endregion

		//TODO: dynamically retrive var nums
		#region Stop Key of Night spawning Crimson Mimics and add modded keys
		private void PreventCrimsonMimics(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel label = c.DefineLabel();
			//key of light
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(0), i => i.MatchBle(out _));
			c.EmitLdloc(0);
			c.EmitLdloc(4);
			c.EmitDelegate((int num, int i) =>
			{
				return Main.chest[num].item[i].type == ModContent.ItemType<KeyofDelight>() || Main.chest[num].item[i].type == ModContent.ItemType<KeyofSpite>();
			});
			c.EmitBrtrue(label);

			c.GotoNext(MoveType.After, i => i.MatchLdcI4(3092), i => i.MatchBneUn(out _));
			c.MarkLabel(label);

			c.GotoNext(MoveType.After, i => i.MatchStloc1());
			c.EmitLdloc(0);
			c.EmitLdloc(4);
			c.EmitLdarg(2);
			c.EmitDelegate((int num, int i, Player user) =>
			{
				if (Main.chest[num].item[i].type == ModContent.ItemType<KeyofDelight>() || Main.chest[num].item[i].type == ModContent.ItemType<KeyofSpite>())
				{
					Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType = Main.chest[num].item[i].type;
				}
			});

			c.GotoNext(MoveType.After, i => i.MatchLdcI4(475), i => i.MatchStloc(8));
			c.EmitLdloca(8); //NPC type
			c.EmitLdloca(2); //evil check
			c.EmitLdloca(1); //good check
			c.EmitLdarg(2);
			c.EmitDelegate((ref int npcType, ref int isEvilMimic, ref int isGoodMimic, Player user) =>
			{
				if (isEvilMimic == 1)
				{
					npcType = NPCID.BigMimicCorruption; 
				}
				if (isGoodMimic == 1 && Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType > ItemID.None) //all modded keys go here because of weird logic the key of night's IL code is done by preventing easy access to making an 'or' statement
				{
					npcType = Main.player[user.whoAmI].GetModPlayer<ConfectionPlayer>().mimicSpawnKeyType == ModContent.ItemType<KeyofSpite>() ? NPCID.BigMimicCrimson : ModContent.NPCType<BigMimicConfection>();
				}
				isEvilMimic = 0;
			});
		}
		#endregion

		#region Projectile Shimmer Interactions
		private void OnShimmer(On_Projectile.orig_Shimmer orig, Projectile self)
		{
			Projectile Projectile = self;
			if ((Projectile.type == ModContent.ProjectileType<Projectiles.CreamofKickin>()) && (Projectile.ai[0] == 2f || Projectile.ai[0] == 4f))
			{
				return;
			}
			if (Projectile.type == ModContent.ProjectileType<Projectiles.CreamofKickin>())
			{
				if (Projectile.velocity.Y > 0f)
				{
					Projectile.velocity.Y *= -1f;
					Projectile.netUpdate = true;
				}
				Projectile.velocity.Y -= 0.4f;
				if (Projectile.velocity.Y < -8f)
				{
					Projectile.velocity.Y = -8f;
				}
			}
			orig.Invoke(self);
		}
		#endregion

		#region Star Cannon Projectile addition
		private bool CosmicCookieCanBeReflect(On_Projectile.orig_CanBeReflected orig, Projectile self)
		{
			if (self.active && self.friendly && !self.hostile && self.damage > 0)
			{
				if (self.type == ModContent.ProjectileType<CosmicCookie>())
				{
					return true;
				}
			}
			return orig.Invoke(self);
		}

		private void CosmicCookieReflection(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel lable = c.DefineLabel();
			c.GotoNext(MoveType.After, i => i.MatchLdarg0(), i => i.MatchLdfld<Projectile>("type"), i => i.MatchLdcI4(955), i => i.MatchBeq(out lable));
			c.EmitLdarg0();
			c.EmitLdfld(typeof(Projectile).GetField("type"));
			c.EmitDelegate((int type) =>
			{
				return type == ModContent.ProjectileType<CosmicCookie>();
			});
			c.EmitBrtrue(lable);
		}
		#endregion

		#region BiomeColor
		private void ConfectionBiomeLightColor(ILContext il)
		{
			ILCursor c = new(il);
			int bgColorSet_varNum = -1;
			c.GotoNext(i => i.MatchCall<Color>("get_White"), i => i.MatchStloc(out bgColorSet_varNum));
			c.GotoNext(MoveType.After, i => i.MatchLdarg(2), i => i.MatchLdloc(out _), i => i.MatchConvU1(), i => i.MatchCall<Color>("set_B"),
				i => i.MatchLdcI4(15), i => i.MatchStloc(out _));
			c.EmitLdloca(bgColorSet_varNum);
			c.EmitLdarga(1);
			c.EmitDelegate((ref Color bgColorToSet, ref Color sunColor) =>
			{
				float ConfectionBiomeInfluence = (float)ModContent.GetInstance<ConfectionBiomeTileCount>().confectionBlockCount / (float)ConfectionBiomeTileCount.ConfectionTileMax;
				if (MenuLoader.CurrentMenu.Name == ModContent.GetInstance<ConfectionMenu>().Name)
				{
					ModContent.GetInstance<ConfectionMenu>().menuScreenTint += 20;
					if (ModContent.GetInstance<ConfectionMenu>().menuScreenTint >= ConfectionBiomeTileCount.ConfectionTileMax)
					{
						ModContent.GetInstance<ConfectionMenu>().menuScreenTint = ConfectionBiomeTileCount.ConfectionTileMax;
					}
				}
				else
				{
					ModContent.GetInstance<ConfectionMenu>().menuScreenTint -= 20;
					if (ModContent.GetInstance<ConfectionMenu>().menuScreenTint < 0)
					{
						ModContent.GetInstance<ConfectionMenu>().menuScreenTint = 0;
					}
				}
				if (Main.gameMenu)
				{
					ConfectionBiomeInfluence = (float)ModContent.GetInstance<ConfectionMenu>().menuScreenTint / (float)ConfectionBiomeTileCount.ConfectionTileMax;
				}
				if (ConfectionBiomeInfluence > 0f)
				{
					float num10 = ConfectionBiomeInfluence;
					if (num10 > 1f)
					{
						num10 = 1f;
					}
					int r = bgColorToSet.R;
					int g = bgColorToSet.G;
					int b = bgColorToSet.B;
					r -= (int)(10f * num10 * (bgColorToSet.R / 255f));
					g -= (int)(60f * num10 * (bgColorToSet.G / 255f));
					b -= (int)(40f * num10 * (bgColorToSet.B / 255f));
					if (r < 15)
					{
						r = 15;
					}
					if (g < 15)
					{
						g = 15;
					}
					if (b < 15)
					{
						b = 15;
					}
					DontStarveSeed.FixBiomeDarkness(ref bgColorToSet, ref r, ref g, ref b);
					bgColorToSet.R = (byte)r;
					bgColorToSet.G = (byte)g;
					bgColorToSet.B = (byte)b;
					r = sunColor.R;
					g = sunColor.G;
					b = sunColor.B;
					r -= (int)(100f * num10 * (sunColor.R / 255f));
					g -= (int)(100f * num10 * (sunColor.G / 255f));
					b -= (int)(0f * num10 * (sunColor.B / 255f));
					if (r < 15)
					{
						r = 15;
					}
					if (g < 15)
					{
						g = 15;
					}
					if (b < 15)
					{
						b = 15;
					}
					sunColor.R = (byte)r;
					sunColor.G = (byte)g;
					sunColor.B = (byte)b;
				}
			});
		}
		#endregion

		#region TwinsDropDetour
		private void On_ItemDropDatabase_RegisterBoss_Twins(On_ItemDropDatabase.orig_RegisterBoss_Twins orig, ItemDropDatabase self)
		{
			orig.Invoke(self);
			LeadingConditionRule leadingConditionRule = new LeadingConditionRule(new Conditions.MissingTwin());
			LeadingConditionRule leadingConditionRule2 = new LeadingConditionRule(new Conditions.NotExpert());
			LeadingConditionRule leadingConditionRule3 = new LeadingConditionRule(new DrunkWorldIsNotActive());
			LeadingConditionRule ConfectionCondition = new LeadingConditionRule(new ConfectionDropRule());
			LeadingConditionRule HallowCondition = new LeadingConditionRule(new HallowDropRule());
			LeadingConditionRule DrunkCondition = new LeadingConditionRule(new DrunkWorldIsActive());
			leadingConditionRule.OnSuccess(leadingConditionRule2);
			leadingConditionRule2.OnSuccess(leadingConditionRule3);
			leadingConditionRule3.OnSuccess(ConfectionCondition);
			leadingConditionRule3.OnSuccess(HallowCondition);
			leadingConditionRule2.OnSuccess(DrunkCondition);
			ConfectionCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.NeapoliniteOre>(), 1, 15 * 5, 30 * 5));
			HallowCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.HallowedOre>(), 1, 15 * 5, 30 * 5));
			DrunkCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.HallowedOre>(), 1, 8 * 5, 15 * 5));
			DrunkCondition.OnSuccess(ItemDropRule.Common(ModContent.ItemType<Items.Placeable.NeapoliniteOre>(), 1, 8 * 5, 15 * 5));
			self.RegisterToMultipleNPCs(leadingConditionRule, 126, 125);
		}
		#endregion
	}
}