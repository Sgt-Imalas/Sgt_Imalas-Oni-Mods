using Steamworks;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UtilLibs;

namespace ShiftClock.Content.Scripts
{
	internal class ScheduleClockController : KMonoBehaviour
	{
		public static ScheduleClockController Instance;
		public MinionPortraitHelper CrewPortraitDisplay;

		[MyCmpAdd] SegmentedDonut donut;
		readonly List<SegmentedDonut.Segment[]> SegmentsByCycle = [];
		const float segmentPercentage = 100f / 24f;
		Dictionary<string, Color> _cachedColors;
		int _dayChangedHandle = -1;
		Schedule _lastSchedule = null;
		GameObject _lastMinion = null;

		public override void OnSpawn()
		{
			base.OnSpawn();
			Instance = this;
			CacheColors();
			///handed off to selectionsaver
			//SelectSchedule(ScheduleClockSelectionSaver.Instance.SelectedScheduleIdx);
			_dayChangedHandle = GameClock.Instance.Subscribe((int)GameHashes.NewDay, OnNewDay);
		}
		public override void OnCleanUp()
		{
			if (!GameClock.Instance.IsNullOrDestroyed())
				GameClock.Instance.Unsubscribe(_dayChangedHandle);
			base.OnCleanUp();
		}
		void CacheColors()
		{
			var groups = Db.Get().ScheduleGroups;
			_cachedColors = [];
			foreach (var group in groups.resources)
			{
				_cachedColors[group.Id] = group.uiColor;
			}
		}

		void OnNewDay(object _)
		{
			//needs 2 be 1 tick delayed bc the idx does not shift over until next tick
			StartCoroutine(RefreshAfterTick());
		}
		IEnumerator RefreshAfterTick()
		{
			yield return null;
			SelectDay();
		}
		public void SelectSchedule(Schedule newSchedule)
		{
			if (newSchedule != _lastSchedule)
			{
				if (_lastSchedule != null)
					_lastSchedule.onChanged -= RefreshDisplay;
				_lastSchedule = newSchedule;
				newSchedule.onChanged += RefreshDisplay;
			}
			RefreshDisplay(newSchedule);
		}
		//void SelectSchedule(int index)
		//{
		//	var scheduleList = ScheduleManager.Instance?.schedules;

		//	if (scheduleList == null || scheduleList.Count == 0)
		//		return;

		//	if (index < 0 || index >= scheduleList.Count)
		//		index = 0;

		//	var scheduleTarget = scheduleList[index];

		//	if (scheduleTarget == null)
		//		return;
		//	SelectSchedule(scheduleTarget);
		//}

		void RefreshDisplay(Schedule scheduleTarget)
		{
			BuildSegmentsFor(scheduleTarget);
			SelectDay();
		}
		void SelectDay()
		{
			if (_lastSchedule == null)
			{
				return;
			}
			int idx = _lastSchedule.ProgressTimetableIdx;
			if (idx < 0 || idx >= SegmentsByCycle.Count)
				idx = 0;
			donut.SetSegments(SegmentsByCycle[idx]);
		}

		void BuildSegmentsFor(Schedule schedule)
		{
			if (schedule == null)
				return;

			SegmentsByCycle.Clear();
			var blocks = schedule.blocks;

			for (int cycle = 0; cycle < blocks.Count / 24; cycle++)
			{
				SegmentedDonut.Segment[] segments = new SegmentedDonut.Segment[24];
				for (int i = 0; i < 24; i++)
				{
					ScheduleBlock block = blocks[cycle * 24 + i];

					if (!_cachedColors.TryGetValue(block.GroupId, out Color tint))
					{
						tint = Color.grey;
						SgtLogger.warning("no color found for schedule block " + block.GroupId);
					}
					segments[i] = new SegmentedDonut.Segment(segmentPercentage, tint);
				}
				SegmentsByCycle.Add(segments);
			}
		}

		internal void SetSelectedMinion(GameObject targetMinion)
		{
			if (targetMinion != null && targetMinion.TryGetComponent<MinionIdentity>(out var identity))
			{
				CrewPortraitDisplay?.gameObject.SetActive(true);
				var accessories = GetAccessoryIDs(identity);
				CrewPortraitDisplay?.ApplyMinionAccessories(accessories);
			}
			else
			{
				CrewPortraitDisplay?.gameObject.SetActive(false);
			}
		}
		private List<KeyValuePair<string, string>> GetAccessoryIDs(MinionIdentity identity = null, StoredMinionIdentity identityStored = null)
		{

			List<KeyValuePair<string, string>> accessories = new List<KeyValuePair<string, string>>();
			List<ResourceRef<Accessory>> accessoriesOrigin = new();

			if (identityStored != null)
			{
				accessoriesOrigin = identityStored.accessories;
			}
			else if (identity != null && identity.TryGetComponent<Accessorizer>(out var accessorizer))
			{
				accessoriesOrigin = accessorizer.accessories;
			}

			foreach (var accessory in accessoriesOrigin)
			{
				if (accessory.Get() != null)
				{
					accessories.Add(new KeyValuePair<string, string>(accessory.Get().slot.Id, accessory.Get().Id));
				}
			}
			return accessories;
		}
	}
}
