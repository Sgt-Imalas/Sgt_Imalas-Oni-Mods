using _3GuBsVisualFixesNTweaks.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class ComplexFabricatorSM_Patches
	{

		[HarmonyPatch(typeof(ComplexFabricatorSM), nameof(ComplexFabricatorSM.OnSpawn))]
		public class ComplexFabricatorSM_OnSpawn_Patch
		{
			public static bool Prefix(ComplexFabricatorSM __instance)
			{
				if (__instance.TryGetComponent<MetalRefineryTint>(out var tint))
				{
					tint.gameObject.AddComponent<VFNT_ComplexFabricatorSM>();
					return false;
				}
				return true;
			}
		}
	}
}
