using System;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using TheConfectionRebirth.Buffs.NeapoliniteBuffs;

namespace TheConfectionRebirth.Items.Armor.NeapoliniteSet
{
    [AutoloadEquip(EquipType.Head)]
    public class NeapoliniteHelmet : ModItem
    {
		public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;

			AddArmorSet<NeapoliniteHelmet, NeapoliniteConeMail, NeapoliniteGreaves>(this.GetLocalization("SetBonus"), PrimaryPart: ArmorSetBonus.PartType.Head);
		}

        public override void SetDefaults()
        {
            Item.value = 10000;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 6;
        }

        public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
        {
            player.GetModPlayer<ConfectionPlayer>().neapoliniteRanger = true;
		}

        public override void UpdateEquip(Player player)
        {
            player.GetCritChance(DamageClass.Ranged) += 0.04f;
            player.GetDamage(DamageClass.Ranged) += 0.1f;
        }
    }
}
