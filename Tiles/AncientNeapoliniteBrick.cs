using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using TheConfectionRebirth.Dusts;

namespace TheConfectionRebirth.Tiles
{
	[LegacyName("NeapoliniteBrick")]
	public class AncientNeapoliniteBrick : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileLighted[Type] = false;
            AddMapEntry(new Color(186, 134, 75));
            DustType = ModContent.DustType<NeapoliniteDust>();
            HitSound = SoundID.Tink;
        }
    }
}