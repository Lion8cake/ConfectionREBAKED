using Terraria;
using Terraria.GameContent;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Placeable
{
    public class NeapoliniteBar : ModItem
    {
        public override void SetStaticDefaults()
        {
            ItemID.Sets.SortingPriorityMaterials[Item.type] = 90;
            Item.ResearchUnlockCount = 25;
			ItemTrader.ChlorophyteExtractinator.AddOption_Interchangable(Type, ItemID.HallowedBar);
		}

        public override void SetDefaults()
        {
			Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.NeapoliniteBar>());
			Item.value = 20000;
            Item.rare = ItemRarityID.LightRed;
		}
    }
}
