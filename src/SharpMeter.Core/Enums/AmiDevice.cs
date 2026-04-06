using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     AMI (Advanced Metering Infrastructure) communication device types.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum AmiDevice : byte
{
	/// <summary>No AMI device.</summary>
	None = 0,

	/// <summary>Itron OpenWay.</summary>
	Itron = 1,

	/// <summary>Landis+Gyr.</summary>
	LandisGyr = 2,

	/// <summary>Silver Spring Networks SRFN.</summary>
	Srfn = 3,

	/// <summary>Metrum.</summary>
	Metrum = 4,

	/// <summary>UMT.</summary>
	Umt = 5,

	/// <summary>Verizon cellular.</summary>
	Verizon = 6,

	/// <summary>AT&amp;T cellular.</summary>
	Att = 7,

	/// <summary>Turtle.</summary>
	Turtle = 8,

	/// <summary>Trilliant.</summary>
	Trilliant = 9
}
