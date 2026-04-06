namespace SharpMeter.Core.Tables.Attributes;

/// <summary>
///     Marks a property as a PSEM table field, specifying its byte offset, size, and data type.
/// </summary>
/// <param name="offset">The byte offset within the table.</param>
/// <param name="size">The field size in bytes.</param>
/// <param name="type">The field data type for interpretation.</param>
[AttributeUsage(AttributeTargets.Property)]
public sealed class TableFieldAttribute(int offset, int size, FieldType type = FieldType.Hex) : Attribute
{
	#region Properties

	/// <summary>Gets the byte offset within the table.</summary>
	public int Offset { get; } = offset;

	/// <summary>Gets the field size in bytes.</summary>
	public int Size { get; } = size;

	/// <summary>Gets the data type for interpretation.</summary>
	public FieldType Type { get; } = type;

	/// <summary>Gets or sets the human-readable description.</summary>
	public string Description { get; set; } = string.Empty;

	/// <summary>Gets or sets whether this field is read-only.</summary>
	public bool IsReadOnly { get; set; }

	#endregion
}
