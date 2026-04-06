using Microsoft.Extensions.Logging.Abstractions;
using SharpMeter.Client;
using SharpMeter.Core;
using SharpMeter.Core.Models;
using SharpMeter.Emulator;
using Xunit;

namespace SharpMeter.Tests.Emulator;

/// <summary>
///     Integration tests that verify a PsemClient can communicate through an EmulatorTransport.
/// </summary>
public sealed class EmulatorTransportIntegrationTests : IAsyncDisposable
{
	#region Constructor

	public EmulatorTransportIntegrationTests()
	{
		var config = new EmulatorConfiguration
		{
			Manufacturer = "TEST",
			SerialNumber = "INTTEST000000001"
		};

		var emulator = new MeterEmulator(config, NullLogger<MeterEmulator>.Instance);
		_transport = new EmulatorTransport(emulator, NullLogger<EmulatorTransport>.Instance);
		_client = new PsemClient(_transport, NullLogger<PsemClient>.Instance);
	}

	#endregion

	#region IAsyncDisposable

	public async ValueTask DisposeAsync()
	{
		await _client.DisposeAsync();
		await _transport.DisposeAsync();
	}

	#endregion

	#region Session Tests

	[Fact]
	public async Task ConnectAndDisconnect_CompletesSuccessfully()
	{
		Result<bool> result =
			await _client.ConnectAsync(password: null, cancellationToken: TestContext.Current.CancellationToken);
		Assert.True(result.IsSuccess);
		Assert.True(_client.IsSessionActive);

		await _client.DisconnectAsync(TestContext.Current.CancellationToken);
		Assert.False(_client.IsSessionActive);
	}

	#endregion

	#region Table Read Tests

	[Fact]
	public async Task ReadTable_ST1_ReturnsManufacturerData()
	{
		await _client.ConnectAsync(password: null, cancellationToken: TestContext.Current.CancellationToken);

		Result<TableData> result = await _client.ReadTableAsync(1, TestContext.Current.CancellationToken);
		Assert.True(result.IsSuccess);
		Assert.Equal((ushort)1, result.Value.TableId);
		Assert.True(result.Value.Length > 0);

		await _client.DisconnectAsync(TestContext.Current.CancellationToken);
	}

	#endregion

	#region Fields

	private readonly EmulatorTransport _transport;
	private readonly PsemClient _client;

	#endregion
}
