using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.GameContent.Animations;
using Terraria.GameContent.Drawing;
using Terraria.GameContent.Skies.CreditsRoll;
using Terraria.GameContent.UI.Elements;
using Terraria.Graphics;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.Utilities;
using static Terraria.GameContent.TilePaintSystemV2;
using static Terraria.Graphics.FinalFractalHelper;
using static Terraria.WaterfallManager;

namespace TheConfectionRebirth 
{
	public static class ConfectionReflectionUtilities
	{
		public static void Load()
		{
			_reflectedSpecialPointSpecialPositions = typeof(TileDrawing).GetField("_specialPositions", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedSpecialPointSpecialsCount = typeof(TileDrawing).GetField("_specialsCount", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedVineRootPositions = typeof(TileDrawing).GetField("_vineRootsPositions", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedCards = typeof(AchievementAdvisor).GetField("_cards", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedIsLoading = typeof(ModLoader).GetField("isLoading", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedBGScale = typeof(Main).GetField("bgScale", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedScreenOff = typeof(Main).GetField("screenOff", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedBGParallax = typeof(Main).GetField("bgParallax", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedBGTopY = typeof(Main).GetField("bgTopY", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedSCAdj = typeof(Main).GetField("scAdj", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedBGWidthScaled = typeof(Main).GetField("bgWidthScaled", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedBGStartX = typeof(Main).GetField("bgStartX", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedBGLoops = typeof(Main).GetField("bgLoops", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedColorOfSurfaceBackgroundsModified = typeof(Main).GetField("ColorOfSurfaceBackgroundsModified", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_reflectedGetShimmerEquivalentType = typeof(Item).GetMethod("GetShimmerEquivalentType", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public);
			_reflectedFindDecraftAmount = typeof(Item).GetMethod("FindDecraftAmount", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public);
			_reflectedDamage_GetHitbox = typeof(Projectile).GetMethod("Damage_GetHitbox", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedActColor = typeof(Tile).GetMethod("actColor", BindingFlags.Instance | BindingFlags.NonPublic, [ typeof(Color) ]);
			_reflectedWaterfallDist = typeof(WaterfallManager).GetField("waterfallDist", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedRainFrameBackground = typeof(WaterfallManager).GetField("rainFrameBackground", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedRainFrameForeground = typeof(WaterfallManager).GetField("rainFrameForeground", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedWaterfalls = typeof(WaterfallManager).GetField("waterfalls", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedSnowFrameForeground = typeof(WaterfallManager).GetField("snowFrameForeground", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedCheckToSpawnSpider = typeof(NPC.Spawner).GetMethod("CheckToSpiderSpawn", BindingFlags.NonPublic | BindingFlags.Static);
			_reflectedCheckToSpawnUndergroundGnomes = typeof(NPC.Spawner).GetMethod("CheckToSpawnUndergroundGnomes", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedCheckToSpawnUndergroundFairy = typeof(NPC.Spawner).GetMethod("CheckToSpawnUndergroundFairy", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedCheckToSpawnRockGolem = typeof(NPC.Spawner).GetMethod("CheckToSpawnRockGolem", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedDamage_StartIteratingNPC = typeof(Projectile).GetMethod("Damage_StartIteratingNPC", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedDamage_StopIteratingNPC = typeof(Projectile).GetMethod("Damage_StopIteratingNPC", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedTryDoingOnHitEffects = typeof(Projectile).GetMethod("TryDoingOnHitEffects", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedShouldTileShine = typeof(TileDrawing).GetMethod("ShouldTileShine", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedRequests = typeof(TilePaintSystemV2).GetField("_requests", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedCurrentTileDrawInfo = typeof(TileDrawing).GetField("_currentTileDrawInfo", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedDrawBasicTile = typeof(TileDrawing).GetMethod("DrawBasicTile", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedNumTreeShakes = typeof(WorldGen).GetField("numTreeShakes", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedMaxTreeShakes = typeof(WorldGen).GetField("maxTreeShakes", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedTreeShakeX = typeof(WorldGen).GetField("treeShakeX", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedTreeShakeY = typeof(WorldGen).GetField("treeShakeY", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_refectedIsActiveAndNotPaused = typeof(TileDrawing).GetField("_isActiveAndNotPaused", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedLeafFrequency = typeof(TileDrawing).GetField("_leafFrequency", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedRand = typeof(TileDrawing).GetField("_rand", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedHooper = typeof(Wiring).GetMethod("Hopper", BindingFlags.NonPublic | BindingFlags.Static);
			_reflectedTileArray = typeof(WallDrawing).GetField("_tileArray", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedDrawBlackHelper = typeof(WallDrawing).GetField("drawBlackHelper", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedTargets = typeof(SmartCursorHelper).GetField("_targets", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public);
			_reflectedConvert_ActuallyConvertWall = typeof(WorldGen).GetMethod("Convert_ActuallyConvertWall", BindingFlags.NonPublic | BindingFlags.Static);
			_reflectedConvert_ActuallyConvertTile = typeof(WorldGen).GetMethod("Convert_ActuallyConvertTile", BindingFlags.NonPublic | BindingFlags.Static);
			_reflectedConversionRecursionConstructor = typeof(WorldGen).GetNestedType("ConversionRecursion", BindingFlags.NonPublic).GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, types: []);
			_reflectedGrowMoreVines = typeof(WorldGen).GetMethod("GrowMoreVines", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedOasisPlantWaterCheck = typeof(WorldGen).GetMethod("OasisPlantWaterCheck", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedGrowSeaOat = typeof(WorldGen).GetMethod("GrowSeaOat", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedCheckSeaOat = typeof(WorldGen).GetMethod("CheckSeaOat", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedSeaOatWaterCheck = typeof(WorldGen).GetMethod("SeaOatWaterCheck", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedPlantSeaOat = typeof(WorldGen).GetMethod("PlantSeaOat", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedGlitchVariation = typeof(AWorldListItem).GetField("_glitchVariation", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedGlitchFrame = typeof(AWorldListItem).GetField("_glitchFrame", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedGlitchFrameCounter = typeof(AWorldListItem).GetField("_glitchFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedData = typeof(AWorldListItem).GetField("_data", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedWorldIcon = typeof(UIWorldListItem).GetField("_worldIcon", BindingFlags.Instance | BindingFlags.NonPublic);
			_reflectedSegments = typeof(CreditsRollComposer).GetField("_segments", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedBackgroundOffset = typeof(CreditsRollComposer).GetField("_backgroundOffset", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedOriginAtBottom = typeof(CreditsRollComposer).GetField("_originAtBottom", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedEmoteBubbleOffsetWhenOnRight = typeof(CreditsRollComposer).GetField("_emoteBubbleOffsetWhenOnRight", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedEmoteBubbleOffsetWhenOnLeft = typeof(CreditsRollComposer).GetField("_emoteBubbleOffsetWhenOnLeft", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_reflectedGetSceneFixVector = typeof(CreditsRollComposer).GetMethod("GetSceneFixVector", BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
			_reflectedCollision_MoveSandshark = typeof(NPC).GetMethod("Collision_MoveSandshark", BindingFlags.NonPublic | BindingFlags.Instance);
			_reflectedFractalProfiles = typeof(FinalFractalHelper).GetField("_fractalProfiles", BindingFlags.NonPublic | BindingFlags.Static);
		}

		public static void Unload()
		{
			_reflectedSpecialPointSpecialPositions = null;
			_reflectedSpecialPointSpecialsCount = null;
			_reflectedVineRootPositions = null;
			_reflectedCards = null;
			_reflectedIsLoading = null;
			_reflectedBGScale = null;
			_reflectedScreenOff = null;
			_reflectedBGParallax = null;
			_reflectedBGTopY = null;
			_reflectedSCAdj = null;
			_reflectedBGWidthScaled = null;
			_reflectedBGStartX = null;
			_reflectedBGLoops = null;
			_reflectedColorOfSurfaceBackgroundsModified = null;
			_reflectedGetShimmerEquivalentType = null;
			_reflectedFindDecraftAmount = null;
			_reflectedActColor = null;
			_reflectedWaterfallDist = null;
			_reflectedRainFrameBackground = null;
			_reflectedRainFrameForeground = null;
			_reflectedWaterfalls = null;
			_reflectedSnowFrameForeground = null;
			_reflectedCheckToSpawnSpider = null;
			_reflectedCheckToSpawnUndergroundGnomes = null;
			_reflectedCheckToSpawnUndergroundFairy = null;
			_reflectedCheckToSpawnRockGolem = null;
			_reflectedDamage_StartIteratingNPC = null;
			_reflectedDamage_StopIteratingNPC = null;
			_reflectedTryDoingOnHitEffects = null;
			_reflectedShouldTileShine = null;
			_reflectedRequests = null;
			_reflectedCurrentTileDrawInfo = null;
			_reflectedDrawBasicTile = null;
			_reflectedNumTreeShakes = null;
			_reflectedMaxTreeShakes = null;
			_reflectedTreeShakeX = null;
			_reflectedTreeShakeY = null;
			_refectedIsActiveAndNotPaused = null;
			_reflectedLeafFrequency = null;
			_reflectedRand = null;
			_reflectedHooper = null;
			_reflectedTileArray = null;
			_reflectedDrawBlackHelper = null;
			_reflectedTargets = null;
			_reflectedConvert_ActuallyConvertWall = null;
			_reflectedConvert_ActuallyConvertTile = null;
			_reflectedConversionRecursionConstructor = null;
			_reflectedGrowMoreVines = null;
			_reflectedOasisPlantWaterCheck = null;
			_reflectedCheckSeaOat = null;
			_reflectedSeaOatWaterCheck = null;
			_reflectedPlantSeaOat = null;
			_reflectedGlitchVariation = null;
			_reflectedData = null;
			_reflectedWorldIcon = null;
			_reflectedSegments = null;
			_reflectedBackgroundOffset = null;
			_reflectedOriginAtBottom = null;
			_reflectedEmoteBubbleOffsetWhenOnRight = null;
			_reflectedEmoteBubbleOffsetWhenOnLeft = null;
			_reflectedGetSceneFixVector = null;
			_reflectedCollision_MoveSandshark = null;
			_reflectedFractalProfiles = null;
		}

		// Reflection for TileDrawing.cs
		public static FieldInfo _reflectedSpecialPointSpecialPositions;
		public static FieldInfo _reflectedSpecialPointSpecialsCount;
		public static FieldInfo _reflectedVineRootPositions;
		public static MethodInfo _reflectedShouldTileShine;
		public static FieldInfo _reflectedCurrentTileDrawInfo;
		public static MethodInfo _reflectedDrawBasicTile;
		public static FieldInfo _refectedIsActiveAndNotPaused;
		public static FieldInfo _reflectedLeafFrequency;
		public static FieldInfo _reflectedRand;

		// Reflection for AchievementAdvisor.cs
		public static FieldInfo _reflectedCards;

		// Reflection for ModLoader.cs
		public static FieldInfo _reflectedIsLoading;

		// Reflection for Main.cs
		public static FieldInfo _reflectedBGScale;
		public static FieldInfo _reflectedScreenOff;
		public static FieldInfo _reflectedBGParallax;
		public static FieldInfo _reflectedBGTopY;
		public static FieldInfo _reflectedSCAdj;
		public static FieldInfo _reflectedBGWidthScaled;
		public static FieldInfo _reflectedBGStartX;
		public static FieldInfo _reflectedBGLoops;
		public static FieldInfo _reflectedColorOfSurfaceBackgroundsModified;

		// Reflection for Item.cs
		public static MethodInfo _reflectedGetShimmerEquivalentType;
		public static MethodInfo _reflectedFindDecraftAmount;

		// Reflection for Projectile.cs
		public static MethodInfo _reflectedDamage_GetHitbox;

		//Reflection for Tile.cs
		public static MethodInfo _reflectedActColor;

		// Reflection for WaterfallManager.cs
		public static FieldInfo _reflectedWaterfallDist;
		public static FieldInfo _reflectedRainFrameForeground;
		public static FieldInfo _reflectedRainFrameBackground;
		public static FieldInfo _reflectedWaterfalls;
		public static FieldInfo _reflectedSnowFrameForeground;

		// Reflection for NPC.Spawner.cs
		public static MethodInfo _reflectedCheckToSpawnSpider;
		public static MethodInfo _reflectedCheckToSpawnUndergroundGnomes;
		public static MethodInfo _reflectedCheckToSpawnUndergroundFairy;
		public static MethodInfo _reflectedCheckToSpawnRockGolem;

		// Reflection for NPC.cs
		public static MethodInfo _reflectedDamage_StartIteratingNPC;
		public static MethodInfo _reflectedDamage_StopIteratingNPC;
		public static MethodInfo _reflectedTryDoingOnHitEffects;
		public static MethodInfo _reflectedCollision_MoveSandshark;

		// Reflection for TilePaintSystemV2.cs
		public static FieldInfo _reflectedRequests;

		// Reflection for WorldGen.cs
		public static FieldInfo _reflectedNumTreeShakes;
		public static FieldInfo _reflectedMaxTreeShakes;
		public static FieldInfo _reflectedTreeShakeX;
		public static FieldInfo _reflectedTreeShakeY;
		public static MethodInfo _reflectedConvert_ActuallyConvertWall;
		public static MethodInfo _reflectedConvert_ActuallyConvertTile;
		public static ConstructorInfo _reflectedConversionRecursionConstructor;
		public static MethodInfo _reflectedGrowMoreVines;
		public static MethodInfo _reflectedOasisPlantWaterCheck;
		public static MethodInfo _reflectedGrowSeaOat;
		public static MethodInfo _reflectedCheckSeaOat;
		public static MethodInfo _reflectedSeaOatWaterCheck;
		public static MethodInfo _reflectedPlantSeaOat;

		// Reflection for WallDrawing.cs
		public static FieldInfo _reflectedTileArray;
		public static FieldInfo _reflectedDrawBlackHelper;

		// Reflection for SmartCursor.cs
		public static FieldInfo _reflectedTargets;

		// Reflection for AWorldListItem.cs
		public static FieldInfo _reflectedGlitchVariation;
		public static FieldInfo _reflectedGlitchFrame;
		public static FieldInfo _reflectedGlitchFrameCounter;
		public static FieldInfo _reflectedData;

		// Reflection for UIWorldListItem.cs
		public static FieldInfo _reflectedWorldIcon;

		// Reflection for Wiring.cs 
		// NOTE: will become public eventually considering its vital for chests now
		public static MethodInfo _reflectedHooper;

		// Reflection for CreditsRollEvent.cs
		public static FieldInfo _reflectedSegments;
		public static FieldInfo _reflectedBackgroundOffset;
		public static FieldInfo _reflectedOriginAtBottom;
		public static FieldInfo _reflectedEmoteBubbleOffsetWhenOnRight;
		public static FieldInfo _reflectedEmoteBubbleOffsetWhenOnLeft;
		public static MethodInfo _reflectedGetSceneFixVector;

		// Reflection for FinalFractalHelper.cs
		public static FieldInfo _reflectedFractalProfiles;

		public static void reflectedSpecialPoint(this TileDrawing tileDrawing, int x, int y, int type) 
		{
			if (_reflectedSpecialPointSpecialPositions != null && _reflectedSpecialPointSpecialsCount != null)
			{
				if (_reflectedSpecialPointSpecialPositions.GetValue(tileDrawing) is Point[][] _specialPositions)
				{
					if (_reflectedSpecialPointSpecialsCount.GetValue(tileDrawing) is int[] _specialsCount)
					{
						_specialPositions[type][_specialsCount[type]++] = new Point(x, y);
					}
				}
			}
		}

		public static void CrawlToTopOfVineAndreflectedSpecialPoint(this Terraria.GameContent.Drawing.TileDrawing tileDrawing, int j, int i) {
			if (_reflectedVineRootPositions != null)
			{
				if (_reflectedVineRootPositions.GetValue(tileDrawing) is List<Point> _vineRootsPositions)
				{
					int y = j;
					for (int num = j - 1; num > 0; num--)
					{
						Tile tile = Main.tile[i, num];
						if (WorldGen.SolidTile(i, num) || !tile.HasTile)
						{
							y = num + 1;
							break;
						}
					}
					Point item = new(i, y);
					if (!_vineRootsPositions.Contains(item))
					{
						_vineRootsPositions.Add(item);
						Main.instance.TilesRenderer.reflectedSpecialPoint(i, y, 6);
					}
				}
			}
		}

		public static bool GetIsLoading()
		{
			if (_reflectedIsLoading != null)
			{
				if (_reflectedIsLoading != null && _reflectedIsLoading.GetValue(null) is bool isLoading)
				{
					return isLoading;
				}
			}
			return true;
		}

		public static List<AchievementAdvisorCard> GetCards(this AchievementAdvisor self)
		{
			if (_reflectedCards != null)
			{
				if (_reflectedCards.GetValue(self) is List<AchievementAdvisorCard> _cards)
				{
					return _cards;
				}
			}
			return null;
		}

		public static void SetCards(this AchievementAdvisor self, List<AchievementAdvisorCard> _cards)
		{
			if (_reflectedCards.GetValue(self) is List<AchievementAdvisorCard> _)
			{
				_reflectedCards.SetValue(self, _cards);
			}
		}

		public static float GetBGScale(this Main self)
		{
			if (_reflectedBGScale != null)
			{
				if (_reflectedBGScale.GetValue(null) is float bgScale)
				{
					return bgScale;
				}
			}
			return 1f;
		}

		public static float GetScreenOff(this Main self)
		{
			if (_reflectedScreenOff != null)
			{
				if (_reflectedScreenOff.GetValue(self) is float screenOff)
				{
					return screenOff;
				}
			}
			return 1f;
		}

		public static double GetBGParallax(this Main self)
		{
			if (_reflectedBGParallax != null)
			{
				if (_reflectedBGParallax.GetValue(self) is double bgParallax)
				{
					return bgParallax;
				}
			}
			return 1.0;
		}

		public static int GetBGTopY(this Main self)
		{
			if (_reflectedBGTopY != null)
			{
				if (_reflectedBGTopY.GetValue(self) is int bgTopY)
				{
					return bgTopY;
				}
			}
			return 1;
		}

		public static float GetSCAdj(this Main self)
		{
			if (_reflectedSCAdj != null)
			{
				if (_reflectedSCAdj.GetValue(self) is float scAdj)
				{
					return scAdj;
				}
			}
			return 1f;
		}

		public static int GetBGWidthScaled(this Main self)
		{
			if (_reflectedBGWidthScaled != null)
			{
				if (_reflectedBGWidthScaled.GetValue(null) is int bgWidthScaled)
				{
					return bgWidthScaled;
				}
			}
			return 1;
		}

		public static int GetBGStartX(this Main self)
		{
			if (_reflectedBGStartX != null)
			{
				if (_reflectedBGStartX.GetValue(self) is int bgStartX)
				{
					return bgStartX;
				}
			}
			return 1;
		}

		public static int GetBGLoops(this Main self)
		{
			if (_reflectedBGLoops != null)
			{
				if (_reflectedBGLoops.GetValue(self) is int bgLoops)
				{
					return bgLoops;
				}
			}
			return 1;
		}

		public static Color GetColorOFSurfaceBackgroundsModified(this Main self)
		{
			if (_reflectedColorOfSurfaceBackgroundsModified != null)
			{
				if (_reflectedColorOfSurfaceBackgroundsModified.GetValue(null) is Color ColorOfSurfaceBackgroundsModified)
				{
					return ColorOfSurfaceBackgroundsModified;
				}
			}
			return Color.White;
		}

		public static int GetShimmerEquivalentType(this Item self)
		{
			if (_reflectedGetShimmerEquivalentType != null)
			{
				return (int)_reflectedGetShimmerEquivalentType.Invoke(self, []);
			}
			return -1;
		}

		public static int FindDecraftAmount(this Item self)
		{
			if (_reflectedFindDecraftAmount != null)
			{
				return (int)_reflectedFindDecraftAmount.Invoke(self, []);
			}
			return -1;
		}

		public static Rectangle Damage_GetHitbox(this Projectile self)
		{
			if (_reflectedFindDecraftAmount != null)
			{
				return (Rectangle)_reflectedDamage_GetHitbox.Invoke(self, []);
			}
			return Rectangle.Empty;
		}

		public static Color actColor(this Tile tile, Color oldColor)
		{
			if (_reflectedActColor != null)
			{
				return (Color)_reflectedActColor.Invoke(tile, [oldColor]);
			}
			return Color.White;
		}

		public static int GetWaterfallDist(this WaterfallManager self)
		{
			if (_reflectedWaterfallDist != null)
			{
				if (_reflectedWaterfallDist.GetValue(self) is int waterfallDist)
				{
					return waterfallDist;
				}
			}
			return 0;
		}

		public static int GetRainFrameForeground(this WaterfallManager self)
		{
			if (_reflectedRainFrameForeground != null)
			{
				if (_reflectedRainFrameForeground.GetValue(self) is int rainFrameForeground)
				{
					return rainFrameForeground;
				}
			}
			return 0;
		}

		public static int GetRainFrameBackground(this WaterfallManager self)
		{
			if (_reflectedRainFrameBackground != null)
			{
				if (_reflectedRainFrameBackground.GetValue(self) is int rainFrameBackground)
				{
					return rainFrameBackground;
				}
			}
			return 0;
		}

		public static WaterfallData[] GetWaterfalls(this WaterfallManager self)
		{
			if (_reflectedWaterfalls != null)
			{
				if (_reflectedWaterfalls.GetValue(self) is WaterfallData[] waterfalls)
				{
					return waterfalls;
				}
			}
			return System.Array.Empty<WaterfallData>();
		}

		public static int GetSnowFrameForeground(this WaterfallManager self)
		{
			if (_reflectedSnowFrameForeground != null)
			{
				if (_reflectedSnowFrameForeground.GetValue(self) is int snowFrameForeground)
				{
					return snowFrameForeground;
				}
			}
			return 0;
		}

		public static void BuffHandle_SpawnPetIfNeededAndSetTime(this Player self, int buffIndex, int petProjID, int buffTimeToGive = 18000)
		{
			bool unused = false; // Why?
			self.BuffHandle_SpawnPetIfNeededAndSetTime(buffIndex, ref unused, petProjID, buffTimeToGive);
		}

		public static bool CheckToSpawnSpider(this NPC.Spawner self, int spawnTileX, int spawnTileY)
		{
			if (_reflectedCheckToSpawnSpider != null)
			{
				return (bool)_reflectedCheckToSpawnSpider.Invoke(null, [spawnTileX, spawnTileY]);
			}
			return false;
		}

		public static bool CheckToSpawnUndergroundGnomes(this NPC.Spawner self, int spawnTileX, int spawnTileY, bool isAValidZoneAndTile, int gnomeChance)
		{
			if (_reflectedCheckToSpawnUndergroundGnomes != null)
			{
				return (bool)_reflectedCheckToSpawnUndergroundGnomes.Invoke(self, [spawnTileX, spawnTileY, isAValidZoneAndTile, gnomeChance]);
			}
			return false;
		}

		public static bool CheckToSpawnUndergroundFairy(this NPC.Spawner self, int spawnTileX, int spawnTileY)
		{
			if (_reflectedCheckToSpawnUndergroundFairy != null)
			{
				return (bool)_reflectedCheckToSpawnUndergroundFairy.Invoke(self, [spawnTileX, spawnTileY]);
			}
			return false;
		}

		public static bool CheckToSpawnRockGolem(this NPC.Spawner self, int spawnTileX, int spawnTileY, int spawnTileType)
		{
			if (_reflectedCheckToSpawnRockGolem != null)
			{
				return (bool)_reflectedCheckToSpawnRockGolem.Invoke(self, [spawnTileX, spawnTileY, spawnTileType]);
			}
			return false;
		}

		public static void Damage_StartIteratingNPC(this Projectile projectile, NPC targetNPC)
		{
			if (_reflectedDamage_StartIteratingNPC != null)
			{
				_reflectedDamage_StartIteratingNPC.Invoke(projectile, [targetNPC]);
			}
		}

		public static void Damage_StopIteratingNPC(this Projectile projectile, NPC targetNPC)
		{
			if (_reflectedDamage_StopIteratingNPC != null)
			{
				_reflectedDamage_StopIteratingNPC.Invoke(projectile, [targetNPC]);
			}
		}

		public static void TryDoingOnHitEffects(this Projectile projectile, Entity target)
		{
			if (_reflectedTryDoingOnHitEffects != null)
			{
				_reflectedTryDoingOnHitEffects.Invoke(projectile, [target]);
			}
		}

		public static bool ShouldTileShine(this TileDrawing self, ushort type, short frameX)
		{
			if (_reflectedShouldTileShine != null)
			{
				return (bool)_reflectedShouldTileShine.Invoke(self, [type, frameX]);
			}
			return false;
		}

		public static List<ARenderTargetHolder> GetRequests(this TilePaintSystemV2 self)
		{
			if (_reflectedRequests != null)
			{
				return (List<ARenderTargetHolder>)_reflectedRequests.GetValue(self);
			}
			return null;
		}

		public static ThreadLocal<TileDrawInfo> GetCurrentTileDrawInfo(this TileDrawing self)
		{
			if (_reflectedCurrentTileDrawInfo != null)
			{
				return (ThreadLocal<TileDrawInfo>)_reflectedCurrentTileDrawInfo.GetValue(self);
			}
			return null;
		}

		public static void DrawBasicTile(this TileDrawing self, Vector2 screenPosition, Vector2 screenOffset, int tileX, int tileY, TileDrawInfo drawData, Rectangle normalTileRect, Vector2 normalTilePosition)
		{
			if (_reflectedDrawBasicTile != null)
			{
				_reflectedDrawBasicTile.Invoke(self, [screenPosition, screenOffset, tileX, tileY, drawData, normalTileRect, normalTilePosition]);
			}
		}

		public static int GetNumTreeShakes()
		{
			if (_reflectedNumTreeShakes != null)
			{
				return (int)_reflectedNumTreeShakes.GetValue(null);
			}
			return 0;
		}

		public static void SetNumTreeShakes(int value)
		{
			if (_reflectedNumTreeShakes != null)
			{
				_reflectedNumTreeShakes.SetValue(null, value);
			}
		}

		public static int GetMaxTreeShakes()
		{
			if (_reflectedMaxTreeShakes != null)
			{
				return (int)_reflectedMaxTreeShakes.GetValue(null);
			}
			return 0;
		}

		public static int[] GetTreeShakeX()
		{
			if (_reflectedTreeShakeX != null)
			{
				return (int[])_reflectedTreeShakeX.GetValue(null);
			}
			return Array.Empty<int>();
		}

		public static int[] GetTreeShakeY()
		{
			if (_reflectedTreeShakeY != null)
			{
				return (int[])_reflectedTreeShakeY.GetValue(null);
			}
			return Array.Empty<int>();
		}

		public static bool GetIsActiveAndNotPaused(this TileDrawing self)
		{
			if (_refectedIsActiveAndNotPaused != null)
			{
				return (bool)_refectedIsActiveAndNotPaused.GetValue(self);
			}
			return false;
		}

		public static int GetLeafFrequency(this TileDrawing self)
		{
			if (_reflectedLeafFrequency != null)
			{
				return (int)_reflectedLeafFrequency.GetValue(self);
			}
			return 0;
		}

		public static UnifiedRandom GetRand(this TileDrawing self)
		{
			if (_reflectedRand != null)
			{
				return (UnifiedRandom)_reflectedRand.GetValue(self);
			}
			return null;
		}

		public static void Hopper(int sourceX, int sourceY)
		{
			if (_reflectedHooper != null)
			{
				_reflectedHooper.Invoke(null, [sourceX, sourceY]);
			}
		}

		public static Tilemap GetTileArray(this WallDrawing self)
		{
			if (_reflectedTileArray != null)
			{
				return (Tilemap)_reflectedTileArray.GetValue(self);
			}
			return new Tilemap();
		}

		public static DrawBlackHelper GetDrawBlackHelper(this WallDrawing self)
		{
			if (_reflectedDrawBlackHelper != null)
			{
				return (DrawBlackHelper)_reflectedDrawBlackHelper.GetValue(self);
			}
			return new DrawBlackHelper();
		}

		public static List<Tuple<int, int>> GetTargets()
		{
			if (_reflectedTargets != null)
			{
				return (List<Tuple<int, int>>)_reflectedTargets.GetValue(null);
			}
			return null;
		}

		public static void SetTargets(List<Tuple<int, int>> value)
		{
			if (_reflectedTargets != null)
			{
				_reflectedTargets.SetValue(null, value);
			}
		}

		public static void Convert_ActuallyConvertWall(int conversionType, int x, int y, ref Tile theTile, int newType)
		{
			if (_reflectedConvert_ActuallyConvertWall != null)
			{
				object[] args = [conversionType, x, y, theTile, newType];
				_reflectedConvert_ActuallyConvertWall.Invoke(null, args);
				theTile = (Tile)args[3];
			}
		}

		public static void Convert_ActuallyConvertTile(int conversionType, int x, int y, ref Tile theTile, int newType)
		{
			if (_reflectedConvert_ActuallyConvertTile != null)
			{
				object[] args = [conversionType, x, y, theTile, newType];
				_reflectedConvert_ActuallyConvertTile.Invoke(null, args);
				theTile = (Tile)args[3];
			}
		}

		public static IDisposable ConversionRecursionCtor()
		{
			if (_reflectedConversionRecursionConstructor != null)
			{
				return (IDisposable)_reflectedConversionRecursionConstructor.Invoke(null, []);
			}
			return null;
		}

		public static bool GrowMoreVines(int x, int y)
		{
			if (_reflectedGrowMoreVines != null)
			{
				return (bool)_reflectedGrowMoreVines.Invoke(null, new object[] { x, y });
			}
			return false;
		}

		public static bool OasisPlantWaterCheck(int x, int y, bool boost = false)
		{
			if (_reflectedOasisPlantWaterCheck != null)
			{
				return (bool)_reflectedOasisPlantWaterCheck.Invoke(null, new object[] { x, y, boost });
			}
			return false;
		}

		public static bool GrowSeaOat(int x, int y)
		{
			if (_reflectedGrowSeaOat != null)
			{
				return (bool)_reflectedGrowSeaOat.Invoke(null, new object[] { x, y });
			}
			return false;
		}

		public static bool CheckSeaOat(int x, int y)
		{
			if (_reflectedCheckSeaOat != null)
			{
				return (bool)_reflectedCheckSeaOat.Invoke(null, new object[] { x, y });
			}
			return false;
		}

		public static bool SeaOatWaterCheck(int x, int y)
		{
			if (_reflectedSeaOatWaterCheck != null)
			{
				return (bool)_reflectedSeaOatWaterCheck.Invoke(null, new object[] { x, y });
			}
			return false;
		}

		public static bool PlantSeaOat(int x, int y)
		{
			if (_reflectedPlantSeaOat != null)
			{
				return (bool)_reflectedPlantSeaOat.Invoke(null, new object[] { x, y });
			}
			return false;
		}

		public static int GetGlitchVariation(this AWorldListItem self)
		{
			if (_reflectedGlitchVariation != null)
			{
				return (int)_reflectedGlitchVariation.GetValue(self);
			}
			return -1;
		}

		public static int GetGlitchFrame(this AWorldListItem self)
		{
			if (_reflectedGlitchFrame != null)
			{
				return (int)_reflectedGlitchFrame.GetValue(self);
			}
			return -1;
		}

		public static int GetGlitchCounter(this AWorldListItem self)
		{
			if (_reflectedGlitchFrameCounter != null)
			{
				return (int)_reflectedGlitchFrameCounter.GetValue(self);
			}
			return -1;
		}

		public static WorldFileData GetData(this AWorldListItem self)
		{
			if (_reflectedData != null)
			{
				return (WorldFileData)_reflectedData.GetValue(self);
			}
			return null;
		}

		public static UIElement GetWorldIcon(this UIWorldListItem self)
		{
			if (_reflectedWorldIcon != null)
			{
				return (UIElement)_reflectedWorldIcon.GetValue(self);
			}
			return null;
		}

		public static List<IAnimationSegment> GetSegments(this CreditsRollComposer self)
		{
			if (_reflectedSegments != null)
			{
				return (List<IAnimationSegment>)_reflectedSegments.GetValue(self);
			}
			return null;
		}

		public static Vector2 GetBackgroundOffset(this CreditsRollComposer self)
		{
			if (_reflectedBackgroundOffset != null)
			{
				return (Vector2)_reflectedBackgroundOffset.GetValue(self);
			}
			return Vector2.Zero;
		}

		public static Vector2 GetOriginAtBottom(this CreditsRollComposer self)
		{
			if (_reflectedOriginAtBottom != null)
			{
				return (Vector2)_reflectedOriginAtBottom.GetValue(self);
			}
			return Vector2.Zero;
		}

		public static Vector2 GetEmoteBubbleOffsetWhenOnRight(this CreditsRollComposer self)
		{
			if (_reflectedEmoteBubbleOffsetWhenOnRight != null)
			{
				return (Vector2)_reflectedEmoteBubbleOffsetWhenOnRight.GetValue(self);
			}
			return Vector2.Zero;
		}

		public static Vector2 GetEmoteBubbleOffsetWhenOnLeft(this CreditsRollComposer self)
		{
			if (_reflectedEmoteBubbleOffsetWhenOnLeft != null)
			{
				return (Vector2)_reflectedEmoteBubbleOffsetWhenOnLeft.GetValue(self);
			}
			return Vector2.Zero;
		}

		public static Vector2 GetSceneFixVector(this CreditsRollComposer self) 
		{
			if (_reflectedGetSceneFixVector != null)
			{
				return (Vector2)_reflectedGetSceneFixVector.Invoke(self, new object[] { });
			}
			return Vector2.Zero;
		}

		public static void Collision_MoveSandshark(this NPC self, bool fall, Vector2 cPosition, int cWidth, int cHeight)
		{
			if (_reflectedCollision_MoveSandshark != null)
			{
				_reflectedCollision_MoveSandshark.Invoke(self, [fall, cPosition, cWidth, cHeight]);
			}
		}

		public static Dictionary<int, FinalFractalProfile> GetFractaProfiles()
		{
			if (_reflectedFractalProfiles != null)
			{
				return (Dictionary<int, FinalFractalProfile>)_reflectedFractalProfiles.GetValue(null);
			}
			return null;
		}
	}
}
