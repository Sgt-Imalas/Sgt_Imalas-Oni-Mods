using _3GuBsVisualFixesNTweaks.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class Tinkerable_Patches
	{

        [HarmonyPatch(typeof(Tinkerable), nameof(Tinkerable.MakePowerTinkerable))]
        public class Tinkerable_MakePowerTinkerable_Patch
        {
            public static void Postfix(GameObject prefab)
            {
                prefab.AddOrGet<TinkerableAnimSpeedTweaker>();
			}
        }
	}
}
