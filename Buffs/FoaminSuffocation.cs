using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.Utilities;

namespace TheConfectionRebirth.Buffs
{
    public class FoaminSuffocation : ModBuff
    {
        public override void SetStaticDefaults()
        {
            Main.debuff[Type] = true;
            Main.buffNoSave[Type] = true;
            Main.buffNoTimeDisplay[Type] = true;
			BuffID.Sets.BuffTimeIsExtendedWithGameDifficulty[Type] = true;
			BuffID.Sets.NurseCannotRemoveDebuff[Type] = true;
        }

        public override void Update(Player player, ref int buffIndex)
        {
            player.cursed = true;
            player.sticky = true;
            player.GetModPlayer<ConfectionPlayer>().candySuffocation = true;

            LocalizedText[] deathReasons = Language.FindAll(Lang.CreateDialogFilter("Mods.TheConfectionRebirth.PlayerDeathReason.ChokedOutByRootbeer."));
            WeightedRandom<NetworkText> deathmessage = new();
            for (int i = 0; i < deathReasons.Length; i++)
            {
                deathmessage.Add(deathReasons[i].ToNetworkText(player.name));
            }
			player.Hurt(PlayerDeathReason.ByCustomReason(deathmessage), 5, 0);
		}
    }
}
