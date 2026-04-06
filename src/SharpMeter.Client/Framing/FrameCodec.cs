using System.Buffers;
using Microsoft.Extensions.Logging;
using SharpMeter.Core;
using SharpMeter.Core.Protocol;
using SharpMeter.Transport;

namespace SharpMeter.Client.Framing;

/// <summary>
///     Encodes L7 service requests into L2 PSEM frames and decodes received frames.
///     Handles single and multi-packet transmission with proper sequencing and CRC.
/// </summary>
internal sealed partial class FrameCodec
{
	#region Constructor

	/// <summary>
	///     Initializes a new instance of <see cref="FrameCodec" />.
	/// </summary>
	/// <param name="logger">The logger instance.</param>
	public FrameCodec(ILogger logger)
	{
		_logger = logger;
	}

	#endregion

	#region Log Messages

	private static partial class Log
	{
		[LoggerMessage(Level = LogLevel.Debug, Message = "Encoded single frame [{Length} bytes]")]
		public static partial void EncodedSingleFrame(ILogger logger, int length);

		[LoggerMessage(Level = LogLevel.Debug, Message = "Encoded {Count} multi-packet frames")]
		public static partial void EncodedMultiFrames(ILogger logger, int count);

		[LoggerMessage(Level = LogLevel.Debug,
			Message = "Received frame seq {SequenceNumber} (expecting {ExpectedCount} total)")]
		public static partial void ReceivedFrame(ILogger logger, byte sequenceNumber, int expectedCount);

		[LoggerMessage(Level = LogLevel.Debug, Message = "Received complete response [{Length} bytes]")]
		public static partial void ReceivedResponse(ILogger logger, int length);
	}

	#endregion

	#region Fields

	private readonly ILogger _logger;
	private bool _toggleBit;
	private byte _sequenceNumber;

	#endregion

	#region Encoding

	/// <summary>
	///     Encodes a service request into one or more PSEM L2 frames.
	/// </summary>
	/// <param name="request">The L7 service request.</param>
	/// <param name="maxPacketSize">Maximum payload size per packet.</param>
	/// <returns>The list of encoded frame byte arrays.</returns>
	public List<byte[]> Encode(ServiceRequest request, int maxPacketSize = PsemConstants.DefaultMaxPacketSize)
	{
		var frames = new List<byte[]>();
		var payload = new byte[request.EncodedLength];
		request.Encode(payload);

		var maxDataSize = maxPacketSize - PsemFrame.OverheadSize;

		if (payload.Length <= maxDataSize)
			frames.Add(EncodeSingleFrame(payload));
		else
			frames.AddRange(EncodeMultiFrames(payload, maxDataSize));

		return frames;
	}

	private byte[] EncodeSingleFrame(byte[] payload)
	{
		ControlFlags flags = ControlFlags.SinglePacket;
		if (_toggleBit)
			flags |= ControlFlags.ToggleBit;
		_toggleBit = !_toggleBit;

		var control = new ControlByte(flags, 0);
		var frame = new PsemFrame
		{
			Control = control,
			Sequence = 0,
			Data = payload
		};

		var buffer = new byte[frame.TotalLength];
		frame.Encode(buffer);

		Log.EncodedSingleFrame(_logger, buffer.Length);
		return buffer;
	}

	private List<byte[]> EncodeMultiFrames(byte[] payload, int maxDataSize)
	{
		var frames = new List<byte[]>();
		var totalPackets = (payload.Length + maxDataSize - 1) / maxDataSize;
		_sequenceNumber = 0;

		for (var i = 0; i < totalPackets; i++)
		{
			var offset = i * maxDataSize;
			var length = Math.Min(maxDataSize, payload.Length - offset);
			Memory<byte> chunk = payload.AsMemory(offset, length);

			var isFirst = i == 0;
			var isLast = i == totalPackets - 1;

			ControlFlags flags = ControlFlags.MultiPacket;
			if (_toggleBit)
				flags |= ControlFlags.ToggleBit;
			if (isLast)
				flags = ControlFlags.SinglePacket | (flags & ControlFlags.ToggleBit);

			_toggleBit = !_toggleBit;

			var control = new ControlByte(flags, _sequenceNumber++);
			var frame = new PsemFrame
			{
				Control = control,
				Sequence = (byte)(isFirst ? totalPackets - 1 : 0),
				Data = chunk
			};

			var buffer = new byte[frame.TotalLength];
			frame.Encode(buffer);
			frames.Add(buffer);
		}

		Log.EncodedMultiFrames(_logger, frames.Count);
		return frames;
	}

	#endregion

	#region Decoding

	/// <summary>
	///     Reads and decodes a complete PSEM response (including multi-packet reassembly) from a transport.
	/// </summary>
	/// <param name="transport">The transport to read from.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>The reassembled L7 response payload, or an error.</returns>
	public async ValueTask<Result<byte[]>> ReadResponseAsync(ITransport transport,
		CancellationToken cancellationToken = default)
	{
		var buffer = ArrayPool<byte>.Shared.Rent(4096);
		try
		{
			var assembledData = new List<byte>();
			var expectMore = true;
			var expectedSequenceCount = -1;
			var receivedSequences = 0;

			while (expectMore)
			{
				Result<int> receiveResult = await transport.ReceiveAsync(buffer, cancellationToken);
				if (receiveResult.IsFailure)
					return receiveResult.Error;

				var bytesRead = receiveResult.Value;
				if (bytesRead == 0)
					return PsemError.Transport("Connection closed during receive");

				// Check for single-byte control responses
				if (bytesRead == 1)
					return buffer[0] switch
					{
						PsemFrame.Nak => PsemError.Protocol(ResponseCode.Error),
						PsemFrame.Can => PsemError.Transport("Received CAN — session cancelled"),
						_ => new[] { buffer[0] }
					};

				Span<byte> frameData = buffer.AsSpan(0, bytesRead);
				Result<PsemFrame> frameResult = PsemFrame.Decode(frameData);
				if (frameResult.IsFailure)
				{
					await transport.SendControlAsync(PsemFrame.Nak, cancellationToken);
					return frameResult.Error;
				}

				PsemFrame frame = frameResult.Value;

				// Track expected sequence count from the first multi-packet frame
				if (frame.Control.IsMultiPacket && expectedSequenceCount < 0)
					expectedSequenceCount = frame.Sequence + 1; // First frame's Sequence = totalPackets - 1

				receivedSequences++;
				Log.ReceivedFrame(_logger, frame.Control.SequenceNumber, expectedSequenceCount);

				// Send ACK for valid frame
				await transport.SendControlAsync(PsemFrame.Ack, cancellationToken);

				// List.AddRange requires IEnumerable<T>, so .ToArray() is needed here
				assembledData.AddRange(frame.Data.ToArray());

				// Check if more packets expected
				expectMore = frame.Control.IsMultiPacket;
			}

			Log.ReceivedResponse(_logger, assembledData.Count);
			return assembledData.ToArray();
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
	}

	/// <summary>
	///     Resets the codec sequencing state (for new sessions).
	/// </summary>
	public void Reset()
	{
		_toggleBit = false;
		_sequenceNumber = 0;
	}

	#endregion
}
