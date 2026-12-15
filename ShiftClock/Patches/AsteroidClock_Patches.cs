using HarmonyLib;
using ShiftClock.Content.Scripts;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UtilLibs;

namespace ShiftClock.Patches
{
	internal class AsteroidClock_Patches
	{

        [HarmonyPatch(typeof(AsteroidClock), nameof(AsteroidClock.Awake))]
        public class AsteroidClock_Awake_Patch
        {
            public static void Postfix(AsteroidClock __instance)
            {
                SgtLogger.l("AsteroidClock.Awake");
                var underlay = __instance.rotationTransform.Find("AsteroidUnderlay");
                if(underlay == null)
                {
                    SgtLogger.error("Could not find asteroidUnderlay!");
                    return;
                }
                var scheduleController = Util.KInstantiateUI(underlay.gameObject, __instance.rotationTransform.gameObject);
                scheduleController.name = "ScheduleClockDonut";
				if (scheduleController.TryGetComponent<Image>(out var img))
					UnityEngine.Object.DestroyImmediate(img);
               var clockController = scheduleController.AddComponent<ScheduleClockController>();
				scheduleController.SetActive(true);

                var markerRef = __instance.transform.Find("Marker");

                if(markerRef == null)
				{
					SgtLogger.error("Could not find Marker reference!");
					return;
				}
				int uiIndex = markerRef.GetSiblingIndex();
				var secondArrow = Util.KInstantiateUI(__instance.transform.Find("Marker").gameObject, __instance.gameObject);
				secondArrow.name = "ScheduleClockDonutArrow";
				RectTransform rect = secondArrow.GetComponent<RectTransform>();
				rect.localRotation = Quaternion.Euler(0f, 0f, 180f);
				rect.anchoredPosition += new Vector2(0f, 7f);
				rect.localScale = new Vector3(0.5f, 0.75f, 1f);
				rect.SetSiblingIndex(uiIndex);
				secondArrow.SetActive(true);


				var crewPortrait = MinionPortraitHelper.GetCrewPortraitPrefab();
				if(crewPortrait == null)
				{
					SgtLogger.error("Could not find crewPortrait prefab!");
					return;
				}
				var minionImage = Util.KInstantiateUI(crewPortrait, __instance.gameObject, true);
				minionImage.TryGetComponent<MinionPortraitHelper>(out var helper);
				minionImage.rectTransform().anchoredPosition += new Vector2(-40f, 40f);
				clockController.CrewPortraitDisplay = helper;

			}
		}		
	}
}
