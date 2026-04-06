using System.Diagnostics.CodeAnalysis;
using SharpMeter.Core;
using SharpMeter.Core.Crc;
using SharpMeter.Core.Protocol;

namespace SharpMeter.Dlms.Framing;

/// <summary>
///     HDLC (High-level Data Link Control) frame for DLMS/COSEM communication per IEC 62056-46.
/// </summary>
/// <remarks>
///     Frame structure: [Flag 0x7E] [Format] [DestAddr] [SrcAddr] [Control] [HCS] [Information...] [FCS] [Flag 0x7E]
/// </remarks>
public readonly record struct HdlcFrame
{
	#region Encoding

	/// <summary>
	///     Encodes this HDLC frame into a byte buffer for wire transmission.
	/// </summary>
	/// <returns>The encoded frame bytes including opening and closing flags.</returns>
	public byte[] Encode()
	{
		var destBytes = Destination.Encode();
		var srcBytes = Source.Encode();
		ReadOnlySpan<byte> infoSpan = Information.Span;

		// Calculate frame length (everything between flags, excluding flags)
		var frameLength = 2 + destBytes.Length + srcBytes.Length + 1 + 2; // format + addr + control + HCS
		if (infoSpan.Length > 0)
			frameLength += infoSpan.Length + 2; // info + FCS

		var format = (ushort)(FormatType3 | (frameLength & 0x07FF));

		// Build frame
		var totalLength = 1 + frameLength + 1; // opening flag + frame + closing flag
		if (infoSpan.Length > 0)
			totalLength += 0; // FCS already counted in frameLength

		var buffer = new byte[1 + 2 + destBytes.Length + srcBytes.Length + 1 + 2 + infoSpan.Length +
		                      (infoSpan.Length > 0 ? 2 : 0) + 1];
		var offset = 0;

		buffer[offset++] = Flag;

		// Format (2 bytes, big-endian)
		buffer[offset++] = (byte)(format >> 8);
		buffer[offset++] = (byte)(format & 0xFF);

		// Destination address
		destBytes.CopyTo(buffer, offset);
		offset += destBytes.Length;

		// Source address
		srcBytes.CopyTo(buffer, offset);
		offset += srcBytes.Length;

		// Control byte
		buffer[offset++] = Control.Encode();

		// HCS (Header Check Sequence) — CRC-16 over format through control
		var hcs = Crc16.Compute(buffer.AsSpan(1, offset - 1));
		buffer[offset++] = (byte)(hcs & 0xFF);
		buffer[offset++] = (byte)(hcs >> 8);

		// Information field
		if (infoSpan.Length > 0)
		{
			infoSpan.CopyTo(buffer.AsSpan(offset));
			offset += infoSpan.Length;

			// FCS (Frame Check Sequence) — CRC-16 over format through information
			var fcs = Crc16.Compute(buffer.AsSpan(1, offset - 1));
			buffer[offset++] = (byte)(fcs & 0xFF);
			buffer[offset++] = (byte)(fcs >> 8);
		}

		buffer[offset] = Flag;

		return buffer[..(offset + 1)];
	}

	#endregion

	#region Decoding

	/// <summary>
	///     Attempts to decode an HDLC frame from raw bytes.
	/// </summary>
	/// <param name="source">The raw frame bytes (including flags).</param>
	/// <returns>The decoded frame, or an error.</returns>
	public static Result<HdlcFrame> Decode(ReadOnlySpan<byte> source)
	{
		if (source.Length < 9) // minimum: flag + format(2) + addr(2) + control + HCS(2) + flag
			return PsemError.Framing($"HDLC frame too short: {source.Length} bytes");

		if (source[0] != Flag || source[^1] != Flag)
			return PsemError.Framing("HDLC frame missing flag bytes");

		var offset = 1;

		// Format field
		var format = (ushort)((source[offset] << 8) | source[offset + 1]);
		var frameLength = format & 0x07FF;
		offset += 2;

		// Destination address (variable length)
		Result<HdlcAddress> destResult = HdlcAddress.Decode(source[offset..]);
		if (destResult.IsFailure)
			return destResult.Error;
		offset += destResult.Value.EncodedLength;

		// Source address (variable length)
		Result<HdlcAddress> srcResult = HdlcAddress.Decode(source[offset..]);
		if (srcResult.IsFailure)
			return srcResult.Error;
		offset += srcResult.Value.EncodedLength;

		// Control byte
		var control = HdlcControl.Decode(source[offset++]);

		// HCS validation — CRC-16 over bytes from format through control
		ReadOnlySpan<byte> hcsData = source.Slice(1, offset - 1);
		var computedHcs = Crc16.Compute(hcsData);
		var storedHcs = (ushort)(source[offset] | (source[offset + 1] << 8));
		if (computedHcs != storedHcs)
			return PsemError.Framing($"HCS mismatch: computed 0x{computedHcs:X4}, stored 0x{storedHcs:X4}");
		offset += 2;

		// Information field (if present)
		ReadOnlyMemory<byte> info = ReadOnlyMemory<byte>.Empty;
		var infoEnd = source.Length - 3; // before FCS(2) + closing flag

		if (offset < infoEnd)
		{
			info = source[offset..infoEnd].ToArray();

			// FCS validation — CRC-16 over bytes from format through information
			ReadOnlySpan<byte> fcsData = source.Slice(1, infoEnd - 1);
			var computedFcs = Crc16.Compute(fcsData);
			var storedFcs = (ushort)(source[infoEnd] | (source[infoEnd + 1] << 8));
			if (computedFcs != storedFcs)
				return PsemError.Framing($"FCS mismatch: computed 0x{computedFcs:X4}, stored 0x{storedFcs:X4}");
		}

		return new HdlcFrame
		{
			Destination = destResult.Value,
			Source = srcResult.Value,
			Control = control,
			Information = info
		};
	}

	#endregion

	#region Constants

	/// <summary>HDLC flag byte marking start and end of frame.</summary>
	public const byte Flag = 0x7E;

	/// <summary>Frame format type 3 (A-field format) base value.</summary>
	public const ushort FormatType3 = 0xA000;

	/// <summary>Maximum information field length.</summary>
	public const int MaxInfoLength = 2030;

	#endregion

	#region Properties

	/// <summary>Gets the destination address.</summary>
	public HdlcAddress Destination { get; init; }

	/// <summary>Gets the source address.</summary>
	public HdlcAddress Source { get; init; }

	/// <summary>Gets the control field.</summary>
	public HdlcControl Control { get; init; }

	/// <summary>Gets the information (payload) field.</summary>
	public ReadOnlyMemory<byte> Information { get; init; }

	/// <summary>Gets whether this frame carries information data.</summary>
	public bool HasInformation => Information.Length > 0;

	#endregion
}

