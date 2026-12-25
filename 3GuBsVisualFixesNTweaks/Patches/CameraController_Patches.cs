using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Patches
{
	internal class CameraController_Patches
	{

        [HarmonyPatch(typeof(CameraController), nameof(CameraController.OnPrefabInit))]
        public class CameraController_OnPrefabInit_Patch
        {
            public static void Postfix(CameraController __instance)
            {
                SgtLogger.l("CameraController.OnPrefabInit");
				LightBuffer lightBuffer = __instance.lightBufferCamera.gameObject.GetComponent<LightBuffer>();

				if(lightBuffer == null)
				{
					SgtLogger.warning("No light buffer found!");
					return;
				}

				var CustomCone = AssetUtils.LoadSpriteSimple("VFNT_LightCone.png");
				if (CustomCone == null)
				{
					SgtLogger.warning("no custom light cone found!");
					return;
				}

				var mat = new Material(lightBuffer.ConeMaterial);
				mat.mainTexture = CustomCone.texture;


				__instance.LightBufferMaterial = mat;
				lightBuffer.ConeMaterial = mat;

				SgtLogger.l("Custom light cone applied");
			}
        }
	}
}
