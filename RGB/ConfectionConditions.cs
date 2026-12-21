using ReLogic.Peripherals.RGB;
using System;
using Terraria;
using Terraria.ModLoader;
using TheConfectionRebirth.Biomes;

namespace TheConfectionRebirth.RGB
{
	public static class ConfectionConditions 
	{
		private class SimpleCondition : ChromaCondition
		{
			private Func<bool> _condition;

			public SimpleCondition(Func<bool> condition)
			{
				_condition = condition;
			}

			public override bool IsActive()
			{
				return _condition();
			}
		}

		private class SceneCondition : SimpleCondition
		{
			public SceneCondition(Func<SceneMetrics, bool> condition) : base(() => condition(Main.SceneMetrics))
			{
			}
		}

		public static class SurfaceBiome
		{
			private class SurfaceCondition : SceneCondition
			{
				public SurfaceCondition(Func<SceneMetrics, bool> condition) : base((SceneMetrics scene) => scene.ZoneOverworldHeight && condition(scene))
				{
				}
			}

			public static readonly ChromaCondition Confection = new SurfaceCondition((SceneMetrics scene) => !Main.gameMenu && ModLoader.HasMod(nameof(TheConfectionRebirth)) && ConfectionBiome.InModBiome(scene.PerspectivePlayer));
		}

		public static class UndergroundBiome
		{
			private class UndergroundCondition : SceneCondition
			{
				public UndergroundCondition(Func<SceneMetrics, bool> condition) : base((SceneMetrics scene) => !scene.ZoneOverworldHeight && condition(scene))
				{
				}
			}

			public static readonly ChromaCondition ConfectionIce = new UndergroundCondition((SceneMetrics scene) => !Main.gameMenu && ModLoader.HasMod(nameof(TheConfectionRebirth)) && scene.ZoneSnow && ConfectionBiome.InModBiome(scene.PerspectivePlayer));

			public static readonly ChromaCondition Confection = new UndergroundCondition((SceneMetrics scene) => !Main.gameMenu && ModLoader.HasMod(nameof(TheConfectionRebirth)) && ConfectionBiome.InModBiome(scene.PerspectivePlayer));

			public static readonly ChromaCondition ConfectionDesert = new UndergroundCondition((SceneMetrics scene) => !Main.gameMenu && ModLoader.HasMod(nameof(TheConfectionRebirth)) && scene.ZoneDesert && ConfectionBiome.InModBiome(scene.PerspectivePlayer));
		}

		public static class Boss
		{
		}

		public static readonly ChromaCondition InConfectionMenu = new SimpleCondition(() => Main.gameMenu && !ConfectionReflectionUtilities.GetIsLoading() && ModLoader.HasMod(nameof(TheConfectionRebirth)) && ModContent.GetInstance<ConfectionMenu>().IsSelected && !Main.drunkWorld);
	}
}
