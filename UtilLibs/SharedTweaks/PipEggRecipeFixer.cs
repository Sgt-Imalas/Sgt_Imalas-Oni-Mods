using HarmonyLib;
using PeterHan.PLib.Core;
using System;
using System.Reflection;

namespace UtilLibs.SharedTweaks
{
	public class PipEggRecipeFixer : PForwardedComponent
	{
		public static void Register()
		{
			new PipEggRecipeFixer().RegisterForForwarding();
		}
		public override Version Version => new Version(1, 0, 0, 0);

		public override void Initialize(Harmony plibInstance)
		{
			try
			{
				var targetMethod = AccessTools.Method(typeof(EggCrackerConfig), nameof(EggCrackerConfig.CategorizeEggs));
				var m_postfix = AccessTools.Method(typeof(PipEggRecipeFixer), nameof(Postfix));
				plibInstance.Patch(targetMethod, postfix: new(m_postfix));
				Debug.Log(Assembly.GetExecutingAssembly().GetName().Name + ": " + this.GetType().ToString() + " successfully patched");
			}
			catch (Exception e)
			{
				Debug.LogWarning(Assembly.GetExecutingAssembly().GetName().Name + ": " + this.GetType().ToString() + " patch failed!");
				Debug.LogWarning(e.Message);
			}
		}
		/// <summary>
		/// Ensure that the base species egg is always the first (so the pip egg recipe is not eaten by merpip taking prio in a dlc5-less save)
		/// </summary>
		/// <param name="s"></param>
		/// <param name="__result"></param>
		/// <returns></returns>
		public static void Postfix()
		{
			try
			{
				Debug.Log("Sorting eggs...");
				foreach (var eggsData in EggCrackerConfig.EggsBySpecies.Values)
				{
					eggsData.Sort((a, b) => b.isBaseMorph.CompareTo(a.isBaseMorph));
				}
			}
			catch
			{
				Debug.LogWarning("Failed to sort eggs!");
			}
		}
	}

}
