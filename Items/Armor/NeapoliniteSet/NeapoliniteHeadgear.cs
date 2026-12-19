using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Armor.NeapoliniteSet
{
    [AutoloadEquip(EquipType.Head)]
    public class NeapoliniteHeadgear : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;

			AddArmorSet<NeapoliniteHeadgear, NeapoliniteConeMail, NeapoliniteGreaves>(this.GetLocalization("SetBonus"), PrimaryPart: ArmorSetBonus.PartType.Head);
		}

        public override void SetDefaults()
        {
            Item.value = 10000;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 4;
        }

		public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
		{
			player.GetModPlayer<ConfectionPlayer>().neapoliniteMage = true;
		}

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Magic) += 0.06f;
            player.statManaMax2 += 80;
        }
    }
}
