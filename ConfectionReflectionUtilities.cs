using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Reflection;
using Terraria;
using Terraria.GameContent.Drawing;
using Terraria.ModLoader;
using Terraria.UI;
using static Terraria.WaterfallManager;

namespace TheConfectionRebirth 
{
	public static class ConfectionReflectionUtilities {
		public static void Load() {
			_addSpecialPointSpecialPositions = typeof(TileDrawing).GetField("_specialPositions", BindingFlags.NonPublic | BindingFlags.Instance);
			_addSpecialPointSpecialsCount = typeof(TileDrawing).GetField("_specialsCount", BindingFlags.NonPublic | BindingFlags.Instance);
			_addVineRootPositions = typeof(TileDrawing).GetField("_vineRootsPositions", BindingFlags.NonPublic | BindingFlags.Instance);

			_addCards = typeof(AchievementAdvisor).GetField("_cards", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

			_addIsLoading = typeof(ModLoader).GetField("isLoading", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

			_addBGScale = typeof(Main).GetField("bgScale", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addScreenOff = typeof(Main).GetField("screenOff", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addBGParallax = typeof(Main).GetField("bgParallax", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addBGTopY = typeof(Main).GetField("bgTopY", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addSCAdj = typeof(Main).GetField("scAdj", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addBGWidthScaled = typeof(Main).GetField("bgWidthScaled", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addBGStartX = typeof(Main).GetField("bgStartX", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addBGLoops = typeof(Main).GetField("bgLoops", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
			_addColorOfSurfaceBackgroundsModified = typeof(Main).GetField("ColorOfSurfaceBackgroundsModified", BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

			_addGetShimmerEquivalentType = typeof(Item).GetMethod("GetShimmerEquivalentType", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public);
			_addFindDecraftAmount = typeof(Item).GetMethod("FindDecraftAmount", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public);

			_addDamage_GetHitbox = typeof(Projectile).GetMethod("Damage_GetHitbox", BindingFlags.Instance | BindingFlags.NonPublic);

			_addActColor = typeof(Tile).GetMethod("actColor", BindingFlags.Instance | BindingFlags.NonPublic);

			_addWaterfallDist = typeof(WaterfallManager).GetField("waterfallDist", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_addRainFrameBackground = typeof(WaterfallManager).GetField("rainFrameBackground", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_addRainFrameForeground = typeof(WaterfallManager).GetField("rainFrameForeground", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_addWaterfalls = typeof(WaterfallManager).GetField("waterfalls", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);
			_addSnowFrameForeground = typeof(WaterfallManager).GetField("snowFrameForeground", BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Public | BindingFlags.Instance);

			_addCheckToSpawnSpider = typeof(NPC.Spawner).GetMethod("CheckToSpiderSpawn", BindingFlags.NonPublic | BindingFlags.Static);
			_addCheckToSpawnUndergroundGnomes = typeof(NPC.Spawner).GetMethod("CheckToSpawnUndergroundGnomes", BindingFlags.NonPublic | BindingFlags.Instance);
			_addCheckToSpawnUndergroundFairy = typeof(NPC.Spawner).GetMethod("CheckToSpawnUndergroundFairy", BindingFlags.NonPublic | BindingFlags.Instance);
			_addCheckToSpawnRockGolem = typeof(NPC.Spawner).GetMethod("CheckToSpawnRockGolem", BindingFlags.NonPublic | BindingFlags.Instance);

			_addDamage_StartIteratingNPC = typeof(Projectile).GetMethod("Damage_StartIteratingNPC", BindingFlags.Instance | BindingFlags.NonPublic);
			_addDamage_StopIteratingNPC = typeof(Projectile).GetMethod("Damage_StopIteratingNPC", BindingFlags.Instance | BindingFlags.NonPublic);
			_addTryDoingOnHitEffects = typeof(Projectile).GetMethod("TryDoingOnHitEffects", BindingFlags.Instance | BindingFlags.NonPublic);
		}

		public static void Unload() {
			_addSpecialPointSpecialPositions = null;
			_addSpecialPointSpecialsCount = null;
			_addVineRootPositions = null;
			_addCards = null;
			_addIsLoading = null;
			_addBGScale = null;
			_addScreenOff = null;
			_addBGParallax = null;
			_addBGTopY = null;
			_addSCAdj = null;
			_addBGWidthScaled = null;
			_addBGStartX = null;
			_addBGLoops = null;
			_addColorOfSurfaceBackgroundsModified = null;
			_addGetShimmerEquivalentType = null;
			_addFindDecraftAmount = null;
			_addActColor = null;
			_addWaterfallDist = null;
			_addRainFrameBackground = null;
			_addRainFrameForeground = null;
			_addWaterfalls = null;
			_addSnowFrameForeground = null;
			_addCheckToSpawnSpider = null;
			_addCheckToSpawnUndergroundGnomes = null;
			_addCheckToSpawnUndergroundFairy = null;
			_addCheckToSpawnRockGolem = null;
			_addDamage_StartIteratingNPC = null;
			_addDamage_StopIteratingNPC = null;
			_addTryDoingOnHitEffects = null;
		}

		public static FieldInfo _addSpecialPointSpecialPositions;
		public static FieldInfo _addSpecialPointSpecialsCount;
		public static FieldInfo _addVineRootPositions;

		public static FieldInfo _addCards;

		public static FieldInfo _addIsLoading;

		public static FieldInfo _addBGScale;
		public static FieldInfo _addScreenOff;
		public static FieldInfo _addBGParallax;
		public static FieldInfo _addBGTopY;
		public static FieldInfo _addSCAdj;
		public static FieldInfo _addBGWidthScaled;
		public static FieldInfo _addBGStartX;
		public static FieldInfo _addBGLoops;
		public static FieldInfo _addColorOfSurfaceBackgroundsModified;

		public static MethodInfo _addGetShimmerEquivalentType;
		public static MethodInfo _addFindDecraftAmount;

		public static MethodInfo _addDamage_GetHitbox;

		public static MethodInfo _addActColor;

		public static FieldInfo _addWaterfallDist;
		public static FieldInfo _addRainFrameForeground;
		public static FieldInfo _addRainFrameBackground;
		public static FieldInfo _addWaterfalls;
		public static FieldInfo _addSnowFrameForeground;

		public static MethodInfo _addCheckToSpawnSpider;
		public static MethodInfo _addCheckToSpawnUndergroundGnomes;
		public static MethodInfo _addCheckToSpawnUndergroundFairy;
		public static MethodInfo _addCheckToSpawnRockGolem;

		public static MethodInfo _addDamage_StartIteratingNPC;
		public static MethodInfo _addDamage_StopIteratingNPC;
		public static MethodInfo _addTryDoingOnHitEffects;

		public static void AddSpecialPoint(this Terraria.GameContent.Drawing.TileDrawing tileDrawing, int x, int y, int type) {
			if (_addSpecialPointSpecialPositions != null && _addSpecialPointSpecialsCount != null)
			{
				if (_addSpecialPointSpecialPositions.GetValue(tileDrawing) is Point[][] _specialPositions)
				{
					if (_addSpecialPointSpecialsCount.GetValue(tileDrawing) is int[] _specialsCount)
					{
						_specialPositions[type][_specialsCount[type]++] = new Point(x, y);
					}
				}
			}
		}

		public static void CrawlToTopOfVineAndAddSpecialPoint(this Terraria.GameContent.Drawing.TileDrawing tileDrawing, int j, int i) {
			if (_addVineRootPositions != null)
			{
				if (_addVineRootPositions.GetValue(tileDrawing) is List<Point> _vineRootsPositions)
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
						Main.instance.TilesRenderer.AddSpecialPoint(i, y, 6);
					}
				}
			}
		}

		public static bool GetIsLoading()
		{
			if (_addIsLoading != null)
			{
				if (_addIsLoading != null && _addIsLoading.GetValue(null) is bool isLoading)
				{
					return isLoading;
				}
			}
			return true;
		}

		public static List<AchievementAdvisorCard> GetCards(this AchievementAdvisor self)
		{
			if (_addCards != null)
			{
				if (_addCards.GetValue(self) is List<AchievementAdvisorCard> _cards)
				{
					return _cards;
				}
			}
			return null;
		}

		public static void SetCards(this AchievementAdvisor self, List<AchievementAdvisorCard> _cards)
		{
			if (_addCards.GetValue(self) is List<AchievementAdvisorCard> _)
			{
				_addCards.SetValue(self, _cards);
			}
		}

		public static float GetBGScale(this Main self)
		{
			if (_addBGScale != null)
			{
				if (_addBGScale.GetValue(null) is float bgScale)
				{
					return bgScale;
				}
			}
			return 1f;
		}

		public static float GetScreenOff(this Main self)
		{
			if (_addScreenOff != null)
			{
				if (_addScreenOff.GetValue(self) is float screenOff)
				{
					return screenOff;
				}
			}
			return 1f;
		}

		public static double GetBGParallax(this Main self)
		{
			if (_addBGParallax != null)
			{
				if (_addBGParallax.GetValue(self) is double bgParallax)
				{
					return bgParallax;
				}
			}
			return 1.0;
		}

		public static int GetBGTopY(this Main self)
		{
			if (_addBGTopY != null)
			{
				if (_addBGTopY.GetValue(self) is int bgTopY)
				{
					return bgTopY;
				}
			}
			return 1;
		}

		public static float GetSCAdj(this Main self)
		{
			if (_addSCAdj != null)
			{
				if (_addSCAdj.GetValue(self) is float scAdj)
				{
					return scAdj;
				}
			}
			return 1f;
		}

		public static int GetBGWidthScaled(this Main self)
		{
			if (_addBGWidthScaled != null)
			{
				if (_addBGWidthScaled.GetValue(null) is int bgWidthScaled)
				{
					return bgWidthScaled;
				}
			}
			return 1;
		}

		public static int GetBGStartX(this Main self)
		{
			if (_addBGStartX != null)
			{
				if (_addBGStartX.GetValue(self) is int bgStartX)
				{
					return bgStartX;
				}
			}
			return 1;
		}

		public static int GetBGLoops(this Main self)
		{
			if (_addBGLoops != null)
			{
				if (_addBGLoops.GetValue(self) is int bgLoops)
				{
					return bgLoops;
				}
			}
			return 1;
		}

		public static Color GetColorOFSurfaceBackgroundsModified(this Main self)
		{
			if (_addColorOfSurfaceBackgroundsModified != null)
			{
				if (_addColorOfSurfaceBackgroundsModified.GetValue(null) is Color ColorOfSurfaceBackgroundsModified)
				{
					return ColorOfSurfaceBackgroundsModified;
				}
			}
			return Color.White;
		}

		public static int GetShimmerEquivalentType(this Item self)
		{
			if (_addGetShimmerEquivalentType != null)
			{
				return (int)_addGetShimmerEquivalentType.Invoke(self, []);
			}
			return -1;
		}

		public static int FindDecraftAmount(this Item self)
		{
			if (_addFindDecraftAmount != null)
			{
				return (int)_addFindDecraftAmount.Invoke(self, []);
			}
			return -1;
		}

		public static Rectangle Damage_GetHitbox(this Projectile self)
		{
			if (_addFindDecraftAmount != null)
			{
				return (Rectangle)_addDamage_GetHitbox.Invoke(self, []);
			}
			return Rectangle.Empty;
		}

		public static Color actColor(this Tile tile, Color oldColor)
		{
			if (_addActColor != null)
			{
				return (Color)_addActColor.Invoke(tile, [oldColor]);
			}
			return Color.White;
		}

		public static int GetWaterfallDist(this WaterfallManager self)
		{
			if (_addWaterfallDist != null)
			{
				if (_addWaterfallDist.GetValue(self) is int waterfallDist)
				{
					return waterfallDist;
				}
			}
			return 0;
		}

		public static int GetRainFrameForeground(this WaterfallManager self)
		{
			if (_addRainFrameForeground != null)
			{
				if (_addRainFrameForeground.GetValue(self) is int rainFrameForeground)
				{
					return rainFrameForeground;
				}
			}
			return 0;
		}

		public static int GetRainFrameBackground(this WaterfallManager self)
		{
			if (_addRainFrameBackground != null)
			{
				if (_addRainFrameBackground.GetValue(self) is int rainFrameBackground)
				{
					return rainFrameBackground;
				}
			}
			return 0;
		}

		public static WaterfallData[] GetWaterfalls(this WaterfallManager self)
		{
			if (_addWaterfalls != null)
			{
				if (_addWaterfalls.GetValue(self) is WaterfallData[] waterfalls)
				{
					return waterfalls;
				}
			}
			return System.Array.Empty<WaterfallData>();
		}

		public static int GetSnowFrameForeground(this WaterfallManager self)
		{
			if (_addSnowFrameForeground != null)
			{
				if (_addSnowFrameForeground.GetValue(self) is int snowFrameForeground)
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
			if (_addCheckToSpawnSpider != null)
			{
				return (bool)_addCheckToSpawnSpider.Invoke(null, [spawnTileX, spawnTileY]);
			}
			return false;
		}

		public static bool CheckToSpawnUndergroundGnomes(this NPC.Spawner self, int spawnTileX, int spawnTileY, bool isAValidZoneAndTile, int gnomeChance)
		{
			if (_addCheckToSpawnUndergroundGnomes != null)
			{
				return (bool)_addCheckToSpawnUndergroundGnomes.Invoke(self, [spawnTileX, spawnTileY, isAValidZoneAndTile, gnomeChance]);
			}
			return false;
		}

		public static bool CheckToSpawnUndergroundFairy(this NPC.Spawner self, int spawnTileX, int spawnTileY)
		{
			if (_addCheckToSpawnUndergroundFairy != null)
			{
				return (bool)_addCheckToSpawnUndergroundFairy.Invoke(self, [spawnTileX, spawnTileY]);
			}
			return false;
		}

		public static bool CheckToSpawnRockGolem(this NPC.Spawner self, int spawnTileX, int spawnTileY, int spawnTileType)
		{
			if (_addCheckToSpawnRockGolem != null)
			{
				return (bool)_addCheckToSpawnRockGolem.Invoke(self, [spawnTileX, spawnTileY, spawnTileType]);
			}
			return false;
		}

		public static void Damage_StartIteratingNPC(this Projectile projectile, NPC targetNPC)
		{
			if (_addDamage_StartIteratingNPC != null)
			{
				_addDamage_StartIteratingNPC.Invoke(projectile, [targetNPC]);
			}
		}

		public static void Damage_StopIteratingNPC(this Projectile projectile, NPC targetNPC)
		{
			if (_addDamage_StopIteratingNPC != null)
			{
				_addDamage_StopIteratingNPC.Invoke(projectile, [targetNPC]);
			}
		}

		public static void TryDoingOnHitEffects(this Projectile projectile, Entity target)
		{
			if (_addTryDoingOnHitEffects != null)
			{
				_addTryDoingOnHitEffects.Invoke(projectile, [target]);
			}
		} 
	}
}
