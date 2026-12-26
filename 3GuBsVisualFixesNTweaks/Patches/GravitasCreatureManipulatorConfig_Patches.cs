using _3GuBsVisualFixesNTweaks.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class GravitasCreatureManipulatorConfig_Patches
	{

        [HarmonyPatch(typeof(GravitasCreatureManipulatorConfig), nameof(GravitasCreatureManipulatorConfig.DoPostConfigureComplete))]
        public class GravitasCreatureManipulatorConfig_DoPostConfigureComplete_Patch
        {
            public static void Postfix(GameObject go)
            {
                go.AddOrGet<CritterFluxChargeMeter>();
                if(!go.TryGetComponent<SymbolOverrideController>(out _))
                {
                    SymbolOverrideControllerUtil.AddToPrefab(go);
                }
            }
        }
	}
}
