using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;
using SharpMeter.Client.Framing;
using SharpMeter.Core;
using SharpMeter.Core.Models;
using SharpMeter.Core.Protocol;
using SharpMeter.Transport;

namespace SharpMeter.Client.Services;

/// <summary>
///     Provides PSEM table read and write operations.
/// </summary>
internal sealed partial class TableService(ITransport transport, FrameCodec codec, ILogger logger)
{
	#region Internal Helpers

	internal async ValueTask<Result<byte[]>> SendAndReceiveAsync(ServiceRequest request,
		CancellationToken cancellationToken)
	{
		List<byte[]> frames = codec.Encode(request);
		foreach (var frame in frames)
		{
			Result<bool> sendResult = await transport.SendAsync(frame, cancellationToken);
			if (sendResult.IsFailure)
				return sendResult.Error;
		}

		return await codec.ReadResponseAsync(transport, cancellationToken);
	}

	#endregion

	#region Log Messages

	private static partial class Log
	{
		[LoggerMessage(Level = LogLevel.Debug, Message = "Reading full table {TableId}")]
		public static partial void ReadingFullTable(ILogger logger, ushort tableId);

		[LoggerMessage(Level = LogLevel.Debug, Message = "Reading table {TableId} offset={Offset} count={Count}")]
		public static partial void ReadingTableOffset(ILogger logger, ushort tableId, int offset, ushort count);

		[LoggerMessage(Level = LogLevel.Debug, Message = "Writing full table {TableId} [{Length} bytes]")]
		public static partial void WritingFullTable(ILogger logger, ushort tableId, int length);

		[LoggerMessage(Level = LogLevel.Debug, Message = "Writing table {TableId} offset={Offset} [{Length} bytes]")]
		public static partial void WritingTableOffset(ILogger logger, ushort tableId, int offset, int length);

		[LoggerMessage(Level = LogLevel.Debug, Message = "Table {TableId} read: {Length} bytes")]
		public static partial void TableReadComplete(ILogger logger, ushort tableId, int length);
	}

	#endregion

	#region Read Operations

	/// <summary>Reads a complete table.</summary>
	public async ValueTask<Result<TableData>> ReadFullAsync(ushort tableId,
		CancellationToken cancellationToken = default)
	{
		Log.ReadingFullTable(logger, tableId);
		var request = ServiceRequest.ReadFull(tableId);
		return await SendTableRequestAsync(tableId, request, cancellationToken);
	}

	/// <summary>Reads a partial table at a given offset.</summary>
	public async ValueTask<Result<TableData>> ReadOffsetAsync(ushort tableId, int offset, ushort count,
		CancellationToken cancellationToken = default)
	{
		Log.ReadingTableOffset(logger, tableId, offset, count);
		var request = ServiceRequest.ReadOffset(tableId, offset, count);
		return await SendTableRequestAsync(tableId, request, cancellationToken);
	}

	/// <summary>Streams a large table read as an async enumerable of chunks.</summary>
	public async IAsyncEnumerable<Result<TableData>> StreamReadAsync(
		ushort tableId, ushort chunkSize, int totalSize,
		[EnumeratorCancellation] CancellationToken cancellationToken = default)
	{
		var offset = 0;
		while (offset < totalSize)
		{
			var remaining = totalSize - offset;
			var readSize = (ushort)Math.Min(chunkSize, remaining);

			Result<TableData> result = await ReadOffsetAsync(tableId, offset, readSize, cancellationToken);
			yield return result;

			if (result.IsFailure)
				yield break;

			offset += readSize;
		}
	}

	#endregion

	#region Write Operations

	/// <summary>Writes a complete table.</summary>
	public async ValueTask<Result<bool>> WriteFullAsync(ushort tableId, ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default)
	{
		Log.WritingFullTable(logger, tableId, data.Length);
		var request = ServiceRequest.WriteFull(tableId, data.Span);
		return await SendWriteRequestAsync(request, cancellationToken);
	}

	/// <summary>Writes at a specific offset within a table.</summary>
	public async ValueTask<Result<bool>> WriteOffsetAsync(ushort tableId, int offset, ReadOnlyMemory<byte> data,
		CancellationToken cancellationToken = default)
	{
		Log.WritingTableOffset(logger, tableId, offset, data.Length);
		var request = ServiceRequest.WriteOffset(tableId, offset, data.Span);
		return await SendWriteRequestAsync(request, cancellationToken);
	}

	#endregion

	#region Private Methods

	private async ValueTask<Result<TableData>> SendTableRequestAsync(ushort tableId, ServiceRequest request,
		CancellationToken cancellationToken)
	{
		Result<byte[]> result = await SendAndReceiveAsync(request, cancellationToken);
		if (result.IsFailure)
			return result.Error;

		var responseData = result.Value;
		Result<ServiceResponse> response = ServiceResponse.Decode(responseData);
		if (response.IsFailure)
			return response.Error;

		if (!response.Value.IsOk)
			return PsemError.Protocol(response.Value.Code);

		Log.TableReadComplete(logger, tableId, response.Value.Data.Length);
		return new TableData(tableId, response.Value.Data);
	}

	private async ValueTask<Result<bool>> SendWriteRequestAsync(ServiceRequest request,
		CancellationToken cancellationToken)
	{
		Result<byte[]> result = await SendAndReceiveAsync(request, cancellationToken);
		if (result.IsFailure)
			return result.Error;

		var responseData = result.Value;
		Result<ServiceResponse> response = ServiceResponse.Decode(responseData);
		if (response.IsFailure)
			return response.Error;

		if (!response.Value.IsOk)
			return PsemError.Protocol(response.Value.Code);

		return true;
	}

	#endregion
}
