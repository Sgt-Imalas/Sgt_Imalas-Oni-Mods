using _3GuBsSkinCollection.Content.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace _3GuBsSkinCollection.Patches
{
	internal class BuildingConfigurationManager_Patches
	{
		[HarmonyPatch(typeof(BuildingConfigManager), "RegisterBuilding")]
		public class BuildingConfigManager_RegisterBuilding_Patch
		{
			private static readonly MethodInfo BuildingDefTargetMethod = AccessTools.Method(
					typeof(IBuildingConfig),
					nameof(IBuildingConfig.CreateBuildingDef));


			private static readonly MethodInfo PostConfigureCompleteTargetMethod = AccessTools.Method(
					typeof(IBuildingConfig),
					nameof(IBuildingConfig.DoPostConfigureComplete));

			private static readonly MethodInfo LocalGOTargetMethod = AccessTools.Method(
					typeof(UnityEngine.Object),
					nameof(UnityEngine.Object.DontDestroyOnLoad));



			public static IEnumerable<CodeInstruction> Transpiler(ILGenerator _, IEnumerable<CodeInstruction> orig)
			{
				var codes = orig.ToList();

				// find injection point
				var indexCreateDef = codes.FindIndex(ci => ci.opcode == OpCodes.Callvirt && ci.operand is MethodInfo f && f == BuildingDefTargetMethod);

				if (indexCreateDef == -1)
				{
					return codes;
				}

				var m_buildingdef_postfix = AccessTools.DeclaredMethod(typeof(BuildingConfigManager_RegisterBuilding_Patch), "CreateBuildingDef_Postfix");

				codes.InsertRange(indexCreateDef + 1, new[]
				{
					new CodeInstruction(OpCodes.Call, m_buildingdef_postfix)
						});

			

				return codes;
			}

			private static BuildingDef CreateBuildingDef_Postfix(BuildingDef def)
			{
				if (SkinsAdder.Instance.TargetIDWithAnimnameForSoundCopy.ContainsKey(def.PrefabID))
				{
					var sourceanim = def.AnimFiles.FirstOrDefault();
					foreach (var targetAnim in SkinsAdder.Instance.TargetIDWithAnimnameForSoundCopy[def.PrefabID])
					{
						if (!Assets.TryGetAnim(targetAnim, out _))
						{
							SgtLogger.warning(targetAnim + " coulnt be found for sound copying");
							continue;
						}
						SoundUtils.CopySoundsToAnim(targetAnim, sourceanim.name);
					}
				}
				return def;
			}
		}
	}
}
