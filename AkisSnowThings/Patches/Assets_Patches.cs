using HarmonyLib;
using UtilLibs;

namespace AkisSnowThings.Patches
{
	internal class Assets_Patches
	{

        [HarmonyPatch(typeof(Assets), nameof(Assets.OnPrefabInit))]
        public class Assets_OnPrefabInit_Patch
        {
            public static void Prefix(Assets __instance)
			{
				InjectionMethods.AddSpriteToAssets(__instance, "biomeIconSnowThings_Taiga");
			}
        }
	}
}
