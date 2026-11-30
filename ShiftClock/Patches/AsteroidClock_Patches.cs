using HarmonyLib;
using ShiftClock.Content.Scripts;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.UI;
using UtilLibs;

namespace ShiftClock.Patches
{
	internal class AsteroidClock_Patches
	{

        [HarmonyPatch(typeof(AsteroidClock), nameof(AsteroidClock.Awake))]
        public class AsteroidClock_Awake_Patch
        {
            public static void Postfix(AsteroidClock __instance)
            {
                SgtLogger.l("AsteroidClock.Awake");
                var underlay = __instance.rotationTransform.Find("AsteroidUnderlay");
                if(underlay == null)
                {
                    SgtLogger.error("Could not find asteroidUnderlay!");
                    return;
                }
                var clone = Util.KInstantiateUI(underlay.gameObject, __instance.rotationTransform.gameObject);
                clone.name = "ScheduleClockDonut";
				if (clone.TryGetComponent<Image>(out var img))
					UnityEngine.Object.DestroyImmediate(img);
                clone.AddComponent<ScheduleClockController>();

				clone.SetActive(true);
            }
        }
	}
}
