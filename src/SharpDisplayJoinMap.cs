#if SERIES4
using PepperDash.Essentials.Core;
using PepperDash.Essentials.Core.Bridges;

namespace PepperDash.Plugins.SharpDisplay
{
	/// <summary>
	/// Standard display joins plus video mute. Video mute uses digital joins 21-23 (off / on / toggle),
	/// which DisplayControllerJoinMap leaves free (5-7 are volume) and which match epi-panasonic-display.
	/// </summary>
	public class SharpDisplayJoinMap : DisplayControllerJoinMap
	{
		[JoinName("VideoMuteOff")]
		public JoinDataComplete VideoMuteOff = new JoinDataComplete(
			new JoinData { JoinNumber = 21, JoinSpan = 1 },
			new JoinMetadata
			{
				Description = "Video mute off; high while video mute is off",
				JoinCapabilities = eJoinCapabilities.ToFromSIMPL,
				JoinType = eJoinType.Digital
			});

		[JoinName("VideoMuteOn")]
		public JoinDataComplete VideoMuteOn = new JoinDataComplete(
			new JoinData { JoinNumber = 22, JoinSpan = 1 },
			new JoinMetadata
			{
				Description = "Video mute on; high while video mute is on",
				JoinCapabilities = eJoinCapabilities.ToFromSIMPL,
				JoinType = eJoinType.Digital
			});

		[JoinName("VideoMuteToggle")]
		public JoinDataComplete VideoMuteToggle = new JoinDataComplete(
			new JoinData { JoinNumber = 23, JoinSpan = 1 },
			new JoinMetadata
			{
				Description = "Video mute toggle; high while video mute is on",
				JoinCapabilities = eJoinCapabilities.ToFromSIMPL,
				JoinType = eJoinType.Digital
			});

		public SharpDisplayJoinMap(uint joinStart)
			: base(joinStart, typeof(SharpDisplayJoinMap))
		{
		}
	}
}
#endif
