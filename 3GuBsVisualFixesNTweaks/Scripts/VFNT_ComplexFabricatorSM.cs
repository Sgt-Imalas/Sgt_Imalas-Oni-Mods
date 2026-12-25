using System;
using System.Collections.Generic;
using System.Text;
using UtilLibs;

namespace _3GuBsVisualFixesNTweaks.Scripts
{
	internal class VFNT_ComplexFabricatorSM : StateMachineComponent<VFNT_ComplexFabricatorSM.StatesInstance>
	{
		[MyCmpGet]
		private ComplexFabricator fabricator;
		[MyCmpGet]
		private ComplexFabricatorWorkable workable;
		[MyCmpGet]
		KBatchedAnimController kbac;
		public StatusItem idleQueue_StatusItem;
		public StatusItem waitingForMaterial_StatusItem;
		public StatusItem waitingForWorker_StatusItem;
		public string idleAnimationName = "off";

		bool lockedAnims = false;

		public override void OnSpawn()
		{
			idleQueue_StatusItem = Db.Get().BuildingStatusItems.FabricatorIdle;
			waitingForMaterial_StatusItem = Db.Get().BuildingStatusItems.FabricatorEmpty;
			waitingForWorker_StatusItem = Db.Get().BuildingStatusItems.PendingWork;
			base.OnSpawn();
			this.smi.StartSM();

			this.Sub(GameHashes.WorkableStartWork, OnStartWork);
			this.Sub(GameHashes.WorkableStopWork, OnStopWork);
			this.Sub(GameHashes.WorkableCompleteWork, OnCompleteWork);
		}
		void OnStartWork(object data)
		{
			if (data is not Workable w || w != this.workable)
				return;

			SgtLogger.l("OnStartWork, refinery in state: " + smi.GetCurrentState().name);
			lockedAnims = false;
		}
		void OnStopWork(object data)
		{
			if (data is not Workable w || w != this.workable)
				return;
			SgtLogger.l("OnStopWork, refinery in state: " + smi.GetCurrentState().name);
			//if(!smi.IsInsideState(smi.sm.operating.working_pst))
			//	smi.GoTo(smi.sm.operating.working_pst);
		}
		void OnCompleteWork(object data)
		{
			if (data is not Workable w || w != this.workable)
				return;
			SgtLogger.l("OnCompleteWork, refinery in state: " + smi.GetCurrentState().name);
		}

		public override void OnCleanUp()
		{
			this.UnsubAll();
			base.OnCleanUp();
		}

		public class StatesInstance(VFNT_ComplexFabricatorSM master) : GameStateMachine<States, StatesInstance, VFNT_ComplexFabricatorSM, object>.GameInstance(master)
		{
		}

