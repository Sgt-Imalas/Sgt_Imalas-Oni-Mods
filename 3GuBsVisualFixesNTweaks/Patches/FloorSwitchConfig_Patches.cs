using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class FloorSwitchConfig_Patches
	{

        [HarmonyPatch(typeof(FloorSwitchConfig), nameof(FloorSwitchConfig.CreateBuildingDef))]
        public class FloorSwitchConfig_CreateBuildingDef_Patch
        {
            public static void Postfix(BuildingDef __result)
            {
                __result.ForegroundLayer = Grid.SceneLayer.TileFront;
            }
        }
	}
}
