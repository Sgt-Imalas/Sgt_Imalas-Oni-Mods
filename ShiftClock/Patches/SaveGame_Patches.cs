using HarmonyLib;
using ShiftClock.Content.Scripts;

namespace ShiftClock.Patches
{
	internal class SaveGame_Patches
	{

        [HarmonyPatch(typeof(SaveGame), nameof(SaveGame.OnPrefabInit))]
        public class SaveGame_OnPrefabInit_Patch
        {
            public static void Postfix(SaveGame __instance)
			{
				__instance.gameObject.AddOrGet<ScheduleClockSelectionSaver>();
			}
        }
	}
}
