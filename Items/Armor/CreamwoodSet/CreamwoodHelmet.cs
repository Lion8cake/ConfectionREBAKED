using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Armor.CreamwoodSet
{
    [AutoloadEquip(EquipType.Head)]
    public class CreamwoodHelmet : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;

            AddArmorSet<CreamwoodHelmet, CreamwoodBreastplate, CreamwoodGreaves>(this.GetLocalization("SetBonus"), PrimaryPart: ArmorSetBonus.PartType.Head);
        }

        public override void SetDefaults()
        {
            Item.rare = ItemRarityID.White;
            Item.defense = 2;
        }

        public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
        {
            player.statDefense += 1;
        }
    }
}