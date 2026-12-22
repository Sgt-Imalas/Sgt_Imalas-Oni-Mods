using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;

namespace RonivansLegacy_ChemicalProcessing.Patches
{
	internal class GroundRenderer_Patches
	{
		/// <summary>
		/// some weird vanilla race condition that calls this method before the ground renderer got initialized
		/// </summary>
		[HarmonyPatch(typeof(GroundRenderer), nameof(GroundRenderer.MarkDirty))]
		public static class GroundRenderer_MarkDirty_Patch
		{
			public static bool Prefix(GroundRenderer __instance) => __instance.dirtyChunks != null;
		}
	}
}
