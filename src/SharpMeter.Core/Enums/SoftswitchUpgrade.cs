using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Softswitch feature upgrade identifiers.
/// </summary>
[Flags]
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires uint for 32-bit bitfield serialization.")]
public enum SoftswitchUpgrade : uint
{
	/// <summary>No upgrades.</summary>
	None = 0,

	/// <summary>Time-of-Use billing.</summary>
	Tou = 1u << 0,

	/// <summary>Second measurement support.</summary>
	SecondMeasures = 1u << 1,

	/// <summary>Basic load profile recording.</summary>
	BasicRecording = 1u << 2,

	/// <summary>Event logging.</summary>
	EventLog = 1u << 3,

	/// <summary>AMI communication support.</summary>
	Ami = 1u << 4,

	/// <summary>Digital Signal Processing.</summary>
	Dsp = 1u << 5,

	/// <summary>Pulse initiator output.</summary>
	PulseInitiatorOutput = 1u << 6,

	/// <summary>Demand calculation.</summary>
	Demand = 1u << 7,

	/// <summary>20-channel recording/self-read.</summary>
	TwentyChannelRecording = 1u << 8,

	/// <summary>Transformer loss compensation.</summary>
	TransformerLossCompensation = 1u << 9,

	/// <summary>Transformer accuracy adjustment.</summary>
	TransformerAccuracyAdjustment = 1u << 10,

	/// <summary>Revenue Guard Plus protection.</summary>
	RevenueGuard = 1u << 11,

	/// <summary>Voltage event monitoring.</summary>
	VoltageEventMonitor = 1u << 12,

	/// <summary>Bi-directional energy measurement.</summary>
	BiDirectional = 1u << 13,

	/// <summary>Waveform capture capability.</summary>
	WaveformCapture = 1u << 14,

	/// <summary>Expanded measurement.</summary>
	ExpandedMeasure = 1u << 15,

	/// <summary>Voltage measurement.</summary>
	VoltageMeasurement = 1u << 16,

	/// <summary>Totalization.</summary>
	Totalization = 1u << 17,

	/// <summary>Huge 20-channel recording/self-reads.</summary>
	HugeTwentyChannelRecording = 1u << 18,

	/// <summary>Enhanced Consumer Portal.</summary>
	Ecp = 1u << 23,

	/// <summary>Direct Load Profile.</summary>
	Dlp = 1u << 24,

	/// <summary>Pre-Payment Metering.</summary>
	Ppm = 1u << 25,

	/// <summary>Magnetic tamper detection.</summary>
	MagTamperDetect = 1u << 26
}
