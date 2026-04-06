namespace SharpMeter.Core.Tables.Attributes;

/// <summary>
///     Marks a class or record as a PSEM table definition for attribute-based deserialization.
/// </summary>
/// <param name="tableId">The table ID (0-4095).</param>
/// <param name="name">The table name.</param>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, Inherited = false)]
public sealed class PsemTableAttribute(ushort tableId, string name) : Attribute
{
	#region Properties

	/// <summary>Gets the table ID.</summary>
	public ushort TableId { get; } = tableId;

	/// <summary>Gets the table name.</summary>
	public string Name { get; } = name;

	/// <summary>Gets or sets the table description.</summary>
	public string Description { get; set; } = string.Empty;

	/// <summary>Gets or sets the expected table size in bytes. 0 means variable-length.</summary>
	public int ExpectedSize { get; set; }

	#endregion
}
