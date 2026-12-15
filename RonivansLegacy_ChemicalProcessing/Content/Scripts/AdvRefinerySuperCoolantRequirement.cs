using RonivansLegacy_ChemicalProcessing.Content.ModDb;
using RonivansLegacy_ChemicalProcessing.Content.Scripts.CustomComplexFabricators;
using System.Collections.Generic;
using UnityEngine;
using static Descriptor;

namespace RonivansLegacy_ChemicalProcessing.Content.Scripts
{
	internal class AdvRefinerySuperCoolantRequirement : KMonoBehaviour, IModifiesEfficiencyMultiplier, IGameObjectEffectDescriptor
	{
		[MyCmpReq]
		ComplexFabricatorWorkable workable;
		[MyCmpReq]
		LiquidCooledRefinery fabricator;
		[MyCmpReq]
		KSelectable selectable;

		const float RefinerySlowDown = 1f / 2f;
		Tag SUPERCOOLANT;
		bool SuperCoolantInRefinery;

		public bool Multiplicative => true;

		public override void OnSpawn()
		{
			base.OnSpawn();
			SUPERCOOLANT = SimHashes.SuperCoolant.CreateTag();
			this.Sub(GameHashes.FabricatorOrderCompleted, OnRecipeCompletedAction);
			this.Sub(ModAssets.FabricatorOrderCanceled, OnRecipeCompletedAction);
			this.Sub(GameHashes.FabricatorOrderStarted, OnRecipeStartedAction);
		}
		public override void OnCleanUp()
		{
			this.UnsubAll();
			base.OnCleanUp();
		}

		bool IsCurrentlySuperCooled()
		{
			foreach (var ingredient in fabricator.buildStorage.items)
				if (ingredient.HasTag(SUPERCOOLANT) || ingredient.TryGetComponent<PrimaryElement>(out var ele) && ele.Element.IsLiquid && ele.Element.specificHeatCapacity >= 8f) //allow any coolants with similar or better performance, like i.e. Hypercoolant from that one mod 
					return true;
			return false;
		}
		void ToggleStatusItem(bool on)
		{
			this.selectable.ToggleStatusItem(StatusItemsDatabase.AdvRefinery_NoSupercoolant, on);
		}
		public void OnRecipeStartedAction(object data)
		{
			SuperCoolantInRefinery = IsCurrentlySuperCooled();
			ToggleStatusItem(!SuperCoolantInRefinery);
		}

		public void OnRecipeCompletedAction(object data)
		{
			ToggleStatusItem(false);
		}

		public float ApplyEfficiencyModifierChanges(float modifier)
		{
			if (SuperCoolantInRefinery)
				return modifier;
			return modifier * RefinerySlowDown;
		}

		public string FormatDescriptor(string text, float wattage, float maxWattage = -1)
		{
			text = text.Replace("{UsedPower}", GameUtil.GetFormattedWattage(wattage));
			if (maxWattage > 0)
			{
				text = text.Replace("{MaxPower}", GameUtil.GetFormattedWattage(maxWattage));
			}
			return text;
		}
		public void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
		{
			var supercoolant = ElementLoader.FindElementByHash(SimHashes.SuperCoolant);
			descriptors.Add(new(
				string.Format(STRINGS.BUILDING.EFFECTS.PREFERRED_COOLANT.NAME, supercoolant.name),
				string.Format(STRINGS.BUILDING.EFFECTS.PREFERRED_COOLANT.TOOLTIP, supercoolant.name),
				DescriptorType.Requirement));
		}
	}
}
