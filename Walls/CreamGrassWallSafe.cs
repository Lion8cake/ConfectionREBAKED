using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Walls
{
	[LegacyName("CreamGrassWallArtificial")]
	public class CreamGrassWallSafe : ModWall
    {
        public override void SetStaticDefaults()
        {
			WallID.Sets.Conversion.Grass[Type] = true;
			WallID.Sets.AllowsPlantsToGrow[Type] = true;
			Main.wallHouse[Type] = true;
            DustType = ModContent.DustType<CreamGrassDust>();
            AddMapEntry(new Color(100, 85, 54));
			RegisterItemDrop(ModContent.ItemType<Items.Placeable.CreamgrassWall>());
        }
    }
}