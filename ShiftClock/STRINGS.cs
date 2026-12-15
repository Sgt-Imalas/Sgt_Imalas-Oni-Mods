using STRINGS;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShiftClock
{
	internal class STRINGS
	{
		public class UI
		{
			public class SCHEDULE_CLOCK_INFO
			{
				public static LocString BUTTON_TOOLTIP = "Display this schedule on the asteroid clock.";
			}
		}
		public class SHIFTCLOCK_CONFIG
		{
			public class SHOW_SELECTED_DUPE
			{
				public static LocString TITLE = "Switch to schedule of selected dupes";
				public static LocString TOOLTIP = "When this option is enabled, selecting a dupe will also change the displayed schedule to that of the selected duplicant.\nOn Deselection, it switches back to the schedule selected in the schedule screen.";
			}
		}
	}
}
