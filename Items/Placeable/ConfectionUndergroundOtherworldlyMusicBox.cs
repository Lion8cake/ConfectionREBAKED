using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class ConfectionUndergroundOtherworldlyMusicBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
			ItemID.Sets.CanGetPrefixes[Type] = false;
			ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
			MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/OtherworldlyConfectionUnderground"), Type, ModContent.TileType<Tiles.ConfectionUndergroundOtherworldlyMusicBox>());
        }

        public override void SetDefaults()
        {
			Item.DefaultToMusicBox(ModContent.TileType<Tiles.ConfectionUndergroundOtherworldlyMusicBox>(), 0);
		}
    }
}
