using Klei.AI;
using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class FetchdroneChargeMeter : KMonoBehaviour//, ISim200ms
	{
		[MyCmpReq]
		KBatchedAnimController kbac;

		MeterController BatteryMeter;
		AmountInstance batteryState;
		bool init = false;

		public override void OnSpawn()
		{
			base.OnSpawn();

			var batteryMonitor = this.GetSMI<RobotElectroBankMonitor.Instance>();
			if(batteryMonitor == null)
			{
				SgtLogger.error("No RobotElectroBankMonitor found on fetch drone " + transform.name);
				return;
			}
			batteryState = batteryMonitor.bankAmount;

			BatteryMeter = new MeterController(kbac, "meter_target", "meter", Meter.Offset.Infront, Grid.SceneLayer.NoLayer, new string[1]
			{
				"meter_target"
			});
			init = true;
		}

		public void Sim200ms(float dt)
		{
			if (!init)
				return;

			BatteryMeter?.SetPositionPercent(batteryState.value / Electrobank.capacity);
		}
	}
}
