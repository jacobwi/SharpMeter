using SharpMeter.Core;
using SharpMeter.Core.Protocol;
using Xunit;

namespace SharpMeter.Tests.Protocol;

/// <summary>
///     Tests for PSEM frame encoding and decoding round-trips.
/// </summary>
public sealed class FrameTests
{
	#region Encode/Decode Round-Trip

	[Fact]
	public void Frame_EncodeAndDecode_RoundTrips()
	{
		var original = new PsemFrame
		{
			Control = new ControlByte(ControlFlags.SinglePacket, 0),
			Sequence = 0,
			Data = new byte[] { 0x20 } // Identify service code
		};

		var buffer = new byte[original.TotalLength];
		var written = original.Encode(buffer);

		Assert.Equal(original.TotalLength, written);
		Assert.Equal(PsemFrame.Stp, buffer[0]);

		Result<PsemFrame> decoded = PsemFrame.Decode(buffer);
		Assert.True(decoded.IsSuccess);
		Assert.Equal(original.Data.ToArray(), decoded.Value.Data.ToArray());
	}

	[Theory]
	[InlineData(new byte[] { 0x20 })]
	[InlineData(new byte[] { 0x30, 0x00, 0x00 })]
	[InlineData(new byte[] { 0x50, 0x00, 0x02, 0x4D, 0x6F, 0x6B, 0x61, 0x50, 0x73, 0x65, 0x6D, 0x00, 0x00 })]
	public void Frame_VariousPayloads_RoundTrip(byte[] payload)
	{
		var frame = new PsemFrame
		{
			Control = new ControlByte(ControlFlags.SinglePacket, 0),
			Sequence = 0,
			Data = payload
		};

		var buffer = new byte[frame.TotalLength];
		frame.Encode(buffer);

		Result<PsemFrame> result = PsemFrame.Decode(buffer);
		Assert.True(result.IsSuccess);
		Assert.Equal(payload, result.Value.Data.ToArray());
	}

	#endregion

	#region Decode Error Cases

	[Fact]
	public void Decode_TooShort_ReturnsFramingError()
	{
		Result<PsemFrame> result = PsemFrame.Decode([0xEE, 0x00, 0x40]);
		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.FramingError, result.Error.Code);
	}

	[Fact]
	public void Decode_InvalidStp_ReturnsFramingError()
	{
		byte[] badFrame = [0xFF, 0x00, 0x40, 0x00, 0x00, 0x01, 0x20, 0x00, 0x00];
		Result<PsemFrame> result = PsemFrame.Decode(badFrame);
		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.FramingError, result.Error.Code);
	}

	[Fact]
	public void Decode_CorruptedCrc_ReturnsCrcError()
	{
		var frame = new PsemFrame
		{
			Control = new ControlByte(ControlFlags.SinglePacket, 0),
			Sequence = 0,
			Data = new byte[] { 0x20 }
		};

		var buffer = new byte[frame.TotalLength];
		frame.Encode(buffer);

		// Corrupt the CRC
		buffer[^1] ^= 0xFF;

		Result<PsemFrame> result = PsemFrame.Decode(buffer);
		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.CrcMismatch, result.Error.Code);
	}

	#endregion

	#region Control Byte Tests

	[Theory]
	[InlineData(ControlFlags.SinglePacket, 0)]
	[InlineData(ControlFlags.MultiPacket, 5)]
	[InlineData(ControlFlags.SinglePacket | ControlFlags.ToggleBit, 0)]
	public void ControlByte_EncodeAndDecode_RoundTrips(ControlFlags flags, byte sequence)
	{
		var original = new ControlByte(flags, sequence);
		var encoded = original.Encode();
		var decoded = ControlByte.Decode(encoded);

		Assert.Equal(original.Flags, decoded.Flags);
		Assert.Equal(original.SequenceNumber, decoded.SequenceNumber);
	}

	[Fact]
	public void ControlByte_SinglePacket_FlagCorrect()
	{
		var cb = new ControlByte(ControlFlags.SinglePacket, 0);
		Assert.True(cb.IsSinglePacket);
		Assert.False(cb.IsMultiPacket);
	}

	[Fact]
	public void ControlByte_MultiPacket_FlagCorrect()
	{
		var cb = new ControlByte(ControlFlags.MultiPacket, 3);
		Assert.True(cb.IsMultiPacket);
		Assert.False(cb.IsSinglePacket);
	}

	#endregion
}
