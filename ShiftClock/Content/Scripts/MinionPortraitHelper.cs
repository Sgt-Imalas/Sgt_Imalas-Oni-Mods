using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace ShiftClock.Content.Scripts
{
	public class MinionPortraitHelper : MonoBehaviour
	{
		private static GameObject crewPortraitPrefab;
		public static GameObject GetCrewPortraitPrefab()
		{
			///grabbin crew face from retiredcolony info screen
			if (crewPortraitPrefab == null)
			{
				var source = ScreenPrefabs.Instance.RetiredColonyInfoScreen;

				var clone = Util.KInstantiateUI(source.duplicantPrefab);
				if (clone != null)
				{
					crewPortraitPrefab = Util.KInstantiateUI(clone);//.transform.Find("PortraitImage").gameObject);
					var tr = crewPortraitPrefab.transform;
					tr.Find("Labels").gameObject.SetActive(false);
					tr.Find("BG").gameObject.SetActive(false);
					UIUtils.FindAndRemove<KButton>(crewPortraitPrefab.transform, "");

					crewPortraitPrefab.AddOrGet<MinionPortraitHelper>();

					Destroy(clone);
				}
				// ERROR!
				else
					SgtLogger.error("Error creating crewPortraitPrefab!");

			}
			return crewPortraitPrefab;
		}

		SymbolOverrideController soc;
		KBatchedAnimController kbac;

		public void ApplyMinionAccessories(List<KeyValuePair<string, string>> accessories)
		{
			if (soc == null)
				soc = gameObject.GetComponentInChildren<SymbolOverrideController>();

			if (kbac == null)
			{
				kbac = gameObject.GetComponentInChildren<KBatchedAnimController>();
				kbac.animScale = 0.1f;
			}


			KanimUtils.ApplyNewAccessories(kbac, soc, accessories);
			StartCoroutine(ActivatePortraitsWhenReady());
		}
		private IEnumerator ActivatePortraitsWhenReady()
		{
			yield return 0;
			kbac.transform.localScale = Vector3.one;
		}
	}
}
