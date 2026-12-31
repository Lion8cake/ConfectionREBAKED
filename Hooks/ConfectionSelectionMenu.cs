using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using MonoMod.Utils;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.States;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;
using Terraria.UI.Gamepad;

namespace TheConfectionRebirth.Hooks 
{
	internal static class ConfectionSelectionMenu
	{
		private static readonly GroupOptionButton<HallowOptions>[] HallowedButtons =
				new GroupOptionButton<HallowOptions>[Enum.GetValues<HallowOptions>().Length];

		public static void ILBuildPage(ILContext il)
		{
			var c = new ILCursor(il);

			// Increase world gen container size
			c.GotoNext(MoveType.After, i => i.MatchLdcI4(18));

			c.Emit(OpCodes.Ldc_I4, 48);
			c.Emit(OpCodes.Add);

			c.GotoNext(MoveType.After, i => i.MatchLdcR4(170f)); // Fix page position

			c.Emit(OpCodes.Ldc_R4, 38f);
			c.Emit(OpCodes.Add);
		}

		public static void ILMakeInfoMenu(ILContext il)
		{
			var c = new ILCursor(il);

			int containerVarNum = -1; // 0
			int accumulatedHeightVarNum = -1; // 1
			int accumulatedWidthVarNum = -1;

			// Getting spacing indexes for copying later
			c.GotoNext(MoveType.After, 
				i => i.MatchLdloc(out containerVarNum), 
				i => i.MatchLdloc(out accumulatedHeightVarNum), 
				i => i.MatchLdarg(0), 
				i => i.MatchLdftn<UIWorldCreation>("ClickEvilOption"), 
				i => i.MatchNewobj<UIElement.MouseEvent>(".ctor"), 
				i => i.MatchLdstr("evil"),
				i => i.MatchLdloc(out accumulatedWidthVarNum));
			c.GotoNext(MoveType.Before, i => i.MatchLdloc(accumulatedHeightVarNum));
			int startOfSpacing = c.Index;
			c.GotoNext(MoveType.After, i => i.MatchCall(out _));
			int endOfSpacing = c.Index;

			// Navigate to position to add options 
			c.Index = c.Instrs.Count - 1;
			c.GotoPrev(i => i.MatchLdcR4(48));
			c.GotoNext(i => i.MatchCall(out _));
			c.Index++;

			// Adding Hallowed options
			c.Emit(OpCodes.Ldarg_0); // self
			c.Emit(OpCodes.Ldloc, containerVarNum); // container
			c.Emit(OpCodes.Ldloc, accumulatedHeightVarNum); // accumulatedHeight
			c.Emit(OpCodes.Ldloc, accumulatedWidthVarNum); // usableWidthPercent
			c.EmitDelegate((UIWorldCreation self, UIElement container, float accumulatedHeight, float usableWidthPercent) =>
				AddHallowOptions(self, container, accumulatedHeight, ClickHallowedOption, "hallow",
					usableWidthPercent));

			// Copying IL for spacing and horizontal bar
			c.Instrs.InsertRange(c.Index, c.Instrs.ToArray()[startOfSpacing..endOfSpacing]);
		}

