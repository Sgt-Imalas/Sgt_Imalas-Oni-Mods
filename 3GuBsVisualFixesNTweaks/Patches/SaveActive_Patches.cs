using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	/// <summary>
	/// small pump animation that plays on autocycle
	/// </summary>
	internal class SaveActive_Patches
	{


		[HarmonyPatch(typeof(SaveActive), nameof(SaveActive.ActiveateSaveIndicator))]
		public class SaveActive_ActiveateSaveIndicator_Patch
		{
			public static void Prefix(SaveActive __instance)
			{
				var kbac = __instance.controller;

				kbac.SetSymbolTint("water", Config.Instance.SavePumpRainbow ? UIUtils.GetRandomRainbowColor() : UIUtils.rgb(101, 204, 255));
			}
		}
	}
}
