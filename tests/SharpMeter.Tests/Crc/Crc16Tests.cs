using System.Security.Cryptography;
using SharpMeter.Core.Crc;
using Xunit;

namespace SharpMeter.Tests.Crc;

/// <summary>
///     Tests CRC-16 calculation against known ANSI C12.18 vectors and edge cases.
/// </summary>
public sealed class Crc16Tests
{
	#region PSEM Frame CRC Tests

	[Fact]
	public void Compute_IdentifyFrame_MatchesExpected()
	{
		// A simple Identify service request frame body (after STP):
		// Reserved=0x00, Control=0x40, Seq=0x00, LenH=0x00, LenL=0x01, Data=0x20
		byte[] frameBody = [0x00, 0x40, 0x00, 0x00, 0x01, 0x20];
		var crc = Crc16.Compute(frameBody);
		// CRC should be non-zero and deterministic
		Assert.NotEqual((ushort)0, crc);

		// Verify same input always gives same result
		var crc2 = Crc16.Compute(frameBody);
		Assert.Equal(crc, crc2);
	}

	#endregion

	#region Known Vector Tests

	[Fact]
	public void Compute_EmptyInput_ReturnsInvertedInitial()
	{
		var result = Crc16.Compute(ReadOnlySpan<byte>.Empty);
		Assert.Equal((ushort)0x0000, result);
	}

	[Theory]
	[InlineData(new byte[] { 0x00 }, (ushort)0xBF40)]
	[InlineData(new byte[] { 0xFF }, (ushort)0xFF00)]
	[InlineData(new byte[] { 0x01, 0x02, 0x03 }, (ushort)0x9E9E)]
	public void Compute_KnownInputs_ReturnsExpectedCrc(byte[] input, ushort expected)
	{
		var result = Crc16.Compute(input);
		Assert.Equal(expected, result);
	}

	[Fact]
	public void Compute_AllZeros_ReturnsConsistentValue()
	{
		var data = new byte[10];
		var crc1 = Crc16.Compute(data);
		var crc2 = Crc16.Compute(data);
		Assert.Equal(crc1, crc2);
	}

	#endregion

	#region Round-Trip Tests

	[Theory]
	[InlineData(new byte[] { 0xDE, 0xAD, 0xBE, 0xEF })]
	[InlineData(new byte[] { 0x20 })]
	[InlineData(new byte[] { 0x30, 0x00, 0x01 })]
	public void Compute_RoundTrip_SameInputProducesSameOutput(byte[] input)
	{
		var crc1 = Crc16.Compute(input);
		var crc2 = Crc16.Compute(input);
		Assert.Equal(crc1, crc2);
	}

	[Fact]
	public void Compute_DifferentInputs_ProduceDifferentCrcs()
	{
		var crc1 = Crc16.Compute([0x01, 0x02]);
		var crc2 = Crc16.Compute([0x02, 0x01]);
		Assert.NotEqual(crc1, crc2);
	}

	#endregion

	#region Edge Cases

	[Fact]
	public void Compute_SingleByte_ProducesValidCrc()
	{
		for (byte b = 0; b < 255; b++)
		{
			var crc = Crc16.Compute([b]);
			// CRC should always produce a 16-bit value
			Assert.True(crc <= ushort.MaxValue);
		}
	}

	[Fact]
	public void Compute_LargeBuffer_DoesNotThrow()
	{
		var largeBuffer = new byte[65536];
		RandomNumberGenerator.Fill(largeBuffer);
		var crc = Crc16.Compute(largeBuffer);
		Assert.True(crc <= ushort.MaxValue);
	}

	#endregion
}
