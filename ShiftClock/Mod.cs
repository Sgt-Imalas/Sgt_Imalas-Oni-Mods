using HarmonyLib;
using KMod;
using System.Collections.Generic;
using UtilLibs;

namespace ShiftClock
{
	public class Mod : UserMod2
	{
		public override void OnLoad(Harmony harmony)
		{
			SgtLogger.LogVersion(this, harmony);
			this.RegisterPOptions(typeof(Config));
			base.OnLoad(harmony);
			harmony.RegisterForLocalization(typeof(STRINGS));
		}

		public override void OnAllModsLoaded(Harmony harmony, IReadOnlyList<KMod.Mod> mods)
		{
			base.OnAllModsLoaded(harmony, mods);
			CompatibilityNotifications.FlagLoggingPrevention(mods);
			CompatibilityNotifications.FixBrokenTimeout(harmony);
		}
	}
}
