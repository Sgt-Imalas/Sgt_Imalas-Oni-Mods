using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using TUNING;
using UnityEngine;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class CeilingLightConfig_Patches
	{

        [HarmonyPatch(typeof(CeilingLightConfig), nameof(CeilingLightConfig.DoPostConfigureComplete))]
        public class CeilingLightConfig_DoPostConfigureComplete_Patch
        {
			[HarmonyPriority(Priority.Low)]
            public static void Postfix(GameObject go)
			{
				if (go.TryGetComponent<Light2D>(out var light))
				{
					light.Offset = new(0, 0.85f);
					SgtLogger.l("Setting Light Offset from " + LIGHT2D.CEILINGLIGHT_OFFSET + " to " + light.Offset);
				}
				else
					SgtLogger.error("Could not adjust light offset");
            }
        }
	}
}
