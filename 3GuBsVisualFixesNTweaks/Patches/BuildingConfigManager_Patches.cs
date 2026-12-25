using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class BuildingConfigManager_Patches
	{

		[HarmonyPatch(typeof(BuildingConfigManager), nameof(BuildingConfigManager.RegisterBuilding))]
		public class BuildingConfigManager_RegisterBuilding_Patch
		{
			public static void Postfix(BuildingConfigManager __instance)
			{
				var def = Assets.BuildingDefs.Last();
				if (def == null)
					return;

				if (def.BuildingComplete.TryGetComponent<AnimTileable>(out var src) && !def.BuildingUnderConstruction.TryGetComponent<AnimTileable>(out _))
				{
					var target = def.BuildingUnderConstruction.AddComponent<AnimTileable>();
					target.objectLayer = src.objectLayer;
					target.tags = src.tags;
				}
			}
		}
	}
}
