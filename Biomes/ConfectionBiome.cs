using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Backgrounds;

namespace TheConfectionRebirth.Biomes;

public class ConfectionBiome : ModBiome
{
    public override ModWaterStyle WaterStyle => ModContent.Find<ModWaterStyle>("TheConfectionRebirth/CreamWaterStyle");

    public override SceneEffectPriority Priority
	{
		get
		{
			return SceneEffectPriority.BiomeHigh;
		}
	}

	public override int BiomeTorchItemType => ModContent.ItemType<Items.Placeable.ConfectionTorch>();
	public override int BiomeCampfireItemType => ModContent.ItemType<Items.Placeable.ConfectionCampfire>();

	public override ModSurfaceBackgroundStyle SurfaceBackgroundStyle
	{
		get
		{
			if (Main.LocalPlayer.ZoneDesert) {
				return ModContent.GetInstance<ConfectionSandSurfaceBackgroundStyle>();
			}
			else if (Main.LocalPlayer.ZoneSnow) {
				return ModContent.GetInstance<ConfectionSnowSurfaceBackgroundStyle>();
			}
			return ModContent.GetInstance<ConfectionSurfaceBackgroundStyle>();
		}
	}

	public override ModUndergroundBackgroundStyle UndergroundBackgroundStyle
    {
		get
		{
			double magmaLayer = Main.maxTilesY - 330;
			double cavernLayerMaybe = (int)((magmaLayer - Main.worldSurface) / 6.0) * 6;
			magmaLayer = Main.worldSurface + cavernLayerMaybe - 5.0;

			if (Main.SceneMetrics.ZoneBeach)
			{
				return ModContent.GetInstance<ConfectionUndergroundOceanBackgroundStyle>();
			}
			else if ((double)(Main.screenPosition.Y / 16f) > Main.rockLayer + 60.0 && (double)(Main.screenPosition.Y / 16f) < magmaLayer - 60.0)
			{
				if (Main.player[Main.myPlayer].ZoneSnow)
				{
					return ModContent.GetInstance<ConfectionUndergroundSnowBackgroundStyle>();
				}
				return ModContent.GetInstance<ConfectionUndergroundBackgroundStyle>();
			}
			return null;
		}
	}

	public override int Music
	{
		get
		{
			if (Main.swapMusic)
			{
				if (Main.drunkWorld && !Main.remixWorld)
				{
					return DecideConfectionMusic();
				}
				else
				{
					return DecideConfectionOtherworldMusic();
				}
			}
			else if (!Main.gameMenu && Main.drunkWorld && !Main.remixWorld)
			{
				return DecideConfectionOtherworldMusic();
			}
			else
			{
				return DecideConfectionMusic();
			}
		}
	}

