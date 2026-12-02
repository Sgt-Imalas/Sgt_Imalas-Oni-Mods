using System.Collections.Generic;
using UnityEngine;
using static Descriptor;

namespace ForceFieldWallTile.Content.Scripts
{
    class FridgeSaverDescriptor : KMonoBehaviour, IGameObjectEffectDescriptor
	{
		[SerializeField]
		public ConduitType Conduit = ConduitType.None;

		[SerializeField]
		public float CachedSteadyWattage = -1;
		[SerializeField]
		public float CachedMaxWattage = -1;

		public string FormatDescriptor(string text, float wattage, float maxWattage = -1)
		{
			text = text.Replace("{UsedPower}", GameUtil.GetFormattedWattage(wattage));
			if(maxWattage > 0)
			{
				text = text.Replace("{MaxPower}", GameUtil.GetFormattedWattage(maxWattage));
			}
			return text;
		}
		public void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
		{
			descriptors.Add(new(FormatDescriptor(global::STRINGS.BUILDING.STATUSITEMS.FRIDGESTEADY.NAME, CachedSteadyWattage), string.Empty,DescriptorType.Requirement));
		}
	}
}
