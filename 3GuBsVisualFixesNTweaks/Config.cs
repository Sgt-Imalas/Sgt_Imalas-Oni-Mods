using Newtonsoft.Json;
using PeterHan.PLib.Options;
using System;

namespace _3GuBsVisualFixesNTweaks
{
	[Serializable]
	[RestartRequired]
	[ConfigFile(SharedConfigLocation: true)]
	public class Config : SingletonOptions<Config>
	{
		public enum TileBitChange
		{
			[Option("STRINGS.VFNT_MODCONFIG.HIDDENTILEBITS.TILEBITCHANGE.NONE")]
			None,
			[Option("STRINGS.VFNT_MODCONFIG.HIDDENTILEBITS.TILEBITCHANGE.BITSONLY")]
			BitsOnly,
			[Option("STRINGS.VFNT_MODCONFIG.HIDDENTILEBITS.TILEBITCHANGE.BITSANDTOPS")]
			BitsAndTops,
			[Option("STRINGS.VFNT_MODCONFIG.HIDDENTILEBITS.TILEBITCHANGE.EVERYTHING")]
			Everything
		}

		[Option("STRINGS.VFNT_MODCONFIG.ROCKETPLATFORM_FRONT.NAME", "STRINGS.VFNT_MODCONFIG.ROCKETPLATFORM_FRONT.TOOLTIP")]
		[JsonProperty]
		public bool RocketPlatformRenderChange { get; set; } = true;

		[Option("STRINGS.VFNT_MODCONFIG.HIDDENTILEBITS.NAME", "STRINGS.VFNT_MODCONFIG.HIDDENTILEBITS.TOOLTIP")]
		[JsonProperty]
		public TileBitChange HiddenTileBits { get; set; } = TileBitChange.None;


		[Option("STRINGS.VFNT_MODCONFIG.MAGMA_BUBBLES.NAME", "STRINGS.VFNT_MODCONFIG.MAGMA_BUBBLES.TOOLTIP","STRINGS.VFNT_MODCONFIG.CATEGORIES.LIQUID")]
		[JsonProperty]
		public bool BubblyMagma { get; set; } = true;

		[Option("STRINGS.VFNT_MODCONFIG.OLD_MAGMA.NAME", "STRINGS.VFNT_MODCONFIG.OLD_MAGMA.TOOLTIP", "STRINGS.VFNT_MODCONFIG.CATEGORIES.LIQUID")]
		[JsonProperty]
		public bool OldMagma { get; set; } = false;
		[Option("STRINGS.VFNT_MODCONFIG.OLD_METALS.NAME", "STRINGS.VFNT_MODCONFIG.OLD_METALS.TOOLTIP", "STRINGS.VFNT_MODCONFIG.CATEGORIES.LIQUID")]
		[JsonProperty]
		public bool OldLiquidMetals { get; set; } = false;

		[Option("STRINGS.VFNT_MODCONFIG.MORETOOLFX.NAME", "STRINGS.VFNT_MODCONFIG.MORETOOLFX.TOOLTIP")]
		[JsonProperty]
		public bool MoreToolFX { get; set; } = true;

		[Option("STRINGS.VFNT_MODCONFIG.LUMAFLIES.NAME", "STRINGS.VFNT_MODCONFIG.LUMAFLIES.TOOLTIP")]
		[JsonProperty]
		public bool LumaFlies { get; set; } = true;

		[Option("STRINGS.VFNT_MODCONFIG.TILENOCONNECT.NAME", "STRINGS.VFNT_MODCONFIG.TILENOCONNECT.TOOLTIP")]
		[JsonProperty]
		public bool TileNoConnect { get; set; } = true;

		[Option("STRINGS.VFNT_MODCONFIG.SAVEPUMPRAINBOW.NAME", "STRINGS.VFNT_MODCONFIG.SAVEPUMPRAINBOW.TOOLTIP")]
		[JsonProperty]
		public bool SavePumpRainbow { get; set; } = false;
	}
}