	private int DecideConfectionOtherworldMusic()
	{
		int music = MusicID.OtherworldHallow;
		int x = (int)(Main.SceneMetrics.Center.X / 16f);
		int y = (int)(Main.SceneMetrics.Center.Y / 16f);
		Tile tile = WorldGen.InWorld(x, y) ? Main.tile[x, y] : Main.tile[0, 0];
		if (tile.WallType == WallID.LihzahrdBrickUnsafe)
		{
			music = MusicID.OtherworldDungeon;
		}
		else if (Main.SceneMetrics.ZoneDungeon)
		{
			music = MusicID.OtherworldDungeon;
		}
		else if ((Main.bgStyle == 9 && (double)Main.SceneMetrics.Center.Y < Main.worldSurface * 16.0 + (double)(Main.screenHeight / 2)) || Main.undergroundBackground == 2)
		{
			music = MusicID.OtherworldMushroom;
		}
		else if (Main.SceneMetrics.ZoneCorrupt)
		{
			if (Main.SceneMetrics.ZoneCrimson && Main.SceneMetrics.BloodTileCount > Main.SceneMetrics.EvilTileCount)
			{
				music = (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2)) ? MusicID.OtherworldUndergroundCrimson : MusicID.OtherworldCrimson;
			}
			else if (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.OtherworldUndergroundCorruption;
			}
			else
			{
				music = MusicID.OtherworldCorruption;
			}
		}
		else if (Main.SceneMetrics.ZoneCrimson)
		{
			music = (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2)) ? MusicID.OtherworldUndergroundCrimson : MusicID.OtherworldCrimson;
		}
		else if (Main.SceneMetrics.ZoneMeteor)
		{
			music = MusicID.OtherworldEerie;
		}
		else if (Main.SceneMetrics.ZoneGraveyard)
		{
			music = MusicID.OtherworldEerie;
		}
		else if (Main.SceneMetrics.ZoneJungle)
		{
			music = (Main.remixWorld && Main.SceneMetrics.Center.Y < Main.worldSurface * 16.0 + (Main.screenHeight / 2)) ? MusicID.OtherworldSpace : MusicID.OtherworldJungle;
		}
		else if (Main.SceneMetrics.ZoneSnow)
		{
			if (Main.remixWorld)
			{
				if (Main.SceneMetrics.Center.Y < Main.rockLayer * 16.0 + (Main.screenHeight / 2))
				{
					music = (Main.SceneMetrics.Center.Y <= Main.worldSurface * 16.0 + (Main.screenHeight / 2)) ? music = MusicID.OtherworldSpace : music = MusicID.OtherworldIce;
				}
				else
				{
					music = MusicID.OtherworldSnow;
				}
			}
			else if (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.OtherworldIce;
			}
			else
			{
				music = MusicID.OtherworldSnow;
			}
		}
		else if (Main.SceneMetrics.Center.Y >= Main.worldSurface * 16.0 + (Main.screenHeight / 2) && !WorldGen.oceanDepths((int)(Main.screenPosition.X + (Main.screenWidth / 2)) / 16, (int)(Main.screenPosition.Y + (Main.screenHeight / 2)) / 16))
		{
			if (Main.remixWorld && Main.SceneMetrics.Center.Y >= Main.rockLayer * 16.0 + (Main.screenHeight / 2))
			{
				if (Main.SceneMetrics.ZoneUndergroundDesert)
				{
					music = MusicID.OtherworldDesert;
				}
				else if (Main.cloudAlpha > 0f)
				{
					music = MusicID.OtherworldRain;
				}
				else
				{
					music = MusicID.OtherworldHallow;
				}
			}
			else
			{
				music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/OtherworldlyConfectionUnderground");
			}
		}
		else if (Main.dayTime)
		{
			if (Main.cloudAlpha > 0f && !Main.gameMenu)
			{
				music = MusicID.OtherworldRain;
			}
			else
			{
				music = MusicID.OtherworldHallow;
			}
		}
		else if (Main._shouldUseStormMusic)
		{
			if (Main.bloodMoon)
			{
				music = MusicID.OtherworldEerie;
			}
			else
			{
				music = MusicID.OtherworldRain;
			}
		}
		else if (WorldGen.oceanDepths((int)(Main.screenPosition.X + (float)(Main.screenWidth / 2)) / 16, (int)(Main.screenPosition.Y + (float)(Main.screenHeight / 2)) / 16))
		{
			if (Main.bloodMoon)
			{
				music = MusicID.OtherworldEerie;
			}
			else
			{
				music = MusicID.OtherworldOcean;
			}
		}
		else if (Main.SceneMetrics.ZoneDesert)
		{
			music = MusicID.OtherworldDesert;
		}
		else if (Main.remixWorld)
		{
			music = MusicID.OtherworldSpace;
		}
		else if (!Main.dayTime)
		{
			if (Main.bloodMoon)
			{
				music = MusicID.OtherworldEerie;
			}
			else
			{
				music = MusicID.OtherworldNight;
			}
		}
		return music;
	}

	private int DecideConfectionMusic()
	{
		int music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Confection");
		bool inTown = Main.SceneMetrics.TownNPCCount >= 3 && !Main.SceneMetrics.ZoneShadowCandle;
		int x = (int)(Main.SceneMetrics.Center.X / 16f);
		int y = (int)(Main.SceneMetrics.Center.Y / 16f);
		Tile tile = (WorldGen.InWorld(x, y) ? Main.tile[x, y] : Main.tile[0, 0]);
		if (tile.WallType == WallID.LihzahrdBrickUnsafe)
		{
			music = MusicID.Temple;
		}
		else if (Main.SceneMetrics.ZoneDungeon)
		{
			music = MusicID.Dungeon;
		}
		else if ((Main.bgStyle == 9 && Main.SceneMetrics.Center.Y < Main.worldSurface * 16.0 + (Main.screenHeight / 2)) || Main.undergroundBackground == 2)
		{
			music = MusicID.Mushroom;
		}
		else if (Main.SceneMetrics.ZoneCorrupt)
		{
			if (Main.SceneMetrics.ZoneCrimson && Main.SceneMetrics.BloodTileCount > Main.SceneMetrics.EvilTileCount)
			{
				if (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2))
				{
					music = MusicID.UndergroundCrimson;
				}
				else
				{
					music = MusicID.Crimson;
				}
			}
			else if (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.UndergroundCorruption;
			}
			else
			{
				music = MusicID.Corruption;
			}
		}
		else if (Main.SceneMetrics.ZoneCrimson)
		{
			if (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.UndergroundCrimson;
			}
			else
			{
				music = MusicID.Crimson;
			}
		}
		else if (Main.SceneMetrics.ZoneMeteor)
		{
			music = MusicID.Eerie;
		}
		else if (Main.SceneMetrics.ZoneGraveyard)
		{
			music = MusicID.Graveyard;
		}
		else if (Main.SceneMetrics.ZoneUndergroundDesert)
		{
			music = MusicID.UndergroundDesert;
		}
		else if (Main.SceneMetrics.ZoneDesert)
		{
			music = MusicID.Desert;
		}
		else if (Main.SceneMetrics.ZoneJungle)
		{
			if (Main.remixWorld)
			{
				if (Main.SceneMetrics.Center.Y > Main.rockLayer * 16.0 + (Main.screenHeight / 2))
				{
					music = MusicID.JungleDay;
				}
				else if (music == 7 && Main.SceneMetrics.Center.Y > (Main.rockLayer - 50.0) * 16.0 + (Main.screenHeight / 2))
				{
					music = MusicID.JungleDay;
				}
				else if (Main.SceneMetrics.Center.Y < Main.worldSurface * 16.0 + (Main.screenHeight / 2))
				{
					music = (Main.dayTime ? MusicID.SpaceDay : MusicID.SpaceNight);
				}
				else
				{
					music = MusicID.UndergroundJungle;
				}
			}
			else if (Main.SceneMetrics.Center.Y > Main.rockLayer * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.UndergroundJungle;
			}
			else if (Main.newMusic == MusicID.UndergroundJungle && Main.SceneMetrics.Center.Y > (Main.rockLayer - 50.0) * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.UndergroundJungle;
			}
			else if (Main._shouldUseStormMusic && Main.SceneMetrics.Center.Y < Main.worldSurface * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicID.Storm;
			}
			else if (Main.dayTime)
			{
				music = MusicID.JungleDay;
			}
			else
			{
				music = MusicID.JungleNight;
			}
		}
		else if (Main.SceneMetrics.ZoneSnow)
		{
			if (Main.SceneMetrics.Center.Y > Main.worldSurface * 16.0 + (Main.screenHeight / 2))
			{
				if (Main.remixWorld && Main.SceneMetrics.Center.Y > Main.rockLayer * 16.0 + (Main.screenHeight / 2))
				{
					music = MusicID.Snow;
				}
				else
				{
					music = MusicID.Ice;
				}
			}
			else if (Main.remixWorld)
			{
				music = (Main.dayTime ? MusicID.SpaceDay : MusicID.SpaceNight);
			}
			else
			{
				music = MusicID.Snow;
			}
		}
		else if (Main.SceneMetrics.Center.Y >= Main.worldSurface * 16.0 + (Main.screenHeight / 2) && (Main.remixWorld || !WorldGen.oceanDepths((int)(Main.screenPosition.X + (Main.screenWidth / 2)) / 16, (int)(Main.screenPosition.Y + (Main.screenHeight / 2)) / 16)))
		{
			if (Main.remixWorld && Main.SceneMetrics.Center.Y >= Main.rockLayer * 16.0 + (Main.screenHeight / 2))
			{
				music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Confection");
			}
			else
			{
				music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/ConfectionUnderground");
			}
			return music;
		}
		else if (Main.dayTime)
		{
			if (Main._shouldUseStormMusic)
			{
				music = MusicID.Storm;
			}
			else if (Main.cloudAlpha > 0f && !Main.gameMenu)
			{
				music = MusicID.Rain;
			}
			else if (Main._shouldUseWindyDayMusic && !Main.remixWorld)
			{
				music = MusicID.WindyDay;
			}
			else
			{
				music = MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Confection");
			}
		}
		else if (Main._shouldUseStormMusic)
		{
			if (Main.bloodMoon)
			{
				music = MusicID.Eerie;
			}
			else
			{
				music = MusicID.Storm;
			}
		}
		else if (WorldGen.oceanDepths((int)(Main.screenPosition.X + (float)(Main.screenWidth / 2)) / 16, (int)(Main.screenPosition.Y + (float)(Main.screenHeight / 2)) / 16))
		{
			if (Main.bloodMoon)
			{
				music = MusicID.Eerie;
			}
			else if (inTown)
			{
				if (Main.dayTime)
				{
					music = MusicID.TownDay;
				}
				else
				{
					music = MusicID.TownNight;
				}
			}
			else
			{
				music = (Main.dayTime ? MusicID.OceanDay : MusicID.OceanNight);
			}
		}
		else if (Main.remixWorld)
		{
			music = (Main.dayTime ? MusicID.SpaceDay : MusicID.SpaceNight);
		}
		else if (!Main.dayTime)
		{
			if (Main.bloodMoon)
			{
				music = MusicID.Eerie;
			}
			else if (Main.cloudAlpha > 0f && !Main.gameMenu)
			{
				music = MusicID.Rain;
			}
			else
			{
				music = MusicID.OverworldNight;
			}
		}
		return music;
	}

	public override string MapBackground => BackgroundPath;

	public override string BackgroundPath
    {
		get
		{
			if (Main.LocalPlayer.ZoneRockLayerHeight && !Main.LocalPlayer.ZoneSnow && !Main.LocalPlayer.ZoneDesert)
				return "TheConfectionRebirth/Biomes/ConfectionUndergroundMapBackground";
			else if (Main.LocalPlayer.ZoneSnow && !Main.LocalPlayer.ZoneRockLayerHeight)
				return "TheConfectionRebirth/Biomes/ConfectionIceBiomeMapBackground";
			else if (Main.LocalPlayer.ZoneRockLayerHeight && Main.LocalPlayer.ZoneSnow)
				return "TheConfectionRebirth/Biomes/ConfectionUndergroundIceMapBackground";
			else if (Main.LocalPlayer.ZoneDesert && !Main.LocalPlayer.ZoneRockLayerHeight)
				return "TheConfectionRebirth/Biomes/ConfectionDesertBiomeMapBackground";
			else if (Main.LocalPlayer.ZoneRockLayerHeight && Main.LocalPlayer.ZoneDesert)
				return "TheConfectionRebirth/Biomes/ConfectionUndergroundDesertMapBackground";

			return "TheConfectionRebirth/Biomes/ConfectionBiomeMapBackground";
		}
	}

	public override string BestiaryIcon => "TheConfectionRebirth/Biomes/BestiaryIcon1";

	//public override TileColorStyle TileColorStyle => TileColorStyle.Confection;
	//Why doesnt something like this exist, why must I have to IL edit to add my own tile colouring

	public override bool IsBiomeActive(Player player) => InModBiome(player);

	public static bool InModBiome(Player player) => CheckIfTileCountisNull() >= 125 && (player.ZoneOverworldHeight || player.ZoneDirtLayerHeight || player.ZoneRockLayerHeight || player.ZoneSkyHeight);

	private static int CheckIfTileCountisNull()
	{
		if (ModContent.GetInstance<ConfectionBiomeTileCount>() != null)
		{
			return ModContent.GetInstance<ConfectionBiomeTileCount>().confectionBlockCount;
		}
		return 0;
	}
}
