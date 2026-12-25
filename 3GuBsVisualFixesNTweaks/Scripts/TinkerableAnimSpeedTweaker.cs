using KSerialization;
using System;
using System.Collections.Generic;
using System.Text;
using static STRINGS.UI.SPACEDESTINATIONS.CLUSTERMAPMETEORSHOWERS;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class TinkerableAnimSpeedTweaker : KMonoBehaviour
	{
		[MyCmpReq] Tinkerable tinkerable;
		[MyCmpReq] KBatchedAnimController kbac;
		[Serialize] bool wasSpeedy = false;
		public override void OnSpawn()
		{
			base.OnSpawn();
			this.Sub(GameHashes.EffectAdded, OnEffectChanged);
			this.Sub(GameHashes.EffectRemoved, OnEffectChanged);

			wasSpeedy = tinkerable.HasEffect();
			RefreshKbac(true);
		}

		void OnEffectChanged(object _)
		{
			bool speedy = tinkerable.HasEffect();
			if (speedy == wasSpeedy)
				return;
			wasSpeedy = speedy;
			RefreshKbac();
		}

		void RefreshKbac(bool force = false)
		{
			kbac.PlaySpeedMultiplier = wasSpeedy ? 1.5f : 1;
			kbac.Play(kbac.curAnim.name, kbac.mode);
		}

		public override void OnCleanUp()
		{
			this.UnsubAll();
			base.OnCleanUp();
		}
	}
}
