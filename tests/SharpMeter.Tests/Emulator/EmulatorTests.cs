using Microsoft.Extensions.Logging.Abstractions;
using SharpMeter.Core.Enums;
using SharpMeter.Core.Protocol;
using SharpMeter.Emulator;
using Xunit;

namespace SharpMeter.Tests.Emulator;

/// <summary>
///     Tests for the PSEM meter emulator and its session state machine.
/// </summary>
public sealed class EmulatorTests
{
	#region Fields

	private readonly MeterEmulator _emulator;

	#endregion

	#region Constructor

	public EmulatorTests()
	{
		var config = new EmulatorConfiguration
		{
			Manufacturer = "TEST",
			SerialNumber = "TESTMETER0000001",
			Password =
			[
				0x01, 0x02, 0x03, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00,
				0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
			]
		};
		_emulator = new MeterEmulator(config, NullLogger<MeterEmulator>.Instance);
	}

	#endregion

	#region Session State Machine Tests

	[Fact]
	public void InitialState_IsIdle() => Assert.Equal(EmulatorState.Idle, _emulator.State);

	[Fact]
	public void Identify_FromIdle_TransitionsToIdentified()
	{
		var response = _emulator.ProcessRequest([0x20]); // Identify
		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		Assert.Equal(EmulatorState.Identified, _emulator.State);
	}

	[Fact]
	public void Identify_WhenNotIdle_ReturnsInvalidSequence()
	{
		_emulator.ProcessRequest([0x20]); // Identify
		var response = _emulator.ProcessRequest([0x20]); // Identify again
		Assert.Equal((byte)ResponseCode.InvalidServiceSequenceState, response[0]);
	}

	[Fact]
	public void Negotiate_AfterIdentify_TransitionsToNegotiated()
	{
		_emulator.ProcessRequest([0x20]); // Identify
		// Negotiate: 0x61 (base + 1 baud rate), packet size 128, max packets 254, baud rate 9600
		var response = _emulator.ProcessRequest([0x61, 0x00, 0x80, 0xFE, 0x06]);
		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		Assert.Equal(EmulatorState.Negotiated, _emulator.State);
	}

	[Fact]
	public void Logon_AfterNegotiate_TransitionsToLoggedOn()
	{
		_emulator.ProcessRequest([0x20]); // Identify
		_emulator.ProcessRequest([0x61, 0x00, 0x80, 0xFE, 0x06]); // Negotiate

		// Logon: userId=2, name="TestUser\0\0"
		byte[] logon =
		[
			0x50, 0x00, 0x02,
			0x54, 0x65, 0x73, 0x74, 0x55, 0x73, 0x65, 0x72, 0x00, 0x00
		];
		var response = _emulator.ProcessRequest(logon);
		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		Assert.Equal(EmulatorState.LoggedOn, _emulator.State);
	}

	[Fact]
	public void Security_CorrectPassword_TransitionsToAuthenticated()
	{
		EstablishSession();

		// Security with matching password
		var security = new byte[21];
		security[0] = 0x51; // Security service code
		security[1] = 0x01; // password byte 1
		security[2] = 0x02; // password byte 2
		security[3] = 0x03; // password byte 3
		var response = _emulator.ProcessRequest(security);

		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		Assert.Equal(EmulatorState.Authenticated, _emulator.State);
		Assert.Equal(AccessLevel.Master, _emulator.CurrentAccessLevel);
	}

	[Fact]
	public void Security_WrongPassword_ReturnsInsufficientClearance()
	{
		EstablishSession();

		var security = new byte[21];
		security[0] = 0x51;
		security[1] = 0xFF; // wrong password
		var response = _emulator.ProcessRequest(security);

		Assert.Equal((byte)ResponseCode.InsufficientSecurityClearance, response[0]);
	}

	#endregion

	#region Table Read/Write Tests

	[Fact]
	public void ReadFull_ExistingTable_ReturnsData()
	{
		EstablishFullSession();

		// Read ST1 (General MFG ID Table)
		var response = _emulator.ProcessRequest([0x30, 0x00, 0x01]);
		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		Assert.True(response.Length > 3); // OK + count(2) + data + checksum
	}

	[Fact]
	public void ReadFull_NonExistentTable_ReturnsNotPossible()
	{
		EstablishFullSession();

		// Read non-existent table 999
		var response = _emulator.ProcessRequest([0x30, 0x03, 0xE7]);
		Assert.Equal((byte)ResponseCode.OperationNotPossible, response[0]);
	}

	[Fact]
	public void WriteFull_ValidTable_StoresData()
	{
		EstablishFullSession();

		// Write to a new table (e.g., table 100)
		byte[] writeData = [0x40, 0x00, 0x64, 0xAA, 0xBB, 0xCC]; // WriteFull table 100
		var writeResponse = _emulator.ProcessRequest(writeData);
		Assert.Equal((byte)ResponseCode.Ok, writeResponse[0]);

		// Read it back
		var readResponse = _emulator.ProcessRequest([0x30, 0x00, 0x64]);
		Assert.Equal((byte)ResponseCode.Ok, readResponse[0]);
	}

	[Fact]
	public void ReadOffset_ValidRange_ReturnsPartialData()
	{
		EstablishFullSession();

		// Read ST1 offset=0, count=4 (should return manufacturer string)
		byte[] request = [0x3F, 0x00, 0x01, 0x00, 0x00, 0x00, 0x00, 0x04];
		var response = _emulator.ProcessRequest(request);
		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		var dataLength = (response[1] << 8) | response[2];
		Assert.Equal(4, dataLength);
	}

	#endregion

	#region Terminate/Reset Tests

	[Fact]
	public void Terminate_ResetsState()
	{
		EstablishFullSession();

		var response = _emulator.ProcessRequest([0x21]); // Terminate
		Assert.Equal((byte)ResponseCode.Ok, response[0]);
		Assert.Equal(EmulatorState.Idle, _emulator.State);
		Assert.Equal(AccessLevel.NoAccess, _emulator.CurrentAccessLevel);
	}

	[Fact]
	public void Reset_ClearsAllState()
	{
		EstablishFullSession();
		_emulator.Reset();

		Assert.Equal(EmulatorState.Idle, _emulator.State);
		Assert.Equal(AccessLevel.NoAccess, _emulator.CurrentAccessLevel);
	}

	#endregion

	#region Helpers

	private void EstablishSession()
	{
		_emulator.ProcessRequest([0x20]); // Identify
		_emulator.ProcessRequest([0x61, 0x00, 0x80, 0xFE, 0x06]); // Negotiate
		_emulator.ProcessRequest([
			0x50, 0x00, 0x02,
			0x54, 0x65, 0x73, 0x74, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00
		]); // Logon
	}

	private void EstablishFullSession()
	{
		EstablishSession();
		var security = new byte[21];
		security[0] = 0x51;
		security[1] = 0x01;
		security[2] = 0x02;
		security[3] = 0x03;
		_emulator.ProcessRequest(security);
	}

	#endregion
}
