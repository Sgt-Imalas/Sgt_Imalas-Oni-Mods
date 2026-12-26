using Klei.AI;
using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class CritterFluxChargeMeter : KMonoBehaviour, ISim200ms
	{
		[MyCmpReq]
		KBatchedAnimController kbac;
		[MyCmpReq]
		SymbolOverrideController soc;

		MeterController BatteryMeter;
		GravitasCreatureManipulator.Instance smi;
		bool init = false;

		public override void OnSpawn()
		{
			base.OnSpawn();

			smi = this.GetSMI<GravitasCreatureManipulator.Instance>();
			if (smi == null)
			{
				SgtLogger.error("No GravitasCreatureManipulator found on CritterFluxChargeMeter " + transform.name);
				return;
			}
			BatteryMeter = new MeterController(kbac, "meter_target_recharge_fg", "meter_recharge", Meter.Offset.Infront, Grid.SceneLayer.NoLayer, new string[1]
			{
				"meter_target_recharge_fg"
			});
			BatteryMeter.meterController.SetBlendValue(KBatchedAnimInstanceData.BlendActiveOptions.LiquidVisibilityLayer, false);
			BatteryMeter.meterController.SetBlendValue(KBatchedAnimInstanceData.BlendActiveOptions.WaterProof, true);
			init = true;
			this.Sub(GameHashes.OnStorageChange, StorageChanged);
			StorageChanged(null);
		}
		public override void OnCleanUp()
		{
			this.UnsubAll();
			base.OnCleanUp();
		}
		void StorageChanged(object _)
		{
			var critter = smi.sm.creatureTarget.Get(smi);

			if (critter == null)
			{
				kbac.SetSymbolVisiblity("critter_tracker_fg", false);
				soc.RemoveSymbolOverride("critter_tracker_fg");
			}
			else if(critter.TryGetComponent<KBatchedAnimController>(out var critterkbac))
			{
				var symbol = critterkbac.AnimFiles[0].GetData().build.GetSymbol("ui");
				if (symbol == null)
					return;
				kbac.SetSymbolVisiblity("critter_tracker_fg", true);
				soc.AddSymbolOverride("critter_tracker_fg", symbol);
			}
		}

		public void Sim200ms(float dt)
		{
			if (!init)
				return;

			float value = 1;
			if (smi.IsInsideState(smi.sm.operational.cooldown))
			{
				value = (1f - smi.sm.cooldownTimer.Get(smi) / smi.def.cooldownDuration);
			}
			BatteryMeter?.SetPositionPercent(value);
		}
	}
}
