using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Dlms.Enums;

/// <summary>
///     DLMS/COSEM data type tags per IEC 62056 A-XDR encoding.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
[SuppressMessage("Naming", "CA1720:Identifiers should not contain type names",
	Justification = "Member names match IEC 62056 A-XDR specification terminology.")]
public enum DlmsDataType : byte
{
	/// <summary>Null data (no value).</summary>
	NullData = 0,

	/// <summary>Array of elements.</summary>
	Array = 1,

	/// <summary>Structure (heterogeneous sequence).</summary>
	Structure = 2,

	/// <summary>Boolean.</summary>
	Boolean = 3,

	/// <summary>Bit string.</summary>
	BitString = 4,

	/// <summary>Double-long (signed 32-bit).</summary>
	DoubleLong = 5,

	/// <summary>Double-long-unsigned (unsigned 32-bit).</summary>
	DoubleLongUnsigned = 6,

	/// <summary>Octet string (byte array).</summary>
	OctetString = 9,

	/// <summary>Visible string (ASCII text).</summary>
	VisibleString = 10,

	/// <summary>UTF-8 string.</summary>
	Utf8String = 12,

	/// <summary>BCD (Binary Coded Decimal).</summary>
	Bcd = 13,

	/// <summary>Signed 8-bit integer.</summary>
	Integer = 15,

	/// <summary>Signed 16-bit integer.</summary>
	Long = 16,

	/// <summary>Unsigned 8-bit integer.</summary>
	Unsigned = 17,

	/// <summary>Unsigned 16-bit integer.</summary>
	LongUnsigned = 18,

	/// <summary>Compact array.</summary>
	CompactArray = 19,

	/// <summary>Signed 64-bit integer.</summary>
	Long64 = 20,

	/// <summary>Unsigned 64-bit integer.</summary>
	Long64Unsigned = 21,

	/// <summary>Enum (unsigned 8-bit).</summary>
	Enum = 22,

	/// <summary>32-bit floating point.</summary>
	Float32 = 23,

	/// <summary>64-bit floating point.</summary>
	Float64 = 24,

	/// <summary>Date-time (COSEM octets).</summary>
	DateTime = 25,

	/// <summary>Date (COSEM octets).</summary>
	Date = 26,

	/// <summary>Time (COSEM octets).</summary>
	Time = 27
}