		internal static void ILSetUpGamepadPoints(ILContext il)
		{
			var c = new ILCursor(il);

			int snapPointsVarNum = -1;
			int snapGroupEvilVarNum = -1;
			int uLinkPointVarNum = -1;
			int uILinkPointBottomSettingsVarNum = -1;
			int controllerPositionIDVarNum = -1;
			int arrayEvilVarNum = -1;

			VariableDefinition snapGroupGoodVarNum = new(il.Import(typeof(List<SnapPoint>)));
			il.Body.Variables.Add(snapGroupGoodVarNum);

			VariableDefinition arrayGoodVarNum = new(il.Import(typeof(UILinkPoint[])));
			il.Body.Variables.Add(arrayGoodVarNum);

			c.GotoNext(MoveType.After, i => i.MatchLdarg(0), i => i.MatchLdloc(out snapPointsVarNum), i => i.MatchLdstr("evil"), i => i.MatchCall<UIWorldCreation>("GetSnapGroup"), i => i.MatchStloc(out snapGroupEvilVarNum));
			c.EmitLdloc(snapPointsVarNum);
			c.EmitDelegate((List<SnapPoint> snapPoints) => 
			{
				return GetSnapGroup(snapPoints, "hallow");
			});
			c.EmitStloc(snapGroupGoodVarNum);

			c.GotoNext(i => i.MatchLdloc(out controllerPositionIDVarNum), i => i.MatchCallvirt<Dictionary<int, UILinkPoint>>("get_Item"), i => i.MatchStloc(out uLinkPointVarNum));
			c.GotoNext(i => i.MatchLdloc(uLinkPointVarNum), i => i.MatchStloc(out uILinkPointBottomSettingsVarNum));
			c.GotoNext(MoveType.After, i => i.MatchLdloc(out _), i => i.MatchLdloc(snapGroupEvilVarNum), i => i.MatchCallvirt<List<SnapPoint>>("get_Count"), i => i.MatchBlt(out _));
			c.EmitLdloca(controllerPositionIDVarNum);
			c.EmitLdloc(uLinkPointVarNum);
			c.EmitLdloc(snapGroupGoodVarNum);
			c.EmitDelegate((ref int num, UILinkPoint uILinkPoint, List<SnapPoint> snapGroupGood) =>
			{
				UILinkPoint[] arrayGood = new UILinkPoint[snapGroupGood.Count];
				for (int l = 0; l < snapGroupGood.Count; l++)
				{
					UILinkPointNavigator.SetPosition(num, snapGroupGood[l].Position);
					uILinkPoint = UILinkPointNavigator.Points[num];
					uILinkPoint.Unlink();
					arrayGood[l] = uILinkPoint;
					num++;
				}
				return arrayGood;
			});

			c.EmitStloc(arrayGoodVarNum);
			c.GotoNext(MoveType.After, i => i.MatchLdloc(out arrayEvilVarNum), i => i.MatchLdlen(), i => i.MatchConvI4(), i => i.MatchBlt(out _), i => i.MatchLdloc(arrayEvilVarNum));
			c.EmitLdloc(uILinkPointBottomSettingsVarNum); //uILinkPoint2 //Create button
			c.EmitLdloca(arrayGoodVarNum);
			c.EmitDelegate((UILinkPoint[] prevArray, UILinkPoint uILinkPoint2, ref UILinkPoint[] arrayGood) =>
			{
				LoopHorizontalLineLinks(arrayGood);
				EstablishUpDownRelationship(prevArray, arrayGood);
				for (int n = 0; n < arrayGood.Length; n++)
				{
					arrayGood[n].Down = uILinkPoint2.ID;
				}
				return arrayGood;
			});

			for (int i = 0; i < 4; i++)
			{
				c.GotoNext(MoveType.After, i => i.MatchLdloc(arrayEvilVarNum));
				c.EmitLdloc(arrayGoodVarNum);
				c.EmitDelegate((UILinkPoint[] prevArray, UILinkPoint[] arrayGood) =>
				{
					return arrayGood;
				});
			}
		}

		#region voidsFromUIWorldCreation
		private static List<SnapPoint> GetSnapGroup(List<SnapPoint> ptsOnPage, string groupName) //Should just reflect the UIWorldCreation.GetSnapGroup method tbh
		{
			List<SnapPoint> list = ptsOnPage.Where((SnapPoint a) => a.Name == groupName).ToList();
			list.Sort(SortPoints);
			return list;
		}

		private static int SortPoints(SnapPoint a, SnapPoint b)
		{
			return a.Id.CompareTo(b.Id);
		}

		private static void LoopHorizontalLineLinks(UILinkPoint[] pointsLine)
		{
			for (int i = 1; i < pointsLine.Length - 1; i++)
			{
				pointsLine[i - 1].Right = pointsLine[i].ID;
				pointsLine[i].Left = pointsLine[i - 1].ID;
				pointsLine[i].Right = pointsLine[i + 1].ID;
				pointsLine[i + 1].Left = pointsLine[i].ID;
			}
		}

		private static void EstablishUpDownRelationship(UILinkPoint[] topSide, UILinkPoint[] bottomSide)
		{
			int num = Math.Max(topSide.Length, bottomSide.Length);
			for (int i = 0; i < num; i++)
			{
				int num2 = Math.Min(i, topSide.Length - 1);
				int num3 = Math.Min(i, bottomSide.Length - 1);
				topSide[num2].Down = bottomSide[num3].ID;
				bottomSide[num3].Up = topSide[num2].ID;
			}
		}
		#endregion

