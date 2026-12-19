using Terraria.DataStructures;
using Terraria.GameContent.Creative;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items.Armor.NeapoliniteSet
{
    [AutoloadEquip(EquipType.Head)]
    public class AncientNeapoliniteHelmet : NeapoliniteHelmet
    {
		public override void SetStaticDefaults()
		{
			CreativeItemSacrificesCatalog.Instance.SacrificeCountNeededByItemId[Type] = 1;

			AddArmorSet<AncientNeapoliniteHelmet, NeapoliniteConeMail, NeapoliniteGreaves>(this.GetLocalization("SetBonus"), PrimaryPart: ArmorSetBonus.PartType.Head);
		}
	}
}
