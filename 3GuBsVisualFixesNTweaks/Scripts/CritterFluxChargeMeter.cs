using Klei.AI;
using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class CritterFluxChargeMeter : KMonoBehaviour
	{
		[MyCmpReq]
		KBatchedAnimController kbac;

		MeterController BatteryMeter;
		GravitasCreatureManipulator.Instance smi;
		bool init = false;

		public override void OnSpawn()
		{
			base.OnSpawn();

			smi = this.GetSMI<GravitasCreatureManipulator.Instance>();
			if (smi == null)
			{
				SgtLogger.error("No RobotElectroBankMonitor found on fetch drone " + transform.name);
				return;
			}
			BatteryMeter = new MeterController(kbac, "meter_target_recharge", "meter_recharge", Meter.Offset.Infront, Grid.SceneLayer.NoLayer, new string[1]
			{
				"meter_target"
			});
			BatteryMeter.meterController.SetBlendValue(KBatchedAnimInstanceData.BlendActiveOptions.LiquidVisibilityLayer, false);
			BatteryMeter.meterController.SetBlendValue(KBatchedAnimInstanceData.BlendActiveOptions.WaterProof, true);
			init = true;
			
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
