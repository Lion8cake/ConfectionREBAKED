using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items
{
    public class SugarFish : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 3;

			ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
			ItemID.Sets.IsBasicFish[Type] = true;
		}

        public override void SetDefaults()
        {
            Item.value = 150000;
            Item.rare = ItemRarityID.LightRed;
            Item.maxStack = 9999;
        }
    }
}