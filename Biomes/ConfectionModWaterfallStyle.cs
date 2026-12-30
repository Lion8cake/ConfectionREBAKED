using Microsoft.Xna.Framework.Graphics;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Biomes 
{
	public abstract class ConfectionModWaterfallStyle : ModWaterfallStyle 
	{
		/// <summary>
		/// Allows you to draw things behind the waterfall at the given coordinates. Return false to stop the game from drawing the waterfall normally. Returns true by default.
		/// </summary>
		/// <param name="currentWaterfallData">The current waterfall data, this is used inside of the waterfalls WaterfallData array.</param>
		/// <param name="i">The x position in tile coordinates.</param>
		/// <param name="j">The Y position in tile coordinates.</param>
		/// <param name="spriteBatch"></param>
		/// <returns></returns>
		public virtual bool PreDraw(int currentWaterfallData, int i, int j, SpriteBatch spriteBatch) 
		{
			return true;
		}

		internal static bool PreModWaterfallDraw(int currentWaterfallData, int i, int j, int type, SpriteBatch spriteBatch) 
		{
			bool flag = true;
			if (LoaderManager.Get<WaterFallStylesLoader>().Get(type) is ConfectionModWaterfallStyle) 
			{
				ConfectionModWaterfallStyle waterStyle = (ConfectionModWaterfallStyle)LoaderManager.Get<WaterFallStylesLoader>().Get(type);
				if (waterStyle != null) 
				{
					flag = waterStyle?.PreDraw(currentWaterfallData, i, j, spriteBatch) ?? true;
				}
			}
			return flag;
		}
	}
}
