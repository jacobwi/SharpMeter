using System.Text;
using SharpMeter.Core.Protocol;
using Xunit;

namespace SharpMeter.Tests.Protocol;

/// <summary>
///     Tests for PSEM L7 service request encoding.
/// </summary>
public sealed class ServiceRequestTests
{
	#region Logon Request

	[Fact]
	public void Logon_EncodesUserIdAndName()
	{
		var request = ServiceRequest.Logon(2, "MokaPsem");
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		Assert.Equal((byte)ServiceCode.Logon, buffer[0]);
		Assert.Equal(0x00, buffer[1]); // UserId high byte
		Assert.Equal(0x02, buffer[2]); // UserId low byte

		var name = Encoding.ASCII.GetString(buffer, 3, 10).TrimEnd('\0');
		Assert.Equal("MokaPsem", name);
	}

	#endregion

	#region Security Request

	[Fact]
	public void Security_EncodesPaddedPassword()
	{
		byte[] password = [0x01, 0x02, 0x03];
		var request = ServiceRequest.Security(password);
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		Assert.Equal((byte)ServiceCode.Security, buffer[0]);
		Assert.Equal(21, request.EncodedLength); // 1 (code) + 20 (password)
		Assert.Equal(0x01, buffer[1]);
		Assert.Equal(0x02, buffer[2]);
		Assert.Equal(0x03, buffer[3]);
		// Remaining bytes should be zero-padded
		for (var i = 4; i < 21; i++)
			Assert.Equal(0x00, buffer[i]);
	}

	#endregion

	#region Negotiate Request

	[Fact]
	public void Negotiate_EncodesPacketSizeAndBaudRates()
	{
		BaudRate[] rates = [BaudRate.Baud9600, BaudRate.Baud19200];
		var request = ServiceRequest.Negotiate(128, 254, rates);
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		// Service code should be 0x60 + count of baud rates
		Assert.Equal(0x62, buffer[0]);
		Assert.Equal(0x00, buffer[1]); // max packet high
		Assert.Equal(0x80, buffer[2]); // max packet low (128)
		Assert.Equal(0xFE, buffer[3]); // max packets (254)
		Assert.Equal((byte)BaudRate.Baud9600, buffer[4]);
		Assert.Equal((byte)BaudRate.Baud19200, buffer[5]);
	}

	#endregion

	#region Basic Requests

	[Fact]
	public void Identify_EncodesCorrectly()
	{
		var request = ServiceRequest.Identify();
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		Assert.Equal((byte)ServiceCode.Identify, buffer[0]);
		Assert.Equal(1, request.EncodedLength);
	}

	[Theory]
	[InlineData(ServiceCode.Terminate)]
	[InlineData(ServiceCode.Disconnect)]
	[InlineData(ServiceCode.Logoff)]
	[InlineData(ServiceCode.Wait)]
	public void SimpleRequests_EncodeSingleByte(ServiceCode code)
	{
		ServiceRequest request = code switch
		{
			ServiceCode.Terminate => ServiceRequest.Terminate(),
			ServiceCode.Disconnect => ServiceRequest.Disconnect(),
			ServiceCode.Logoff => ServiceRequest.Logoff(),
			ServiceCode.Wait => ServiceRequest.Wait(),
			_ => throw new ArgumentOutOfRangeException(nameof(code))
		};

		Assert.Equal(1, request.EncodedLength);
		var buffer = new byte[1];
		request.Encode(buffer);
		Assert.Equal((byte)code, buffer[0]);
	}

	#endregion

	#region Table Requests

	[Theory]
	[InlineData((ushort)0, 0x00, 0x00)]
	[InlineData((ushort)1, 0x00, 0x01)]
	[InlineData((ushort)2048, 0x08, 0x00)]
	public void ReadFull_EncodesTableId(ushort tableId, byte highByte, byte lowByte)
	{
		var request = ServiceRequest.ReadFull(tableId);
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		Assert.Equal((byte)ServiceCode.ReadFull, buffer[0]);
		Assert.Equal(highByte, buffer[1]);
		Assert.Equal(lowByte, buffer[2]);
	}

	[Fact]
	public void ReadOffset_EncodesTableIdOffsetAndCount()
	{
		var request = ServiceRequest.ReadOffset(52, 0, 7);
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		Assert.Equal((byte)ServiceCode.ReadOffset, buffer[0]);
		Assert.Equal(0x00, buffer[1]); // table high
		Assert.Equal(52, buffer[2]); // table low
		Assert.Equal(0x00, buffer[3]); // offset byte 2
		Assert.Equal(0x00, buffer[4]); // offset byte 1
		Assert.Equal(0x00, buffer[5]); // offset byte 0
		Assert.Equal(0x00, buffer[6]); // count high
		Assert.Equal(0x07, buffer[7]); // count low
	}

	[Fact]
	public void WriteFull_EncodesTableIdAndData()
	{
		byte[] data = [0xAA, 0xBB, 0xCC];
		var request = ServiceRequest.WriteFull(7, data);
		var buffer = new byte[request.EncodedLength];
		request.Encode(buffer);

		Assert.Equal((byte)ServiceCode.WriteFull, buffer[0]);
		Assert.Equal(0x00, buffer[1]); // table high
		Assert.Equal(0x07, buffer[2]); // table low
		Assert.Equal(0xAA, buffer[3]);
		Assert.Equal(0xBB, buffer[4]);
		Assert.Equal(0xCC, buffer[5]);
	}

	#endregion
}