/// <summary>
///     HDLC address with upper/lower address components.
/// </summary>
/// <param name="LogicalAddress">The logical device address (upper).</param>
/// <param name="PhysicalAddress">The physical device address (lower). -1 means one-byte addressing.</param>
public readonly record struct HdlcAddress(int LogicalAddress, int PhysicalAddress = -1)
{
	#region Properties

	/// <summary>Gets the encoded length of this address.</summary>
	public int EncodedLength => PhysicalAddress < 0 ? 1 : PhysicalAddress > 0x3F ? 4 : 2;

	#endregion

	#region Well-Known Addresses

	/// <summary>Management logical device.</summary>
	public static readonly HdlcAddress ManagementClient = new(1);

	/// <summary>Public client (no security).</summary>
	public static readonly HdlcAddress PublicClient = new(16);

	/// <summary>Default meter server address.</summary>
	public static readonly HdlcAddress MeterServer = new(1, 0);

	#endregion

	#region Methods

	/// <summary>Encodes this address for HDLC framing.</summary>
	public byte[] Encode()
	{
		if (PhysicalAddress < 0)
			// One-byte addressing: logical address only
			return [(byte)((LogicalAddress << 1) | 1)];

		if (PhysicalAddress <= 0x3F)
			// Two-byte addressing
			return
			[
				(byte)(LogicalAddress << 1),
				(byte)((PhysicalAddress << 1) | 1)
			];

		// Four-byte addressing
		return
		[
			(byte)(LogicalAddress << 1),
			(byte)((PhysicalAddress >> 7) & 0xFE),
			(byte)((PhysicalAddress << 1) & 0xFE),
			(byte)(((PhysicalAddress & 0x7F) << 1) | 1)
		];
	}

	/// <summary>Decodes an HDLC address from raw bytes.</summary>
	public static Result<HdlcAddress> Decode(ReadOnlySpan<byte> source)
	{
		if (source.Length < 1)
			return PsemError.Framing("Empty HDLC address");

		// Check if single-byte address (bit 0 set = last byte)
		if ((source[0] & 1) == 1)
			return new HdlcAddress(source[0] >> 1);

		if (source.Length < 2)
			return PsemError.Framing("Truncated HDLC address");

		var logical = source[0] >> 1;

		if ((source[1] & 1) == 1)
			return new HdlcAddress(logical, source[1] >> 1);

		if (source.Length < 4)
			return PsemError.Framing("Truncated 4-byte HDLC address");

		var physical = ((source[1] & 0xFE) << 6) | ((source[2] & 0xFE) >> 1);
		return new HdlcAddress(logical, physical);
	}

	/// <inheritdoc />
	public override string ToString() => PhysicalAddress < 0
		? $"[{LogicalAddress}]"
		: $"[{LogicalAddress}/{PhysicalAddress}]";

	#endregion
}

