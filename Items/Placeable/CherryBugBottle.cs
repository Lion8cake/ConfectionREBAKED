using Terraria;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
	[LegacyName("CherryBugBottleItem")]
	public class CherryBugBottle : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 1;
        }

        public override void SetDefaults()
        {
			Item.useStyle = 1;
			Item.useTurn = true;
			Item.useAnimation = 15;
			Item.useTime = 10;
			Item.autoReuse = true;
			Item.maxStack = Item.CommonMaxStack;
			Item.consumable = true;
            Item.createTile = ModContent.TileType<Tiles.CherryBugBottle>();
        }
	}
}
