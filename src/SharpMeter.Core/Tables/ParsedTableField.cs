using System.Collections.Immutable;

namespace SharpMeter.Core.Tables;

/// <summary>
///     A deserialized table field with its raw bytes and human-readable value.
/// </summary>
public sealed class ParsedTableField
{
	#region Properties

	/// <summary>Gets the field definition.</summary>
	public required TableFieldDefinition Definition { get; init; }

	/// <summary>Gets the raw bytes for this field.</summary>
	public required ReadOnlyMemory<byte> RawBytes { get; init; }

	/// <summary>Gets the interpreted value as a string.</summary>
	public required string DisplayValue { get; init; }

	/// <summary>Gets the raw hex representation.</summary>
	public string HexValue => Convert.ToHexString(RawBytes.Span);

	/// <summary>Gets the numeric value (if applicable, otherwise -1).</summary>
	public long NumericValue { get; init; } = -1;

	/// <summary>Gets parsed bit sub-fields (for BitField type only).</summary>
	public ImmutableArray<ParsedBitField> BitFields { get; init; } = [];

	#endregion
}

/// <summary>
///     A parsed bit sub-field with its extracted value.
/// </summary>
/// <param name="Name">The bit field name.</param>
/// <param name="Value">The extracted integer value.</param>
/// <param name="DisplayValue">The human-readable value (enum name or number).</param>
public readonly record struct ParsedBitField(string Name, int Value, string DisplayValue);
