using SharpMeter.Core;

namespace SharpMeter.Transport;

/// <summary>
///     Defines the transport layer interface for PSEM communication.
///     Implementations handle the physical send/receive of raw bytes over serial, TCP, or in-memory channels.
/// </summary>
public interface ITransport : IAsyncDisposable
{
	/// <summary>Gets a value indicating whether the transport connection is open.</summary>
	bool IsConnected { get; }

	/// <summary>
	///     Opens the transport connection.
	/// </summary>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>A result indicating success or transport error.</returns>
	ValueTask<Result<bool>> ConnectAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///     Closes the transport connection.
	/// </summary>
	/// <param name="cancellationToken">Cancellation token.</param>
	ValueTask DisconnectAsync(CancellationToken cancellationToken = default);

	/// <summary>
	///     Sends raw bytes over the transport.
	/// </summary>
	/// <param name="data">The data to send.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>A result indicating success or transport error.</returns>
	ValueTask<Result<bool>> SendAsync(ReadOnlyMemory<byte> data, CancellationToken cancellationToken = default);

	/// <summary>
	///     Receives raw bytes from the transport.
	/// </summary>
	/// <param name="buffer">The buffer to receive into.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>A result containing the number of bytes received, or a transport error.</returns>
	ValueTask<Result<int>> ReceiveAsync(Memory<byte> buffer, CancellationToken cancellationToken = default);

	/// <summary>
	///     Sends a single control byte (ACK, NAK, CAN).
	/// </summary>
	/// <param name="controlByte">The control byte to send.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	ValueTask SendControlAsync(byte controlByte, CancellationToken cancellationToken = default);
}
