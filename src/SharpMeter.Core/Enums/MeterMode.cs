using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Meter operational modes.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum MeterMode : byte
{
	/// <summary>Demand-only mode.</summary>
	DemandOnly = 0,

	/// <summary>Demand plus load profile recording.</summary>
	DemandPlusLoadProfile = 1,

	/// <summary>Time-of-use mode.</summary>
	TimeOfUse = 2
}
