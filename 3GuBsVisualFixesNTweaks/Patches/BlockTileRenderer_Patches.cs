using HarmonyLib;
using Rendering;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using static STRINGS.BUILDING.STATUSITEMS;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class BlockTileRenderer_Patches
	{
		static bool? IsCompleted = null;
		[HarmonyPatch(typeof(BlockTileRenderer), nameof(BlockTileRenderer.MatchesDef))]
		public class BlockTileRenderer_MatchesDef_Patch
		{
			[HarmonyPrepare] public static bool Prepare() => Config.Instance.TileNoConnect;

			public static void Postfix(ref bool __result, GameObject go)
			{
				if (!__result || IsCompleted == null || go == null)
					return;
				if (IsCompleted.Value != go.TryGetComponent<BuildingComplete>(out _))
				{
					__result = false;
				}
			}
		}

		[HarmonyPatch(typeof(BlockTileRenderer), nameof(BlockTileRenderer.GetConnectionBits))]
		public class BlockTileRenderer_GetConnectionBits_Patch
		{
			[HarmonyPrepare] public static bool Prepare() => Config.Instance.TileNoConnect;
			public static void Prefix(int x, int y, int query_layer)
			{
				GameObject gameObject = Grid.Objects[y * Grid.WidthInCells + x, query_layer];
				if (gameObject != null)
				{
					IsCompleted = gameObject.TryGetComponent<BuildingComplete>(out _);
				}
			}
			public static void Postfix()
			{
				IsCompleted = null;
			}
		}
	}
}
