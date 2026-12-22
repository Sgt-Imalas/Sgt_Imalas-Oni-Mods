using BionicBoostersPlus.Content.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BionicBoostersPlus.Patches
{
	internal class HeadquartersConfig_Patches
	{

        [HarmonyPatch(typeof(HeadquartersConfig), nameof(HeadquartersConfig.DoPostConfigureComplete))]
        public class HeadquartersConfig_DoPostConfigureComplete_Patch
        {
            public static void Postfix(GameObject go)
            {
                go.AddOrGet<BionicVistaPicker>();
            }
        }
	}
}
