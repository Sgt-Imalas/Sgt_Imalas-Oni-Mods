using KSerialization;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShiftClock.Content.Scripts
{
	internal class ScheduleClockSelectionSaver : KMonoBehaviour
	{
		[Serialize] int _selectedScheduleIdx = 0;

		public static ScheduleClockSelectionSaver Instance { get; private set; }
		private Schedule _selected = null;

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
			if(ScheduleClockController.Instance != null)
				ScheduleClockController.Instance.SelectSchedule(_selected);
		}

	}
}
