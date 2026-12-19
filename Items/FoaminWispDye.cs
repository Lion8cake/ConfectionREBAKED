using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Shaders;
using Terraria.ID;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Items
{
	public class FoaminWispDye : ModItem
	{
		public override void SetStaticDefaults() {
			if (!Main.dedServ) {
				Asset<Effect> pixelShaderRef = Main.PixelShaderRef;
				GameShaders.Armor.BindShader(
					Item.type,
					new ArmorShaderData(pixelShaderRef, "ArmorWisp").UseColor(1.2f, 1f, 0.8f).UseSecondaryColor(1f, 0.8f, 0.3f)
				);
			}
			Item.ResearchUnlockCount = 3;
		}

		public override void SetDefaults() {
			Item.maxStack = Item.CommonMaxStack;
			Item.value = Item.sellPrice(0, 1, 50);
			Item.rare = ItemRarityID.Orange;
		}
	}
}
