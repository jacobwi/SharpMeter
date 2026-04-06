namespace SharpMeter.Core.Protocol;

/// <summary>
///     ANSI C12.18 protocol constants.
/// </summary>
public static class PsemConstants
{
	#region Frame Constants

	/// <summary>Default maximum packet size in bytes.</summary>
	public const int DefaultMaxPacketSize = 64;

	/// <summary>Maximum negotiable packet length.</summary>
	public const int MaxPacketLength = 0x80;

	/// <summary>Maximum number of packets in a multi-packet transfer.</summary>
	public const int MaxNumberOfPackets = 0xFE;

	/// <summary>CRC length in bytes.</summary>
	public const int CrcLength = 2;

	#endregion

	#region Table Constants

#pragma warning disable CA1707 // Identifiers should not contain underscores

	/// <summary>General Configuration Table.</summary>
	public const ushort ST0_GeneralConfig = 0;

	/// <summary>General Manufacturer ID Table.</summary>
	public const ushort ST1_ManufacturerId = 1;

	/// <summary>Device Nameplate Table.</summary>
	public const ushort ST2_DeviceNameplate = 2;

	/// <summary>End Device Mode and Status Table.</summary>
	public const ushort ST3_ModeStatus = 3;

	/// <summary>Device Identification Table.</summary>
	public const ushort ST5_DeviceIdent = 5;

	/// <summary>Clock Table.</summary>
	public const ushort ST52_Clock = 52;

#pragma warning restore CA1707

	/// <summary>Standard table ID range: 0 - 2047.</summary>
	public const ushort StandardTableMax = 2047;

	/// <summary>Manufacturing table ID offset.</summary>
	public const ushort ManufacturingTableOffset = 2048;

	/// <summary>Manufacturing table ID range: 2048 - 4095.</summary>
	public const ushort ManufacturingTableMax = 4095;

	/// <summary>Procedure response table (ST8).</summary>
	public const ushort ProcedureResponseTable = 8;

	/// <summary>Procedure initiation table (ST7).</summary>
	public const ushort ProcedureInitiationTable = 7;

	#endregion

	#region Timing Constants

	/// <summary>Default inter-packet delay in milliseconds.</summary>
	public const int DefaultInterPacketDelay = 500;

	/// <summary>Default response timeout in milliseconds.</summary>
	public const int DefaultResponseTimeout = 5000;

	/// <summary>Default number of retries.</summary>
	public const int DefaultRetryCount = 3;

	#endregion
}
