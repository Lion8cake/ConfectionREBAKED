using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class ConfectionMusicBox : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
			ItemID.Sets.CanGetPrefixes[Type] = false;
			ItemID.Sets.ShimmerTransformToItem[Type] = ItemID.MusicBox;
			MusicLoader.AddMusicBox(Mod, MusicLoader.GetMusicSlot(Mod, "Sounds/Music/Confection"), Type, ModContent.TileType<Tiles.ConfectionMusicBox>());
        }

        public override void SetDefaults()
        {
			Item.DefaultToMusicBox(ModContent.TileType<Tiles.ConfectionMusicBox>(), 0);
		}
    }
}
