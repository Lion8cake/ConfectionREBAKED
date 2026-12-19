using Terraria;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items
{
    public class CookieCutterShark : ModItem
    {
        public override void SetStaticDefaults()
        {
            Item.ResearchUnlockCount = 2;

			ItemID.Sets.CanBePlacedOnWeaponRacks[Type] = true;
			ItemID.Sets.IsQuestFish[Type] = true;
		}

        public override void SetDefaults()
        {
			Item.DefaultToQuestFish();
		}

        public override bool IsAnglerQuestAvailable()
        {
            return Main.hardMode;
        }

        public override void AnglerQuestChat(ref string description, ref string catchLocation)
        {
            description = Language.GetTextValue("Mods.TheConfectionRebirth.ItemAnglerChat.CookieCutterShark");
            catchLocation = Language.GetTextValue("Mods.TheConfectionRebirth.common.CaughtInConfection");
        }
    }
}