		public class States :
		  GameStateMachine<States, StatesInstance, VFNT_ComplexFabricatorSM>
		{
			public IdleStates off;
			public IdleStates idle;
			public OperatingStates operating;

			public override void InitializeStates(out BaseState default_state)
			{
				default_state = (BaseState)this.off;
				this.off.PlayAnim("off").EventTransition(GameHashes.OperationalChanged, this.idle, (smi => smi.GetComponent<Operational>().IsOperational));
				this.idle.DefaultState(this.idle.idleQueue)
					.PlayAnim(new Func<StatesInstance, string>(GetIdleAnimName))
					.EventTransition(GameHashes.OperationalChanged, this.off, (smi => !smi.GetComponent<Operational>().IsOperational))
					.EventTransition(GameHashes.ActiveChanged, this.operating, (smi => smi.GetComponent<Operational>().IsActive));
				this.idle.idleQueue
					.ToggleStatusItem((smi => smi.master.idleQueue_StatusItem))
					.EventTransition(GameHashes.FabricatorOrdersUpdated, this.idle.waitingForMaterial, (smi => smi.master.fabricator.HasAnyOrder));
				this.idle.waitingForMaterial
					.ToggleStatusItem((smi => smi.master.waitingForMaterial_StatusItem))
					.EventTransition(GameHashes.FabricatorOrdersUpdated, this.idle.idleQueue, (smi => !smi.master.fabricator.HasAnyOrder))
					.EventTransition(GameHashes.FabricatorOrdersUpdated, this.idle.waitingForWorker, (smi => smi.master.fabricator.WaitingForWorker))
					.EventHandler(GameHashes.FabricatorOrdersUpdated, (this.RefreshHEPStatus))
					.EventHandler(GameHashes.OnParticleStorageChanged, (this.RefreshHEPStatus))
					.Enter((smi => this.RefreshHEPStatus(smi)));
				this.idle.waitingForWorker
					.ToggleStatusItem((smi => smi.master.waitingForWorker_StatusItem))
					.EventTransition(GameHashes.FabricatorOrdersUpdated, this.idle.idleQueue, (smi => !smi.master.fabricator.WaitingForWorker))
					.EnterTransition(this.operating, (smi => !smi.master.fabricator.duplicantOperated))
					.EventHandler(GameHashes.FabricatorOrdersUpdated, (this.RefreshHEPStatus))
					.EventHandler(GameHashes.OnParticleStorageChanged, (this.RefreshHEPStatus))
					.Enter((smi => this.RefreshHEPStatus(smi)));
				this.operating.DefaultState(this.operating.working_pre)
					.ToggleStatusItem((smi => smi.master.fabricator.workingStatusItem), (smi => smi.GetComponent<ComplexFabricator>()));
				this.operating.working_pre.PlayAnim("working_pre").OnAnimQueueComplete(this.operating.working_loop)
					.EventTransition(GameHashes.OperationalChanged, this.operating.working_pst, (smi => !smi.GetComponent<Operational>().IsOperational))
					.EventTransition(GameHashes.ActiveChanged, this.operating.working_pst, (smi => !smi.GetComponent<Operational>().IsActive));
				this.operating.working_loop.PlayAnim("working_loop", KAnim.PlayMode.Loop)
					.EventTransition(GameHashes.OperationalChanged, this.operating.working_pst, (smi => !smi.GetComponent<Operational>().IsOperational))
					.EventTransition(GameHashes.ActiveChanged, this.operating.working_pst, (smi => !smi.GetComponent<Operational>().IsActive));
				this.operating.working_pst
					.EnterTransition(idle, smi => smi.master.workable != null)
					.PlayAnim("working_pst")
					.WorkableCompleteTransition((smi => smi.master.fabricator.Workable), this.operating.working_pst_complete)
					.OnAnimQueueComplete(this.idle);
				this.operating.working_pst_complete
					.PlayAnim("working_pst_complete")
					.OnAnimQueueComplete(this.idle);


				operating.working_loop.Enter((smi) => ModAssets.RefreshOutputTracker(smi.gameObject));
				operating.working_pre.Enter((smi) => ModAssets.RefreshOutputTracker(smi.gameObject));
			}

			public void PlayAnimConditionally(StatesInstance smi, string animName)
			{

			}



			public void RefreshHEPStatus(StatesInstance smi)
			{
				if (smi.master.GetComponent<HighEnergyParticleStorage>() != (UnityEngine.Object)null && smi.master.fabricator.NeedsMoreHEPForQueuedRecipe())
					smi.master.GetComponent<KSelectable>().AddStatusItem(Db.Get().BuildingStatusItems.FabricatorLacksHEP, smi.master.fabricator);
				else
					smi.master.GetComponent<KSelectable>().RemoveStatusItem(Db.Get().BuildingStatusItems.FabricatorLacksHEP);
			}

			public static string GetIdleAnimName(StatesInstance smi)
			{
				return smi.master.idleAnimationName;
			}

			public class IdleStates : State
			{
				public State idleQueue;
				public State waitingForMaterial;
				public State waitingForWorker;
			}

			public class OperatingStates :
			  State
			{
				public State working_pre;
				public State working_loop;
				public State working_pst;
				public State working_pst_complete;
			}
		}
	}

}
