using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;
using System.Collections.Generic;
using UnityEngine;
using UtilLibs;
using UtilLibs.SharedTweaks;

namespace _3GuBsVisualFixesNTweaks
{
    public class Mod : UserMod2
    {
        public override void OnLoad(Harmony harmony)
		{
			PUtil.InitLibrary(false);
			new POptions().RegisterOptions(this, typeof(Config));
			base.OnLoad(harmony);
            SgtLogger.LogVersion(this, harmony);

			TranslationFix.Register();
		}
		public override void OnAllModsLoaded(Harmony harmony, IReadOnlyList<KMod.Mod> mods)
		{
			base.OnAllModsLoaded(harmony, mods);
			CompatibilityNotifications.FixBrokenTimeout(harmony);
			CeilingLightOrientationFixer.ExecutePatch(harmony);
		}
		static class CeilingLightOrientationFixer
		{
			public static void ExecutePatch(Harmony harmony)
			{
				SgtLogger.l("Fixing Light offset of ceiling light");
				var m_TargetType = AccessTools.TypeByName("RotateEverything");

				var postfix = AccessTools.Method(typeof(CeilingLightOrientationFixer), "Postfix");
				if (m_TargetType != null)
				{
					var targetMethod = AccessTools.Method(m_TargetType, "ApplyCeilingLightOrientation", [typeof(Light2D), typeof(Orientation)]);
					if (targetMethod == null)
					{
						SgtLogger.warning("Could not find RotateEverything.ApplyCeilingLightOrientation!");
						return;
					}
					harmony.Patch(targetMethod, null, new HarmonyMethod(postfix));
				}
				else
				{
					SgtLogger.l("RotateEverything type not found.");
				}
			}

			//that mod puts a wrong offset that looks really ugly. restoring the proper vanilla offset
			public static void Postfix(Light2D light2D, Orientation orientation)
			{
				light2D.Offset = orientation switch
				{
					Orientation.Neutral or Orientation.FlipH => new Vector2(0.05f, 0.65f),
					Orientation.R90 => new Vector2(0.65f, 0.05f),
					Orientation.R180 or Orientation.FlipV => new Vector2(0.05f, 0.65f),
					Orientation.R270 => new Vector2(-0.65f, -0.05f),
					_ => new Vector2(0.05f, 0.65f)
				};

				if (!light2D.isSpawned)
					return;
				light2D.FullRefresh();
			}
		}

	}
}