/// <summary>
///     HDLC control field supporting I, S, and U frame types.
/// </summary>
/// <param name="FrameType">The frame type.</param>
/// <param name="PollFinal">The poll/final bit.</param>
/// <param name="SendSequence">Send sequence number (N(S)) for I-frames.</param>
/// <param name="ReceiveSequence">Receive sequence number (N(R)) for I/S-frames.</param>
public readonly record struct HdlcControl(
	HdlcFrameType FrameType,
	bool PollFinal = false,
	byte SendSequence = 0,
	byte ReceiveSequence = 0)
{
	#region Well-Known Controls

	/// <summary>SNRM (Set Normal Response Mode) — connection establishment.</summary>
	public static readonly HdlcControl Snrm = new(HdlcFrameType.Snrm, true);

	/// <summary>UA (Unnumbered Acknowledge).</summary>
	public static readonly HdlcControl Ua = new(HdlcFrameType.Ua, true);

	/// <summary>DISC (Disconnect).</summary>
	public static readonly HdlcControl Disc = new(HdlcFrameType.Disc, true);

	/// <summary>DM (Disconnected Mode).</summary>
	public static readonly HdlcControl Dm = new(HdlcFrameType.Dm, true);

	#endregion

	#region Methods

	/// <summary>Encodes this control field as a single byte.</summary>
	public byte Encode()
	{
		var pf = PollFinal ? 0x10 : 0;
		return FrameType switch
		{
			// I-frame: N(R) | P/F | N(S) | 0
			HdlcFrameType.Information => (byte)((ReceiveSequence << 5) | pf | (SendSequence << 1)),
			// RR: N(R) | P/F | 0001
			HdlcFrameType.ReceiveReady => (byte)((ReceiveSequence << 5) | pf | 0x01),
			// RNR: N(R) | P/F | 0101
			HdlcFrameType.ReceiveNotReady => (byte)((ReceiveSequence << 5) | pf | 0x05),
			// SNRM: 100 P/F 0011
			HdlcFrameType.Snrm => (byte)(0x83 | pf),
			// DISC: 010 P/F 0011
			HdlcFrameType.Disc => (byte)(0x43 | pf),
			// UA: 011 P/F 0011
			HdlcFrameType.Ua => (byte)(0x63 | pf),
			// DM: 000 P/F 1111
			HdlcFrameType.Dm => (byte)(0x0F | pf),
			// FRMR: 100 P/F 0111
			HdlcFrameType.FrameReject => (byte)(0x87 | pf),
			// UI: 000 P/F 0011
			HdlcFrameType.UnnumberedInformation => (byte)(0x03 | pf),
			_ => 0
		};
	}

	/// <summary>Decodes a control byte.</summary>
	public static HdlcControl Decode(byte value)
	{
		var pf = (value & 0x10) != 0;

		// I-frame: bit 0 = 0
		if ((value & 0x01) == 0)
		{
			var ns = (byte)((value >> 1) & 0x07);
			var nr = (byte)((value >> 5) & 0x07);
			return new HdlcControl(HdlcFrameType.Information, pf, ns, nr);
		}

		// S-frame: bits 1:0 = 01
		if ((value & 0x02) == 0)
		{
			var nr = (byte)((value >> 5) & 0x07);
			HdlcFrameType sType = (value & 0x0C) switch
			{
				0x00 => HdlcFrameType.ReceiveReady,
				0x04 => HdlcFrameType.ReceiveNotReady,
				_ => HdlcFrameType.ReceiveReady
			};
			return new HdlcControl(sType, pf, ReceiveSequence: nr);
		}

		// U-frame
		var masked = value & 0xEF; // mask out P/F
		HdlcFrameType frameType = masked switch
		{
			0x83 => HdlcFrameType.Snrm,
			0x43 => HdlcFrameType.Disc,
			0x63 => HdlcFrameType.Ua,
			0x0F => HdlcFrameType.Dm,
			0x87 => HdlcFrameType.FrameReject,
			0x03 => HdlcFrameType.UnnumberedInformation,
			_ => HdlcFrameType.UnnumberedInformation
		};

		return new HdlcControl(frameType, pf);
	}

	#endregion
}

/// <summary>
///     HDLC frame types.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
public enum HdlcFrameType : byte
{
	/// <summary>Information frame (I-frame).</summary>
	Information,

	/// <summary>Receive Ready (RR) supervisory frame.</summary>
	ReceiveReady,

	/// <summary>Receive Not Ready (RNR) supervisory frame.</summary>
	ReceiveNotReady,

	/// <summary>Set Normal Response Mode (SNRM) unnumbered frame.</summary>
	Snrm,

	/// <summary>Disconnect (DISC) unnumbered frame.</summary>
	Disc,

	/// <summary>Unnumbered Acknowledge (UA) unnumbered frame.</summary>
	Ua,

	/// <summary>Disconnected Mode (DM) unnumbered frame.</summary>
	Dm,

	/// <summary>Frame Reject (FRMR) unnumbered frame.</summary>
	FrameReject,

	/// <summary>Unnumbered Information (UI) unnumbered frame.</summary>
	UnnumberedInformation
}
