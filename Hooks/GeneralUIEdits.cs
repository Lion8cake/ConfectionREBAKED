using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoMod.Cil;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.UI.Elements;
using Terraria.IO;
using Terraria.ModLoader;
using Terraria.UI;

namespace TheConfectionRebirth.Hooks
{
	internal static class GeneralUIEdits
	{
		internal static void ConfectionWorldIconEdit(On_UIWorldListItem.orig_ctor orig, UIWorldListItem self, WorldFileData data, int orderInList, bool canBePlayed, bool hasBeenPlayedByActivePlayer, bool isNewlyGenerated)
		{
			orig.Invoke(self, data, orderInList, canBePlayed, hasBeenPlayedByActivePlayer, isNewlyGenerated);
			bool confData = self.Data.TryGetHeaderData(ModContent.GetInstance<ConfectionWorldGeneration>(), out var _data);
			UIElement WorldIcon = self.GetWorldIcon();
			WorldFileData Data = self.GetData();
			if (confData)
			{
				#region RegularSeedIcon
				if (_data.GetBool("HasConfection") && !Data.RemixWorld && !Data.DrunkWorld && !Data.Anniversary && !Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionNormal"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(1f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region AnniversarySeedIcon
				if (_data.GetBool("HasConfection") && !Data.RemixWorld && !Data.DrunkWorld && Data.Anniversary && !Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionAnniversary"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(0f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region DontStarveSeedIcon
				if (_data.GetBool("HasConfection") && !Data.RemixWorld && !Data.DrunkWorld && !Data.Anniversary && Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionDontStarve"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(0f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region DrunkSeedIcon
				if (!Data.RemixWorld && Data.DrunkWorld && !Data.Anniversary && !Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionDrunk"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(1f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region FTWSeedIcon
				if (_data.GetBool("HasConfection") && !Data.RemixWorld && !Data.DrunkWorld && !Data.Anniversary && !Data.DontStarve && Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionForTheWorthy"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(0f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region NotTheBeesSeedIcon
				if (_data.GetBool("HasConfection") && !Data.RemixWorld && !Data.DrunkWorld && !Data.Anniversary && !Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionNotTheBees"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(0f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region NoTrapsSeedIcon
				if (_data.GetBool("HasConfection") && !Data.RemixWorld && !Data.DrunkWorld && !Data.Anniversary && !Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionTrap"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(1f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region RemixSeedIcon
				if (_data.GetBool("HasConfection") && Data.RemixWorld && !Data.DrunkWorld && !Data.Anniversary && !Data.DontStarve && !Data.ForTheWorthy && !Data.ZenithWorld && !Data.NotTheBees && !Data.NoTrapsWorld && Data.IsHardMode)
				{
					UIElement worldIcon = WorldIcon;
					UIImage element = new UIImage(ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionRemix"))
					{
						Top = new StyleDimension(0f, 0f),
						Left = new StyleDimension(1f, 0f),
						IgnoresMouseInteraction = true
					};
					worldIcon.Append(element);
				}
				#endregion

				#region ZenithSeedIcon
				if (Data.RemixWorld && Data.DrunkWorld)
				{
					UIElement worldIcon = WorldIcon;
					Asset<Texture2D> obj = ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldIcons/ConfectionEverything", (AssetRequestMode)1);
					int _glitchVariation = self.GetGlitchVariation();
					int _glitchFrame = self.GetGlitchFrame();
					int _glitchFrameCounter = self.GetGlitchCounter();
					if (!TheConfectionRebirth.instance.ZenithSeedWorlds.ContainsKey(worldIcon.UniqueId))
					{
						TheConfectionRebirth.instance.ZenithSeedWorlds.Add(worldIcon.UniqueId, false);
					}
					if (_glitchFrame == 0 && _glitchFrameCounter == 0 && _glitchVariation < 3)
					{
						TheConfectionRebirth.instance.ZenithSeedWorlds[worldIcon.UniqueId] = Main.rand.NextBool(2);
					}
					int width = TheConfectionRebirth.instance.ZenithSeedWorlds[worldIcon.UniqueId] ? 0 : _glitchVariation;
					int height = TheConfectionRebirth.instance.ZenithSeedWorlds[worldIcon.UniqueId] ? 0 : _glitchFrame;
					UIImageFramed uIImageFramed = new UIImageFramed(obj, obj.Frame(7, 16, width, height));
					uIImageFramed.Left = new StyleDimension(0f, 0f);
					worldIcon.Append(uIImageFramed);
				}
				#endregion
			}
		}

		internal static void AddGoodToWorldgenBar(ILContext il)
		{
			ILCursor c = new(il);
			c.GotoNext(MoveType.After,
				i => i.MatchLdfld<UIGenProgressBar>("_texOuterCrimson"),
				i => i.MatchCallvirt<Asset<Texture2D>>("get_Value"),
				i => i.MatchLdloc(out _),
				i => i.MatchCall("Terraria.Utils", "TopLeft"));
			c.EmitLdcI4(0); //new Rectange(0, 0, 266, 70)
			c.EmitLdcI4(0);
			c.EmitLdcI4(266);
			c.EmitLdcI4(70);
			c.EmitNewobj(typeof(Rectangle).GetConstructor([typeof(int), typeof(int), typeof(int), typeof(int)]));
			c.GotoNext(MoveType.Before, i => i.MatchCallvirt<SpriteBatch>("Draw"));
			c.EmitDelegate((SpriteBatch spriteBatch, Texture2D tex, Vector2 topLeft, Rectangle rect, Color white) => {
				bool flag = ConfectionWorldGeneration.confection;
				bool flag2 = ConfectionWorldGeneration.generatingRandomGood;
				if (WorldGen.drunkWorldGen && Main.rand.Next(2) == 0)
				{
					flag = Main.rand.Next(2) == 0;
					flag2 = Main.rand.Next(4) == 0;
				}
				if (!flag2)
				{
					spriteBatch.Draw(tex, topLeft, rect, white);
					spriteBatch.Draw(flag ? TheConfectionRebirth.texOuterConfection.Value : TheConfectionRebirth.texOuterHallow.Value, topLeft, white);
				}
			}); //thanks alf for the delegate :sob:
			c.EmitLdarg(1);
			c.EmitDelegate(() =>
			{
				return TextureAssets.MagicPixel.Value;
			});
			c.EmitDelegate(() =>
			{
				return Vector2.Zero;
			});
			c.EmitDelegate(() =>
			{
				return Color.Transparent;
			});
		}
	}
}
