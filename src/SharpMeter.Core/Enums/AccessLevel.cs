using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Meter security access levels per ANSI C12.18.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum AccessLevel : byte
{
	/// <summary>No access to the meter.</summary>
	NoAccess = 0,

	/// <summary>Basic customer read access.</summary>
	Customer = 1,

	/// <summary>Advanced read access.</summary>
	Reader = 2,

	/// <summary>Full read/write/procedure access.</summary>
	Master = 3
}
