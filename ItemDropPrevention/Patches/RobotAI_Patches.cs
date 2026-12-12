using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace ItemDropPrevention.Patches
{
	internal class RobotAI_Patches
    {
        [HarmonyPatch(typeof(RobotAi.Instance), nameof(RobotAi.Instance.OnBeginChore))]
        public class RobotAi_Instance_OnBeginChore_Patch
		{
			public static bool Prefix(RobotAi.Instance __instance)
			{
				return ModAssets.MarkForLaterDroppage(__instance.gameObject);
			}
		}
	}
}
