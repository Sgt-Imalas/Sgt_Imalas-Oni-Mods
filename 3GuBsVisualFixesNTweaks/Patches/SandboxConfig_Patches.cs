using _3GuBsVisualFixesNTweaks.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class SandboxConfig_Patches
	{


        [HarmonyPatch(typeof(SandboxBuildingConfig), nameof(SandboxBuildingConfig.CreateBuildingDef))]
        public class SandboxBuildingConfig_CreateBuildingDef_Patch
        {
            public static void Postfix(BuildingDef __result)
            {
                //__result.AnimFiles = [Assets.GetAnim("vfnt_sandbox_skins_kanim")];
			}
        }

        [HarmonyPatch(typeof(SandboxBuildingConfig), nameof(SandboxBuildingConfig.DoPostConfigureComplete))]
        public class SandboxBuildingConfig_DoPostConfigureComplete_Patch
        {
            public static void Postfix(GameObject go)
			{
                var skin = go.AddOrGet<VFNT_SkinReplacer>();
				//skin.SkinKanimFile = Assets.GetAnim("vfnt_sandbox_skins_kanim");
				skin.DefaultSymbol = "box_4";
                skin.SrcKanimContainer = "vfnt_sandbox_frame_kanim";
                skin.AvailableSrcSymbols = [
                    "box_0",
                    "box_1",
                    "box_2",
                    "box_3",
                    "box_4",
                    "box_5",
                    "box_6",
                    "box_7",
                    "box_8"
                    ];

            }
        }
	}
}
