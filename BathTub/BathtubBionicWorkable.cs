using Database;
using Klei;
using Klei.AI;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace BathTub
{
	internal class BathtubBionicWorkable : OilChangerWorkableUse
	{
		public BathTubOil bathTub;
		private bool faceLeft;
		public float _workTime = 35f;

		float MassFilledPerSecond => BionicOilMonitor.OIL_CAPACITY / _workTime;

		private BathtubBionicWorkable()
		{
			this.SetReportType(ReportManager.ReportType.PersonalTime);
		}

		public override void OnPrefabInit()
		{
			base.OnPrefabInit();
			this.synchronizeAnims = false;
			this.showProgressBar = true;
			this.resetProgressOnStop = true;
			this.faceTargetWhenWorking = true;
			this.SetWorkTime(_workTime);
		}
		public override void OnStartWork(WorkerBase worker)
		{
			this.faceLeft = UnityEngine.Random.value > 0.5f;
			if (!worker.TryGetComponent<Effects>(out var effects))
				return;
			Game.Instance.roomProber.GetRoomOfGameObject(this.gameObject)?.roomType.TriggerRoomEffects(this.GetComponent<KPrefabID>(), effects);
			effects.Add("HotTubRelaxing", false);


		}
		public override Workable.AnimInfo GetAnim(WorkerBase worker) => base.GetAnim(worker) with
		{
			smi = new HotTubWorkerStateMachine.StatesInstance(worker)
		};

		public override void OnStopWork(WorkerBase worker) => worker.GetComponent<Effects>().Remove("HotTubRelaxing");

		public override Vector3 GetFacingTarget() => this.transform.GetPosition() + (this.faceLeft ? Vector3.left : Vector3.right);
		public override bool OnWorkTick(WorkerBase worker, float dt)
		{
			BionicOilMonitor.Instance smi = worker.GetSMI<BionicOilMonitor.Instance>();
			Storage oilStorage = bathTub.oilStorage;
			if (smi != null && oilStorage != null)
			{
				float injectableOilMass = BionicOilMonitor.OIL_CAPACITY - smi.CurrentOilMass;
				if (injectableOilMass <= 0f)
				{
					return base.OnWorkTick(worker, dt);
				}
				float oilToInject = Mathf.Min(oilStorage.GetMassAvailable(GameTags.LubricatingOil), injectableOilMass, MassFilledPerSecond * dt);
				float remainingOilAmount = oilToInject;
				float consumedAmount = 0.0f;
				SimHashes lubricant = SimHashes.CrudeOil;
				foreach (SimHashes key in BionicOilMonitor.LUBRICANT_TYPE_EFFECT.Keys)
				{
					float amount_consumed;
					oilStorage.ConsumeAndGetDisease(key.CreateTag(), remainingOilAmount, out amount_consumed, out SimUtil.DiseaseInfo _, out float _);
					if ((double)amount_consumed > (double)consumedAmount)
					{
						lubricant = key;
						consumedAmount = amount_consumed;
					}
					remainingOilAmount -= amount_consumed;
				}
				oilStorage.ConsumeIgnoringDisease(GameTags.LubricatingOil, remainingOilAmount);
				smi.RefillOil(oilToInject);
				BionicOilMonitor.ApplyLubricationEffects(worker.GetComponent<Effects>(), lubricant);
			}
			return base.OnWorkTick(worker, dt);
		}

		public override void OnCompleteWork(WorkerBase worker)
		{
			worker.GetComponent<Effects>().Remove("HotTubRelaxing");
			//Do Nothing, the oil is already injected in OnWorkTick
		}
	}
}
