using HarmonyLib;
using ShiftClock.Content.Scripts;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.UI;
using UtilLibs;

namespace ShiftClock.Patches
{
	internal class ScheduleScreenEntry_Patches
	{

        [HarmonyPatch(typeof(ScheduleScreenEntry), nameof(ScheduleScreenEntry.Setup))]
        public class ScheduleScreenEntry_Setup_Patch
        {
            public static void Prefix(ScheduleScreenEntry __instance, Schedule schedule)
            {
                var reference = __instance.duplicateScheduleButton;
                int siblingIndex = reference.transform.GetSiblingIndex();
				var selectAsClock = Util.KInstantiateUI(reference.gameObject, reference.transform.parent.gameObject, false);

                var button = selectAsClock.GetComponent<KButton>();
                var scheduleIndex = ScheduleManager.Instance.schedules.IndexOf(schedule);
                //ui gets rebuilt when schedule composition is changes in any way
                if(scheduleIndex == -1)
                {
                    SgtLogger.warning(schedule.name + " has no valid index!");
                    scheduleIndex = 0;
                }
				button.onClick += () =>
                {
                    ScheduleClockSelectionSaver.Instance?.SetSelection(scheduleIndex);
				};
                selectAsClock.name = "SelectScheduleForClock";
                if(selectAsClock.transform.Find("FG")?.TryGetComponent<Image>(out var image )?? false)
                {
                    image.sprite = Assets.GetSprite("icon_clock");
                }
                if(selectAsClock.TryGetComponent<ToolTip>(out var tt))
                {
                    tt.SetSimpleTooltip(STRINGS.UI.SCHEDULE_CLOCK_INFO.BUTTON_TOOLTIP);
                }
                selectAsClock.transform.SetSiblingIndex(siblingIndex);
				selectAsClock.SetActive(true);
            }
        }
	}
}
