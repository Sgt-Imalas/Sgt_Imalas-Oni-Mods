using Newtonsoft.Json;
using PeterHan.PLib.Options;
using System;

namespace ShiftClock
{
	[Serializable]
	[ConfigFile(SharedConfigLocation: true)]
	public class Config : SingletonOptions<Config>
	{

		[Option(title: "STRINGS.SHIFTCLOCK_CONFIG.SHOW_SELECTED_DUPE.TITLE", tooltip: "STRINGS.SHIFTCLOCK_CONFIG.SHOW_SELECTED_DUPE.TOOLTIP")]
		[JsonProperty]
		public bool ShowSelected { get; set; } = true;
	}
}
