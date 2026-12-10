using KSerialization;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace BathTub
{
	[SerializationConfig(MemberSerialization.OptIn)]
	internal class BathTubOil : StateMachineComponent<BathTubOil.StatesInstance>, IGameObjectEffectDescriptor
	{
		//public string specificEffect;
		//public string trackingEffect;
		public int basePriority;
		public CellOffset[] choreOffsets = new CellOffset[]
		{
			new CellOffset(-1, 0),
			new CellOffset(1, 0),
			new CellOffset(0, 0),
		};
		private BathtubBionicWorkable[] workables;
		private Chore[] chores;
		public HashSet<int> occupants = new HashSet<int>();
		public float BathTubCapacity = 100f;
		public float BathTubWaterThreshold = 60f;


		[MyCmpGet]
		public Storage oilStorage;

		public float PercentFull => 100f * this.oilStorage.GetMassAvailable(GameTags.LubricatingOil) / this.BathTubCapacity;
		static StatusItem OilTubFilling;

		public static void RegisterStatusItems()
		{
			OilTubFilling = new StatusItem(
					  "BT_OILTUBFILLING",
					  "BUILDING",
					  "",
					  StatusItem.IconType.Info,
					  NotificationType.Neutral,
					  false,
					  OverlayModes.None.ID,
					  false
					  );

			OilTubFilling.resolveStringCallback = delegate (string str, object data)
			{
				BathTubOil hotTub = (BathTubOil)data;
				str = str.Replace("{fullness}", GameUtil.GetFormattedPercent(hotTub.PercentFull));
				return str;
			};
		}

		public override void OnSpawn()
		{
			base.OnSpawn();
			this.workables = new BathtubBionicWorkable[this.choreOffsets.Length];
			this.chores = new Chore[this.choreOffsets.Length];
			for (int index = 0; index < this.workables.Length; ++index)
			{
				GameObject locator = ChoreHelpers.CreateLocator("BathTubBionicWorkable", Grid.CellToPosCBC(Grid.OffsetCell(Grid.PosToCell(this), this.choreOffsets[index]), Grid.SceneLayer.Move));
				KSelectable kselectable = locator.AddOrGet<KSelectable>();
				kselectable.SetName(this.GetProperName());
				kselectable.IsSelectable = false;
				BathtubBionicWorkable BathTubWorkable = locator.AddOrGet<BathtubBionicWorkable>();
				BathTubWorkable.bathTub = this;

				int player_index = index;
				BathTubWorkable.OnWorkableEventCB = BathTubWorkable.OnWorkableEventCB + ((workable, ev) => this.OnWorkableEvent(player_index, ev));
				this.workables[index] = BathTubWorkable;
				this.workables[index].bathTub = this;
			}
			this.smi.StartSM();
		}


		public override void OnCleanUp()
		{
			this.UpdateChores(false);
			for (int index = 0; index < this.workables.Length; ++index)
			{
				if ((bool)this.workables[index])
				{
					Util.KDestroyGameObject(this.workables[index]);
					this.workables[index] = null;
				}
			}
			base.OnCleanUp();
		}

		private Chore CreateChore(int i)
		{
			Workable workable = this.workables[i];
			Workable target = workable;
			Action<Chore> on_end = new Action<Chore>(this.OnSocialChoreEnd);
			WorkChore<BathtubBionicWorkable> chore = new WorkChore<BathtubBionicWorkable>(Db.Get().ChoreTypes.OilChange, target, on_end: on_end, priority_class: PriorityScreen.PriorityClass.personalNeeds);
			return chore;
		}

		private void OnSocialChoreEnd(Chore chore)
		{
			if (!this.gameObject.HasTag(GameTags.Operational))
				return;
			this.UpdateChores();
		}

		public void UpdateChores(bool update = true)
		{
			for (int i = 0; i < this.choreOffsets.Length; ++i)
			{
				Chore chore = this.chores[i];
				if (update)
				{
					if (chore == null || chore.isComplete)
						this.chores[i] = this.CreateChore(i);
				}
				else if (chore != null)
				{
					chore.Cancel("locator invalidated");
					this.chores[i] = null;
				}
			}
		}

		public void OnWorkableEvent(int player, Workable.WorkableEvent ev)
		{
			if (ev == Workable.WorkableEvent.WorkStarted)
				this.occupants.Add(player);
			else
				this.occupants.Remove(player);
			this.smi.sm.userCount.Set(this.occupants.Count, this.smi);
		}
		public void CollectDescriptors(GameObject go, List<Descriptor> descriptors)
		{
			string elementName = global::STRINGS.MISC.TAGS.LUBRICATINGOIL;
			descriptors.Add(new Descriptor(global::STRINGS.BUILDINGS.PREFABS.HOTTUB.WATER_REQUIREMENT.Replace("{element}", elementName).Replace("{amount}", GameUtil.GetFormattedMass(this.BathTubCapacity)), global::STRINGS.BUILDINGS.PREFABS.HOTTUB.WATER_REQUIREMENT_TOOLTIP.Replace("{element}", elementName).Replace("{amount}", GameUtil.GetFormattedMass(this.BathTubCapacity)), Descriptor.DescriptorType.Requirement));

		}

		public class States : GameStateMachine<States, StatesInstance, BathTubOil>
		{
			public IntParameter userCount;
			public State unoperational;
			public OffStates off;
			public ReadyStates ready;

			public override void InitializeStates(out BaseState default_state)
			{
				default_state = ready;
				this.unoperational
					.TagTransition(GameTags.Operational, off)
					.PlayAnim("off");
				this.off
					.TagTransition(GameTags.Operational, this.unoperational, true)
					.DefaultState(off.filling);
				this.off.filling.DefaultState(this.off.filling.normal)
					.Transition(ready, smi => (double)smi.master.oilStorage.GetMassAvailable(GameTags.LubricatingOil) >= smi.master.BathTubWaterThreshold)
					.PlayAnim("off")
					.Enter(smi => smi.GetComponent<ConduitConsumer>().SetOnState(true))
					.Exit(smi => smi.GetComponent<ConduitConsumer>().SetOnState(true))
					.ToggleMainStatusItem(OilTubFilling, (smi => smi.master))
					;
				this.ready
					.DefaultState(this.ready.idle)
					.Enter("CreateChore", smi => smi.master.UpdateChores())
					.Exit("CancelChore", smi => smi.master.UpdateChores(false))
					.TagTransition(GameTags.Operational, this.unoperational, true)
					.Transition(off.filling, smi => smi.master.oilStorage.GetMassAvailable(GameTags.LubricatingOil) < smi.master.BathTubWaterThreshold)
					.ToggleMainStatusItem(Db.Get().BuildingStatusItems.Normal);
				this.ready.idle.PlayAnim("on")
					.ParamTransition(userCount, this.ready.on.pre, (smi, p) => p > 0);
				this.ready.on
					.Enter(smi => smi.SetActive(true))
					.Exit(smi => smi.SetActive(false));
				this.ready.on.pre
					.PlayAnim("working_pre")
					.OnAnimQueueComplete(this.ready.on.relaxing);
				this.ready.on.relaxing
					.PlayAnim("working_loop", KAnim.PlayMode.Loop)
					.ParamTransition(userCount, this.ready.on.post, (smi, p) => p == 0)
					.ParamTransition(userCount, this.ready.on.relaxing_together, (smi, p) => p > 1);
				this.ready.on.relaxing_together
					.PlayAnim("working_loop", KAnim.PlayMode.Loop)
					.ParamTransition(userCount, this.ready.on.post, (smi, p) => p == 0)
					.ParamTransition(userCount, this.ready.on.relaxing, (smi, p) => p == 1);
				this.ready.on.post.PlayAnim("working_pst")
					.OnAnimQueueComplete(this.ready.idle);
			}

			private string GetRelaxingAnim(StatesInstance smi)
			{
				bool flag1 = smi.master.occupants.Contains(0);
				bool flag2 = smi.master.occupants.Contains(1);
				if (flag1 && !flag2)
					return "working_loop_one_p";
				return flag2 && !flag1 ? "working_loop_two_p" : "working_loop_coop_p";
			}

			public class OffStates :
			  State
			{
				public State draining;
				public FillingStates filling;
			}

			public class OnStates :
			  State
			{
				public State pre;
				public State relaxing;
				public State relaxing_together;
				public State post;
			}

			public class ReadyStates :
			  State
			{
				public State idle;
				public OnStates on;
			}

			public class FillingStates :
			  State
			{
				public State normal;
			}
		}

		public class StatesInstance :
		  GameStateMachine<States, StatesInstance, BathTubOil, object>.GameInstance
		{
			private Operational operational;

			public StatesInstance(BathTubOil smi)
			  : base(smi)
			{
				this.operational = this.master.GetComponent<Operational>();
			}

			public void SetActive(bool active) => this.operational.SetActive(this.operational.IsOperational & active);


		}
	}

}
