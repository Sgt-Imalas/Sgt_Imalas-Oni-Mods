using _3GuBsSkinCollection.Content.Scripts;
using HarmonyLib;
using KMod;
using System.Collections.Generic;
using UtilLibs;

namespace _3GuBsSkinCollection
{
	public class Mod : UserMod2
	{
		public static Harmony HarmonyInstance;
		public override void OnLoad(Harmony harmony)
		{
			HarmonyInstance = harmony;
			SkinsAdder.InitializeFolderPath();
			SgtLogger.LogVersion(this, harmony);
			base.OnLoad(harmony);
		}

		public override void OnAllModsLoaded(Harmony harmony, IReadOnlyList<KMod.Mod> mods)
		{
			base.OnAllModsLoaded(harmony, mods);
			CompatibilityNotifications.FlagLoggingPrevention(mods);
			CompatibilityNotifications.FixBrokenTimeout(harmony);
		}
	}
}
