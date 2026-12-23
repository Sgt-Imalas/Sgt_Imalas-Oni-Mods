using BionicBoostersPlus.Content.ModDb;
using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace BionicBoostersPlus.Patches
{
	internal class VistaLayers_Patches
	{


		[HarmonyPatch(typeof(VistaLayers), nameof(VistaLayers.UnloadTextureOnRenderer))]
		public class VistaLayers_UnloadTextureOnRenderer_Patch
		{
			public static bool Prefix(string spritePath) => !spritePath.Contains(BB_Vistas.SpritePath);
		}


		[HarmonyPatch(typeof(VistaLayers), nameof(VistaLayers.LoadAndSetSpriteOnRenderer))]
		public class VistaLayers_LoadAndSetSpriteOnRenderer_Patch
		{
			static string _spritePath;
			public static void Prefix(string spritePath)
			{
				_spritePath = spritePath;
			}
			public static IEnumerable<CodeInstruction> Transpiler(ILGenerator _, IEnumerable<CodeInstruction> orig)
			{
				MethodInfo m_LoadSprite = AccessTools.GetDeclaredMethods(typeof(Resources))
					.First(m =>
					m.Name == nameof(Resources.Load) &&
					m.IsGenericMethodDefinition &&
					m.GetParameters().Length == 1 &&
					m.GetParameters()[0].ParameterType == typeof(string)
					).MakeGenericMethod(typeof(Sprite));

				foreach (var ci in orig)
				{
					yield return ci;
					if (ci.Calls(m_LoadSprite))
					{
						yield return new CodeInstruction(OpCodes.Call, AccessTools.Method(typeof(VistaLayers_LoadAndSetSpriteOnRenderer_Patch), nameof(LoadCustomVista)));
					}
				}
			}


			private static Sprite LoadCustomVista(Sprite existing)
			{
				if (existing == null && _spritePath.Contains(BB_Vistas.SpritePath))
				{
					existing = AssetUtils.LoadSpriteSimple(_spritePath);
					SgtLogger.l("custom vista load: " + _spritePath);
				}
				return existing;
			}
		}
	}
}