		public static void OnSetDefaultOptions(On_UIWorldCreation.orig_SetDefaultOptions orig, UIWorldCreation self)
		{
			orig(self);

			ModContent.GetInstance<ConfectionWorldGeneration>().SelectedHallowOption = HallowOptions.Random;
			foreach (GroupOptionButton<HallowOptions> hallowButton in HallowedButtons)
			{
				hallowButton.SetCurrentOption(HallowOptions.Random);
			}
		}

		public static void ILShowOptionDescription(ILContext il)
		{
			var c = new ILCursor(il);
			int localizedTextVarNum = -1;

			// Navigate to before final break
			c.Index = c.Instrs.Count - 1;
			c.GotoPrev(i => i.MatchBrfalse(out _), i => i.MatchLdarg(0), il => il.MatchLdfld(out _), i => i.MatchLdloc(out localizedTextVarNum));

			// Add description handling logic
			c.Emit(OpCodes.Pop);
			c.Emit(OpCodes.Ldloc, localizedTextVarNum); // localizedText
			c.Emit(OpCodes.Ldarg_2); // listeningElement
			c.EmitDelegate((LocalizedText localizedText, UIElement listeningElement) =>
				listeningElement is not GroupOptionButton<HallowOptions> hallowButton ? localizedText : hallowButton.Description);
			c.Emit(OpCodes.Stloc, localizedTextVarNum);
			c.Emit(OpCodes.Ldloc, localizedTextVarNum);
		}

		private static void AddHallowOptions(UIWorldCreation self, UIElement container, float accumulatedHeight,
												 UIElement.MouseEvent clickEvent, string tagGroup,
												 float usableWidthPercent)
		{
			LocalizedText[] titles = {
				Language.GetText(Language.GetTextValue("Mods.TheConfectionRebirth.HallowSelection.Random.Title")),
				Language.GetText(Language.GetTextValue("Mods.TheConfectionRebirth.HallowSelection.Hallow.Title")),
				Language.GetText(Language.GetTextValue("Mods.TheConfectionRebirth.HallowSelection.Confection.Title")),
			};
			LocalizedText[] descriptions = {
				Language.GetText(Language.GetTextValue("Mods.TheConfectionRebirth.HallowSelection.Random.Description")),
				Language.GetText(Language.GetTextValue("Mods.TheConfectionRebirth.HallowSelection.Hallow.Description")),
				Language.GetText(Language.GetTextValue("Mods.TheConfectionRebirth.HallowSelection.Confection.Description")),
			};
			Color[] colors = {
				Color.White,
				Color.LightPink,
				Color.LightYellow,
			};
			Asset<Texture2D>[] icons = {
				Main.Assets.Request<Texture2D>("Images/UI/WorldCreation/IconEvilRandom"),
				ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldCreation/IconGoodHallow"),
				ModContent.Request<Texture2D>("TheConfectionRebirth/Assets/WorldCreation/IconGoodConfection"),
			};
			for (int i = 0; i < HallowedButtons.Length; i++)
			{
				var groupOptionButton = new global::TheConfectionRebirth.Hooks.GroupOptionButton<HallowOptions>(
					Enum.GetValues<HallowOptions>()[i],
					titles[i],
					descriptions[i],
					colors[i],
					icons[i],
					1f,
					1f,
					16f)
				{
					Width = StyleDimension.FromPixelsAndPercent(
						-4 * (HallowedButtons.Length - 1),
						1f / HallowedButtons.Length * usableWidthPercent),
					Left = StyleDimension.FromPercent(1f - usableWidthPercent),
					HAlign = i / (float)(HallowedButtons.Length - 1),
				};
				groupOptionButton.Top.Set(accumulatedHeight, 0f);
				groupOptionButton.OnLeftMouseDown += clickEvent;
				groupOptionButton.OnMouseOver += self.ShowOptionDescription;
				groupOptionButton.OnMouseOut += self.ClearOptionDescription;
				groupOptionButton.SetSnapPoint(tagGroup, i);
				container.Append(groupOptionButton);
				HallowedButtons[i] = groupOptionButton;
			}
		}

		private static void ClickHallowedOption(UIMouseEvent evt, UIElement listeningElement)
		{
			var groupOptionButton = (GroupOptionButton<HallowOptions>)listeningElement;
			ModContent.GetInstance<ConfectionWorldGeneration>().SelectedHallowOption = groupOptionButton.OptionValue;

			foreach (GroupOptionButton<HallowOptions> hallowButton in HallowedButtons)
			{
				hallowButton.SetCurrentOption(groupOptionButton.OptionValue);
			}
		}
	}
}