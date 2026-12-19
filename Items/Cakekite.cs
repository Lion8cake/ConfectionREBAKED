using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items
{
    public class Cakekite : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 3;

			ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
			ItemID.Sets.IsBasicFish[Type] = true;
		}

        public override void SetDefaults()
        {
            Item.value = 50000;
            Item.rare = ItemRarityID.Orange;
            Item.maxStack = 9999;
        }
    }
}