using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Remote disconnect relay actions (MP 89).
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum RelayAction : byte
{
	/// <summary>Manually close the relay.</summary>
	CloseManual = 0,

	/// <summary>Automatically close the relay.</summary>
	CloseAutomatic = 1,

	/// <summary>Open the relay.</summary>
	Open = 2,

	/// <summary>Open due to outage condition.</summary>
	OutageOpen = 3,

	/// <summary>Update relay status information.</summary>
	UpdateStatus = 4,

	/// <summary>Sample charge capacitor voltage.</summary>
	SampleChargeCapacitorVoltage = 5,

	/// <summary>Perform relay self-test.</summary>
	PerformTest = 6,

	/// <summary>Reset the switch board controller.</summary>
	ResetSwitchBoard = 7
}
