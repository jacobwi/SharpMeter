using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Protocol;

/// <summary>
///     ANSI C12.18 L2 frame control byte flags.
/// </summary>
[Flags]
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
[SuppressMessage("Naming", "CA1711:Identifiers should not have incorrect suffix",
	Justification = "This is a [Flags] enum representing protocol control flags.")]
public enum ControlFlags : byte
{
	/// <summary>No flags set.</summary>
	None = 0x00,

	/// <summary>Toggle bit — alternates between frames for sequencing.</summary>
	ToggleBit = 0x20,

	/// <summary>Indicates this is a single-packet transmission.</summary>
	SinglePacket = 0x40,

	/// <summary>Indicates the first or continuation of a multi-packet transmission.</summary>
	MultiPacket = 0x80
}

/// <summary>
///     Represents the control byte in a PSEM L2 frame.
/// </summary>
/// <param name="Flags">The control flags.</param>
/// <param name="SequenceNumber">The frame sequence number (0-255).</param>
public readonly record struct ControlByte(ControlFlags Flags, byte SequenceNumber)
{
	#region Properties

	/// <summary>Gets whether this is a multi-packet frame.</summary>
	public bool IsMultiPacket => Flags.HasFlag(ControlFlags.MultiPacket);

	/// <summary>Gets whether this is a single-packet frame.</summary>
	public bool IsSinglePacket => Flags.HasFlag(ControlFlags.SinglePacket);

	/// <summary>Gets the toggle state.</summary>
	public bool IsToggled => Flags.HasFlag(ControlFlags.ToggleBit);

	#endregion

	#region Methods

	/// <summary>Encodes this control byte for wire transmission.</summary>
	public byte Encode() => (byte)((byte)Flags | (SequenceNumber & 0x1F));

	/// <summary>Decodes a wire byte into a <see cref="ControlByte" />.</summary>
	public static ControlByte Decode(byte value) =>
		new((ControlFlags)(value & 0xE0), (byte)(value & 0x1F));

	#endregion
}
