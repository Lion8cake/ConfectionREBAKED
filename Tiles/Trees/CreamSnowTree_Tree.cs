using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.GameContent;
using Terraria.ModLoader;
using TheConfectionRebirth.Gores;

namespace TheConfectionRebirth.Tiles.Trees
{
    public class CreamSnowTreeBase : ModTree
    {
        public override void SetStaticDefaults()
        {
            GrowsOnTileId = new int[1] { ModContent.TileType<CreamBlock>() };
        }

		public override int CreateDust() 
		{
			return ModContent.DustType<Dusts.CreamwoodDust>();
		}

		public override Asset<Texture2D> GetTexture()
        {
            return ModContent.Request<Texture2D>("TheConfectionRebirth/Tiles/Trees/CreamSnowTree");
        }

        public override Asset<Texture2D> GetBranchTextures()
        {
            return ModContent.Request<Texture2D>("TheConfectionRebirth/Tiles/Trees/CreamSnowTree_Branches");
        }

        public override Asset<Texture2D> GetTopTextures()
        {
            return ModContent.Request<Texture2D>("TheConfectionRebirth/Tiles/Trees/CreamSnowTree_Tops");
        }

		public override TreePaintingSettings TreeShaderSettings => new TreePaintingSettings 
		{
			UseSpecialGroups = true,
			SpecialGroupMinimalHueValue = 11f / 72f,
			SpecialGroupMaximumHueValue = 0.25f,
			SpecialGroupMinimumSaturationValue = 0.88f,
			SpecialGroupMaximumSaturationValue = 1f
		};

		public override bool Shake(int x, int y, ref bool createLeaves) 
		{
			return false;
		}

		public override int SaplingGrowthType(ref int style) 
		{
			style = 0;
			return ModContent.TileType<Trees.CreamSapling>();
		}

		public override int TreeLeaf() 
		{
			return ModContent.GoreType<CreamTreeLeaf>();
		}

		public override int DropWood()
		{
			return ModContent.ItemType<Items.Placeable.CreamWood>();
		}
	}
}
