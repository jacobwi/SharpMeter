using Microsoft.Extensions.Logging.Abstractions;
using SharpMeter.Core;
using SharpMeter.Core.Protocol;
using SharpMeter.Transport;
using Xunit;

namespace SharpMeter.Tests.Transport;

/// <summary>
///     Tests for the loopback (in-memory) transport implementation.
/// </summary>
public sealed class LoopbackTransportTests : IAsyncDisposable
{
	#region Constructor

	public LoopbackTransportTests()
	{
		NullLogger<LoopbackTransport> logger = NullLogger<LoopbackTransport>.Instance;
		(_client, _server) = LoopbackTransport.CreatePair(logger);
	}

	#endregion

	#region IAsyncDisposable

	public async ValueTask DisposeAsync()
	{
		await _client.DisposeAsync();
		await _server.DisposeAsync();
	}

	#endregion

	#region Multiple Messages

	[Fact]
	public async Task MultipleMessages_DeliveredInOrder()
	{
		await _client.ConnectAsync(TestContext.Current.CancellationToken);
		await _server.ConnectAsync(TestContext.Current.CancellationToken);

		await _client.SendAsync(new byte[] { 0x01 }, TestContext.Current.CancellationToken);
		await _client.SendAsync(new byte[] { 0x02 }, TestContext.Current.CancellationToken);
		await _client.SendAsync(new byte[] { 0x03 }, TestContext.Current.CancellationToken);

		var buffer = new byte[1];

		Result<int> r1 = await _server.ReceiveAsync(buffer, TestContext.Current.CancellationToken);
		Assert.Equal(0x01, buffer[0]);

		Result<int> r2 = await _server.ReceiveAsync(buffer, TestContext.Current.CancellationToken);
		Assert.Equal(0x02, buffer[0]);

		Result<int> r3 = await _server.ReceiveAsync(buffer, TestContext.Current.CancellationToken);
		Assert.Equal(0x03, buffer[0]);
	}

	#endregion

	#region Fields

	private readonly LoopbackTransport _client;
	private readonly LoopbackTransport _server;

	#endregion

	#region Connection Tests

	[Fact]
	public async Task Connect_SetsIsConnected()
	{
		Result<bool> result = await _client.ConnectAsync(TestContext.Current.CancellationToken);
		Assert.True(result.IsSuccess);
		Assert.True(_client.IsConnected);
	}

	[Fact]
	public async Task Disconnect_ClearsIsConnected()
	{
		await _client.ConnectAsync(TestContext.Current.CancellationToken);
		await _client.DisconnectAsync(TestContext.Current.CancellationToken);
		Assert.False(_client.IsConnected);
	}

	#endregion

	#region Send/Receive Tests

	[Fact]
	public async Task Send_FromClient_ReceivedByServer()
	{
		await _client.ConnectAsync(TestContext.Current.CancellationToken);
		await _server.ConnectAsync(TestContext.Current.CancellationToken);

		byte[] data = [0xEE, 0x01, 0x02, 0x03];
		Result<bool> sendResult = await _client.SendAsync(data, TestContext.Current.CancellationToken);
		Assert.True(sendResult.IsSuccess);

		var buffer = new byte[256];
		Result<int> receiveResult = await _server.ReceiveAsync(buffer, TestContext.Current.CancellationToken);
		Assert.True(receiveResult.IsSuccess);
		Assert.Equal(4, receiveResult.Value);
		Assert.Equal(data, buffer[..4]);
	}

	[Fact]
	public async Task Send_FromServer_ReceivedByClient()
	{
		await _client.ConnectAsync(TestContext.Current.CancellationToken);
		await _server.ConnectAsync(TestContext.Current.CancellationToken);

		byte[] data = [0xAA, 0xBB];
		await _server.SendAsync(data, TestContext.Current.CancellationToken);

		var buffer = new byte[256];
		Result<int> result = await _client.ReceiveAsync(buffer, TestContext.Current.CancellationToken);
		Assert.True(result.IsSuccess);
		Assert.Equal(2, result.Value);
	}

	[Fact]
	public async Task Send_WhenNotConnected_ReturnsError()
	{
		Result<bool> result = await _client.SendAsync(new byte[] { 0x01 }, TestContext.Current.CancellationToken);
		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.TransportError, result.Error.Code);
	}

	#endregion
}
