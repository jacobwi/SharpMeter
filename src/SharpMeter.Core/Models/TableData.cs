using SharpMeter.Core.Protocol;

namespace SharpMeter.Core.Models;

/// <summary>
///     Represents raw data read from a PSEM table.
/// </summary>
/// <param name="TableId">The table identifier.</param>
/// <param name="Data">The raw table data bytes.</param>
public readonly record struct TableData(ushort TableId, ReadOnlyMemory<byte> Data)
{
	#region Properties

	/// <summary>Gets whether this is a standard table (ID 0-2047).</summary>
	public bool IsStandard => TableId <= PsemConstants.StandardTableMax;

	/// <summary>Gets whether this is a manufacturing table (ID 2048-4095).</summary>
	public bool IsManufacturing => TableId > PsemConstants.StandardTableMax;

	/// <summary>Gets the display name (e.g., "ST0" or "MT64").</summary>
	public string DisplayName => IsStandard
		? $"ST{TableId}"
		: $"MT{TableId - PsemConstants.ManufacturingTableOffset}";

	/// <summary>Gets the data length in bytes.</summary>
	public int Length => Data.Length;

	#endregion
}
