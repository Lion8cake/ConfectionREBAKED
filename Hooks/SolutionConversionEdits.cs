using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Biomes;
using TheConfectionRebirth.Tiles;
using TheConfectionRebirth.Walls;

namespace TheConfectionRebirth.Hooks
{
	internal static class SolutionConversionEdits
	{
		internal static void Convert(On_WorldGen.orig_Convert_int_int_int_bool_bool orig, int i, int j, int conversionType, bool tiles, bool walls)
		{
			//Conversion Type:
			//7 = Forest
			//6 = Snow
			//5 = Desert
			//4 = Crimson
			//3 = Glowing Mushroom
			//2 = Hallow
			//1 = Corruption
			//0/default = purity
			orig.Invoke(i, j, conversionType, tiles, walls);
			if (!WorldGen.InWorld(i, j, 1) || (!tiles && !walls))
			{
				return;
			}
			Tile theTile = Main.tile[i, j];
			ushort type = theTile.TileType;
			ushort wall = theTile.WallType;
			if (!theTile.HasTile && wall <= 0)
			{
				return;
			}
			using (ConfectionReflectionUtilities.ConversionRecursionCtor())
			{
				if (conversionType == ModContent.GetInstance<ConfectionBiomeConversion>().Type)
				{
					walls = walls && wall > 0 && WallLoader.Convert(i, j, conversionType);
					tiles = tiles && theTile.HasTile && TileLoader.Convert(i, j, conversionType);
					if (walls)
					{
						#region Walls
						if (WallID.Sets.Conversion.Stone[wall] && wall != ModContent.WallType<CreamstoneWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneWall>());
						}
						else if (WallID.Sets.Conversion.Snow[wall] && wall != ModContent.WallType<CreamWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamWall>());
						}
						else if (WallID.Sets.Conversion.Dirt[wall] && wall != ModContent.WallType<CookieWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CookieWall>());
						}
						else if (WallID.Sets.Conversion.HardenedSand[wall] && wall != ModContent.WallType<CreamsandstoneWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamsandstoneWall>());
						}
						else if (WallID.Sets.Conversion.Sandstone[wall] && wall != ModContent.WallType<HardenedCreamsandWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<HardenedCreamsandWall>());
						}
						else if (WallID.Sets.Conversion.Grass[wall] && wall != ModContent.WallType<CreamGrassWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamGrassWall>());
						}
						else if (WallID.Sets.Conversion.Ice[wall] && wall != ModContent.WallType<OrangeIceWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<OrangeIceWall>());
						}
						else if (WallID.Sets.Conversion.NewWall1[wall] && wall != ModContent.WallType<Creamstone2Wall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<Creamstone2Wall>());
						}
						else if (WallID.Sets.Conversion.NewWall2[wall] && wall != ModContent.WallType<Creamstone3Wall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<Creamstone3Wall>());
						}
						else if (WallID.Sets.Conversion.NewWall3[wall] && wall != ModContent.WallType<Creamstone4Wall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<Creamstone4Wall>());
						}
						else if (WallID.Sets.Conversion.NewWall4[wall] && wall != ModContent.WallType<Creamstone5Wall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<Creamstone5Wall>());
						}
						else if (wall == WallID.Cloud)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<PinkFairyFlossWall>());
						}
						else if (wall == WallID.Cave6Unsafe || wall == WallID.Cave6Echo)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CookieStonedWall>());
						}
						else if (wall == WallID.Cave4Unsafe || wall == WallID.Cave4Echo)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<BlueCreamyMossyWall>());
						}
						else if (wall == WallID.Cave2Unsafe || wall == WallID.Cave2Echo)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<BrownCreamyMossyWall>());
						}
						else if (wall == WallID.CaveUnsafe || wall == WallID.Cave1Echo)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<GreenCreamyMossyWall>());
						}
						else if (wall == WallID.Cave5Unsafe || wall == WallID.Cave5Echo)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<PurpleCreamyMossyWall>());
						}
						else if (wall == WallID.Cave3Unsafe || wall == WallID.Cave3Echo)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<RedCreamyMossyWall>());
						}
						else if (wall == WallID.AmethystUnsafe || wall == WallID.AmethystEcho)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneAmethystWall>());
						}
						else if (wall == WallID.TopazUnsafe || wall == WallID.TopazEcho)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneTopazWall>());
						}
						else if (wall == WallID.SapphireUnsafe || wall == WallID.SapphireEcho)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneSapphireWall>());
						}
						else if (wall == WallID.EmeraldUnsafe || wall == WallID.EmeraldEcho)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneEmeraldWall>());
						}
						else if (wall == WallID.RubyUnsafe || wall == WallID.RubyEcho)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneRubyWall>());
						}
						else if (wall == WallID.DiamondUnsafe || wall == WallID.DiamondEcho)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(ModContent.GetInstance<ConfectionBiomeConversion>().Type, i, j, ref theTile, ModContent.WallType<CreamstoneDiamondWall>());
						}
						#endregion
					}
					if (tiles)
					{
						#region TileIDConversions
						if (type == TileID.Torches && TileID.Sets.Conversion.Torch(theTile, conversionType))
						{
							// We dont use Convert_ActuallyConvertTorch here due it hardcoding the use of tileID 4
							theTile.TileType = (ushort)ModContent.TileType<ConfectionTorch>();
							theTile.TileFrameY = 0;
							WorldGen.SquareTileFrame(i, j, true);
							NetMessage.SendTileSquare(-1, i, j, 1);
						}
						else if (TileID.Sets.Conversion.Stone[type] && type != ModContent.TileType<Creamstone>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<Creamstone>());
						}
						else if (TileID.Sets.Conversion.Sand[type] && type != ModContent.TileType<Creamsand>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<Creamsand>());
						}
						else if (TileID.Sets.Conversion.Grass[type] && type != ModContent.TileType<CreamGrass>() && type != ModContent.TileType<GolfGrassConfected>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamGrass>());
						}
						else if (TileID.Sets.Conversion.Ice[type] && type != ModContent.TileType<OrangeIce>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<OrangeIce>());
						}
						else if (TileID.Sets.Conversion.Sandstone[type] && type != ModContent.TileType<Creamsandstone>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<Creamsandstone>());
						}
						else if (TileID.Sets.Conversion.HardenedSand[type] && type != ModContent.TileType<HardenedCreamsand>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<HardenedCreamsand>());
						}
						else if (TileID.Sets.Conversion.Dirt[type] && type != ModContent.TileType<CookieBlock>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CookieBlock>());
						}
						else if (TileID.Sets.Conversion.Snow[type] && type != ModContent.TileType<CreamBlock>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamBlock>());
						}
						else if (TileID.Sets.Conversion.GolfGrass[type] && type != ModContent.TileType<GolfGrassConfected>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<GolfGrassConfected>());
						}
						else if (TileID.Sets.Conversion.Thorn[type])
						{
							WorldGen.KillTile(i, j);
							if (Main.netMode == NetmodeID.MultiplayerClient)
							{
								NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, i, j);
							}
						}
						#endregion

						#region ManualTileConverting
						else if (type == TileID.Ruby)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneRuby>());
						}
						else if (type == TileID.Sapphire)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneSaphire>());
						}
						else if (type == TileID.Diamond)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneDiamond>());
						}
						else if (type == TileID.Emerald)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneEmerald>());
						}
						else if (type == TileID.Amethyst)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneAmethyst>());
						}
						else if (type == TileID.Topaz)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneTopaz>());
						}
						else if (type == TileID.Cloud)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<PinkFairyFloss>());
						}
						else if (type == TileID.RainCloud)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<PurpleFairyFloss>());
						}
						else if (type == TileID.SnowCloud)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<BlueFairyFloss>());
						}
						else if (type == TileID.GreenMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossGreen>());
						}
						else if (type == TileID.BrownMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossBrown>());
						}
						else if (type == TileID.RedMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossRed>());
						}
						else if (type == TileID.BlueMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossBlue>());
						}
						else if (type == TileID.PurpleMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossPurple>());
						}
						else if (type == TileID.LavaMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossLava>());
						}
						else if (type == TileID.KryptonMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossKrypton>());
						}
						else if (type == TileID.XenonMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossXenon>());
						}
						else if (type == TileID.ArgonMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossArgon>());
						}
						else if (type == TileID.VioletMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossNeon>());
						}
						else if (type == TileID.RainbowMoss)
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CreamstoneMossHelium>());
						}

						if (type == TileID.Mud && (Main.tile[i - 1, j].TileType == ModContent.TileType<CreamGrass>() || Main.tile[i + 1, j].TileType == ModContent.TileType<CreamGrass>() || Main.tile[i, j - 1].TileType == ModContent.TileType<CreamGrass>() || Main.tile[i, j + 1].TileType == ModContent.TileType<CreamGrass>()))
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, ModContent.TileType<CookieBlock>());
						}
						#endregion
					}
				}
				else
				{
					if (walls)
					{
						if (conversionType == BiomeConversionID.Purity)
						{
							if (wall == ModContent.WallType<CreamGrassWall>() || wall == ModContent.WallType<CreamGrassWallSafe>())
							{
								ushort newType5 = WallID.JungleUnsafe;
								if (j < Main.worldSurface)
								{
									newType5 = ((WorldGen.genRand.Next(10) != 0) ? WallID.GrassUnsafe : WallID.FlowerUnsafe);
								}
								ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, newType5);
							}
						}

						if (wall == ModContent.WallType<CookieWall>() || wall == ModContent.WallType<CookieWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.DirtUnsafe);
						}
						else if (wall == ModContent.WallType<CookieStonedWall>() || wall == ModContent.WallType<CookieStonedWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.Cave6Unsafe);
						}
						else if (wall == ModContent.WallType<PinkFairyFlossWall>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.Cloud);
						}
						else if (wall == ModContent.WallType<BlueCreamyMossyWall>() || wall == ModContent.WallType<BlueCreamyMossyWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.Cave4Unsafe);
						}
						else if (wall == ModContent.WallType<BrownCreamyMossyWall>() || wall == ModContent.WallType<BrownCreamyMossyWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.Cave2Unsafe);
						}
						else if (wall == ModContent.WallType<GreenCreamyMossyWall>() || wall == ModContent.WallType<GreenCreamyMossyWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.CaveUnsafe);
						}
						else if (wall == ModContent.WallType<PurpleCreamyMossyWall>() || wall == ModContent.WallType<PurpleCreamyMossyWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.Cave5Unsafe);
						}
						else if (wall == ModContent.WallType<RedCreamyMossyWall>() || wall == ModContent.WallType<RedCreamyMossyWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.Cave3Unsafe);
						}
						else if (wall == ModContent.WallType<CreamstoneAmethystWall>() || wall == ModContent.WallType<CreamstoneAmethystWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.AmethystUnsafe);
						}
						else if (wall == ModContent.WallType<CreamstoneTopazWall>() || wall == ModContent.WallType<CreamstoneTopazWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.TopazUnsafe);
						}
						else if (wall == ModContent.WallType<CreamstoneSapphireWall>() || wall == ModContent.WallType<CreamstoneSapphireWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.SapphireUnsafe);
						}
						else if (wall == ModContent.WallType<CreamstoneEmeraldWall>() || wall == ModContent.WallType<CreamstoneEmeraldWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.EmeraldUnsafe);
						}
						else if (wall == ModContent.WallType<CreamstoneRubyWall>() || wall == ModContent.WallType<CreamstoneRubyWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.RubyUnsafe);
						}
						else if (wall == ModContent.WallType<CreamstoneDiamondWall>() || wall == ModContent.WallType<CreamstoneDiamondWallSafe>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertWall(conversionType, i, j, ref theTile, WallID.DiamondUnsafe);
						}
					}

					if (tiles)
					{
						if (type == ModContent.TileType<CookieBlock>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Dirt);
						}
						else if (type == ModContent.TileType<CreamBlock>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.SnowBlock);
						}
						else if (type == ModContent.TileType<CreamstoneRuby>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Ruby);
						}
						else if (type == ModContent.TileType<CreamstoneSaphire>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Sapphire);
						}
						else if (type == ModContent.TileType<CreamstoneDiamond>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Diamond);
						}
						else if (type == ModContent.TileType<CreamstoneEmerald>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Emerald);
						}
						else if (type == ModContent.TileType<CreamstoneAmethyst>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Amethyst);
						}
						else if (type == ModContent.TileType<CreamstoneTopaz>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Topaz);
						}
						else if (type == ModContent.TileType<PinkFairyFloss>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.Cloud);
						}
						else if (type == ModContent.TileType<PurpleFairyFloss>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.RainCloud);
						}
						else if (type == ModContent.TileType<BlueFairyFloss>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.SnowCloud);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossGreen>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.GreenMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossBrown>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.BrownMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossRed>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.RedMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossBlue>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.BlueMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossPurple>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.PurpleMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossLava>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.LavaMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossKrypton>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.KryptonMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossXenon>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.XenonMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossArgon>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.ArgonMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossNeon>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.VioletMoss);
						}
						else if (type == (ushort)ModContent.TileType<CreamstoneMossHelium>())
						{
							ConfectionReflectionUtilities.Convert_ActuallyConvertTile(conversionType, i, j, ref theTile, TileID.RainbowMoss);
						}
						else if (type == (ushort)ModContent.TileType<SacchariteBlock>() || type == (ushort)ModContent.TileType<EnchantedSacchariteBlock>())
						{
							if (Main.rand.NextBool(3))
							{
								WorldGen.KillTile(i, j);
							}
							else
							{
								WorldGen.KillTile(i, j, noItem: true);
							}
							if (Main.netMode == NetmodeID.MultiplayerClient)
							{
								NetMessage.SendData(MessageID.TileManipulation, -1, -1, null, 0, i, j);
							}
						}
					}
				}
			}
		}
	}
}
