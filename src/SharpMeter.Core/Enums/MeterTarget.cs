using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Meter target utility types.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum MeterTarget : byte
{
	/// <summary>Gas meter.</summary>
	Gas = 0,

	/// <summary>Water meter.</summary>
	Water = 1,

	/// <summary>Electric meter.</summary>
	Electric = 2,

	/// <summary>Development/test meter.</summary>
	Dev = 3
}
