using _3GuBsVisualFixesNTweaks.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class Canvas_Patches
	{

		[HarmonyPatch(typeof(CanvasConfig), nameof(CanvasConfig.DoPostConfigureComplete))]
		public class CanvasConfig_DoPostConfigureComplete_Patch
		{
			public static void Postfix(GameObject go)
			{
				var skin = go.AddOrGet<VFNT_SkinReplacer>();
				//skin.SkinKanimFile = Assets.GetAnim("vfnt_sandbox_skins_kanim");
				skin.DefaultSymbol = "frame_1";
				skin.SrcKanimContainer = "vfnt_painting_frame_kanim";
				skin.AvailableSrcSymbols = [
					"frame_1",
					"frame_2",
					"frame_3",
					"frame_4",
					];
			}
		}
	}
}
