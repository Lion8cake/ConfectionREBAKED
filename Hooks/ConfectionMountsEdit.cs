using Microsoft.Xna.Framework;
using System;
using Terraria;
using Terraria.ModLoader;

namespace TheConfectionRebirth.Hooks
{
	internal static class ConfectionMountsEdit
	{
		internal static bool RotatePixieMountHover(On_Mount.orig_Hover orig, Mount self, Player mountedPlayer)
		{
			bool flag = orig.Invoke(self, mountedPlayer);
			if (self._type == ModContent.MountType<Mounts.PixieStickMount>())
			{
				float value = (0f - mountedPlayer.velocity.Y) / self._data.dashSpeed;
				value = MathHelper.Clamp(value, -1f, 1f);
				float value2 = mountedPlayer.velocity.X / self._data.dashSpeed;
				value2 = MathHelper.Clamp(value2, -1f, 1f);
				float num12 = -(float)Math.PI / 16f * value * (float)mountedPlayer.direction;
				float num3 = (float)Math.PI / 16f * value2;
				float fullRotation3 = num12 + num3;
				mountedPlayer.fullRotation = fullRotation3;
				mountedPlayer.fullRotationOrigin = new Vector2((float)(mountedPlayer.width / 2), (float)mountedPlayer.height);
			}
			return flag;
		}
	}
}
