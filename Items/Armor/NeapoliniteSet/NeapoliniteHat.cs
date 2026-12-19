using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Armor.NeapoliniteSet
{
    [AutoloadEquip(EquipType.Head)]
    public class NeapoliniteHat : ModItem
    {
        public override void SetStaticDefaults()
        {
            CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;

			AddArmorSet<NeapoliniteHat, NeapoliniteConeMail, NeapoliniteGreaves>(this.GetLocalization("SetBonus"), PrimaryPart: ArmorSetBonus.PartType.Head);
		}

        public override void SetDefaults()
        {
            Item.value = 10000;
            Item.rare = ItemRarityID.LightRed;
            Item.defense = 2;
        }

		public override void UpdateArmorSet(Player player, ArmorSetBonus armorSetBonus)
        {
            player.GetModPlayer<ConfectionPlayer>().neapoliniteSummoner = true;
		}

        public override void UpdateEquip(Player player)
        {
            player.GetDamage(DamageClass.Summon) += 0.08f;
            player.maxMinions += 3;
        }
    }
}