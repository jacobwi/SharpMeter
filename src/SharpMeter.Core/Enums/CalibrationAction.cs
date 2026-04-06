using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Calibration mode control actions (MP 73).
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum CalibrationAction : byte
{
	/// <summary>Enter calibration mode.</summary>
	Enter = 0,

	/// <summary>Start calibration test.</summary>
	StartTest = 1,

	/// <summary>Exit calibration mode.</summary>
	Exit = 2
}
