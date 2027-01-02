using MonoMod.Cil;
using Terraria;
using Terraria.ID;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionRecipeEdits
	{
		internal static void RemoveMaterialFromUnusedRecipeGroups(ILContext il)
		{
			ILCursor c = new(il);
			ILLabel IL_0099 = null;
			int groupItem_varNum = -1;
			int recipeGround_varNum = -1;

			c.GotoNext(MoveType.After, i => i.MatchLdfld<RecipeGroup>(nameof(RecipeGroup.Items)), i => i.MatchCallvirt(out _), i => i.MatchStloc(out _), i => i.MatchBr(out IL_0099), i => i.MatchLdloca(out recipeGround_varNum), i => i.MatchCall(out _), i => i.MatchStloc(out groupItem_varNum));
			c.EmitLdloca(groupItem_varNum);
			c.EmitLdloca(recipeGround_varNum);
			c.EmitDelegate((ref int item, ref RecipeGroup value) =>
			{
				bool isActuallyUsed = false;
				for (int i = 0; i < Recipe.numRecipes; i++)
				{
					if (Main.recipe[i].HasRecipeGroup(value))
					{
						isActuallyUsed = true;
						break;
					}
				}
				if (isActuallyUsed)
				{
					ItemID.Sets.IsAMaterial[item] = true;
				}
			});
			c.EmitBr(IL_0099);
		}
	}
}
