using _3GuBsVisualFixesNTweaks.Scripts;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class DetailsScreen_Patches
	{
		[HarmonyPatch(typeof(DetailsScreen), "OnPrefabInit")]
		public static class CustomSideScreenPatch_SatelliteCarrier
		{
			public static void Postfix(List<DetailsScreen.SideScreenRef> ___sideScreens)
			{
				UIUtils.AddClonedSideScreen<VFNT_IReplaceableSkinSelectorSidescreen>("VFNT_SymbolSkinSelectorSidescreen", "ArtableSelectionSideScreen", typeof(ArtableSelectionSideScreen));
			}
		}
	}
}
