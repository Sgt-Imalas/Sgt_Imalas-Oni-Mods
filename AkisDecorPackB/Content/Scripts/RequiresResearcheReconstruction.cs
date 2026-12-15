using System.Collections.Generic;
using UnityEngine;

namespace AkisDecorPackB.Content.Scripts
{
	internal class RequiresResearcheReconstruction : KMonoBehaviour, IGameObjectEffectDescriptor
	{
		public void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
		{
			var desc = new Descriptor();
			desc.SetupDescriptor(STRINGS.UI.BUILDINGEFFECTS.DECORPACKB_REQUIRESSCIENCE, STRINGS.UI.BUILDINGEFFECTS.TOOLTIPS.DECORPACKB_REQUIRESSCIENCE, Descriptor.DescriptorType.Requirement);
			descriptors.Add(desc);
		}
	}
}
