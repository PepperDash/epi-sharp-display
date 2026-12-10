using Newtonsoft.Json;

namespace PepperDash.Plugins.SharpDisplay
{
	public class SharpDisplayPropertiesConfig
	{

        // todo: next version make the padding settings more concise 
		/// <summary>
		/// Character used to pad the command, defaults to space " " (\x20) if not defined
		/// </summary>
		[JsonProperty("zeroPadCommands")]
        public bool ZeroPadCommands { get; set; }

        /// <summary>
        /// Removes padding from command when true = POWR1, when false or not defined POWER0001 or POWR   1 depending on zeroPaddingCommands setting
        /// </summary>
        [JsonProperty("noPadding")]
        public bool NoPadding { get; set; }

		/// <summary>
		/// Device volume upper limit, 100
		/// </summary>
        [JsonProperty("volumeUpperLimit")]
        public int volumeUpperLimit { get; set; }

		/// <summary>
		/// Device volume lower limit
		/// </summary>
        [JsonProperty("volumeLowerLimit")]
        public int VolumeLowerLimit { get; set; }

		/// <summary>
		/// Poll interval in miliseconds, defaults 30,000ms (30-seconds)
		/// </summary>
        [JsonProperty("pollIntervalMs")]
        public long PollIntervalMs { get; set; }

		/// <summary>
		/// Device cooling time, defaults to 15,000ms (15-seconds)
		/// </summary>
        [JsonProperty("coolingTimeMs")]
        public uint CoolingTimeMs { get; set; }

		/// <summary>
		/// Device warming time, defaults to 15,000ms (15-seconds)
		/// </summary>
        [JsonProperty("warmingTimeMs")]
        public uint WarmingTimeMs { get; set; }

		/// <summary>
		/// Enbales whether volume and mute are polled
		/// </summary>
		[JsonProperty("pollVolume")]
		public bool PollVolume { get; set; }

        /// <summary>
        /// Set Left(true) or Right(false) justification for command parameters
        /// </summary>
        [JsonProperty("isLeftJustified")]
        public bool IsLeftJustified { get; set; }

        /// <summary>
        /// Picture (video) mute. The command differs between Sharp models, so video mute is
        /// disabled unless this is set. See <see cref="SharpVideoMuteConfig"/>.
        /// </summary>
        [JsonProperty("videoMute")]
        public SharpVideoMuteConfig VideoMute { get; set; }
	}

	/// <summary>
	/// Video mute command for the display model in use, sent like the other commands
	/// (4-character command plus parameter, padded per zeroPadCommands / noPadding / isLeftJustified).
	/// </summary>
	public class SharpVideoMuteConfig
	{
		/// <summary>
		/// 4-character command that blanks the picture on this model. Required to enable video mute.
		/// </summary>
		[JsonProperty("command")]
		public string Command { get; set; }

		/// <summary>
		/// Parameter that turns video mute on, defaults to "1"
		/// </summary>
		[JsonProperty("onValue")]
		public string OnValue { get; set; }

		/// <summary>
		/// Parameter that turns video mute off, defaults to "0"
		/// </summary>
		[JsonProperty("offValue")]
		public string OffValue { get; set; }

		/// <summary>
		/// Poll video mute with the regular poll (only if the model answers "command????"), defaults to false
		/// </summary>
		[JsonProperty("poll")]
		public bool Poll { get; set; }
	}
}