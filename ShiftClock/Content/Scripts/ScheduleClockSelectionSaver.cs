using KSerialization;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace ShiftClock.Content.Scripts
{
	internal class ScheduleClockSelectionSaver : KMonoBehaviour
	{
		[Serialize] int _selectedScheduleIdx = 0;

		public static ScheduleClockSelectionSaver Instance { get; private set; }
		private Schedule _selected = null;
		int _selectonSubscribeHandle = -1;
		GameObject _lastSelected;

		public int SelectedScheduleIdx
		{
			get { return _selectedScheduleIdx; }
			set { _selectedScheduleIdx = value; }
		}

		public override void OnSpawn()
		{
			base.OnSpawn();
			Instance = this;
			ConnectSchedule();
			ScheduleManager.Instance.onSchedulesChanged += RefreshSelection;
			_selectonSubscribeHandle = Game.Instance.Subscribe((int)GameHashes.SelectObject, OnSelectionChanged);
		}

		void OnSelectionChanged(object data)
		{
			if(!Config.Instance.ShowSelected)
				return;


			if (data is GameObject go && go != _lastSelected && go.TryGetComponent<Schedulable>(out var schedulable) && schedulable.GetSchedule() != null)
			{
				_lastSelected = go;
				var targetSchedule = schedulable.GetSchedule();
				SetDisplayedSchedule(targetSchedule, go);
			}
			else if(_lastSelected != null)
			{
				_lastSelected = null;
				ConnectSchedule();
			}
		}

		void ConnectSchedule()
		{
			var availableSchedules = ScheduleManager.Instance.schedules;
			RefreshSelection(availableSchedules);
		}
		public void SetSelection(int idx)
		{
			_selected = null;
			SelectedScheduleIdx = idx;
			ConnectSchedule();
		}

		public override void OnCleanUp()
		{
			if(Game.Instance != null)
				Game.Instance.Unsubscribe(_selectonSubscribeHandle);

			if (!ScheduleManager.Instance.IsNullOrDestroyed())
				ScheduleManager.Instance.onSchedulesChanged -= RefreshSelection;
			base.OnCleanUp();
		}
		void RefreshSelection(List<Schedule> schedules)
		{
			if (schedules == null || schedules.Count == 0)
				return;

			if(_selected != null && !schedules.Contains(_selected))
			{
				_selected = null;
				SelectedScheduleIdx = 0;
			}
			if (SelectedScheduleIdx >= schedules.Count || SelectedScheduleIdx < 0)
			{
				_selected = null;
				SelectedScheduleIdx = 0;
			}
			_selected = schedules[SelectedScheduleIdx];
			SetDisplayedSchedule(_selected);
		}
		void SetDisplayedSchedule(Schedule schedule, GameObject targetMinion = null)
		{
			if(schedule == null)
				return;	

			if (ScheduleClockController.Instance != null)
			{
				ScheduleClockController.Instance.SelectSchedule(schedule);
				ScheduleClockController.Instance.SetSelectedMinion(targetMinion);
			}
		}

	}
}
