using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Tables;

/// <summary>
///     Defines how a table field's raw bytes should be interpreted.
/// </summary>
[SuppressMessage("Naming", "CA1720:Identifier contains type name",
	Justification = "Enum members intentionally mirror CLR type names for clarity.")]
public enum FieldType
{
	/// <summary>Raw byte(s) displayed as hex.</summary>
	Hex,

	/// <summary>ASCII string (null-terminated or padded).</summary>
	Ascii,

	/// <summary>UTF-8 string.</summary>
	String,

	/// <summary>Unsigned 8-bit integer.</summary>
	UInt8,

	/// <summary>Unsigned 16-bit integer (big-endian).</summary>
	UInt16,

	/// <summary>Unsigned 32-bit integer (big-endian).</summary>
	UInt32,

	/// <summary>Signed 8-bit integer.</summary>
	Int8,

	/// <summary>Signed 16-bit integer (big-endian).</summary>
	Int16,

	/// <summary>Signed 32-bit integer (big-endian).</summary>
	Int32,

	/// <summary>Boolean (0 = false, nonzero = true).</summary>
	Boolean,

	/// <summary>Bit field — individual bits within a byte/word.</summary>
	BitField,

	/// <summary>Byte array interpreted as a bit array (one entry per bit).</summary>
	BitArray,

	/// <summary>Enum — maps byte value to a named string.</summary>
	Enum,

	/// <summary>BCD (Binary Coded Decimal).</summary>
	Bcd,

	/// <summary>Date/time composite field.</summary>
	DateTime
}
