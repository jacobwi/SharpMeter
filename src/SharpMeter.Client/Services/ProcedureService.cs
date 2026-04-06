using Microsoft.Extensions.Logging;
using SharpMeter.Core;
using SharpMeter.Core.Enums;
using SharpMeter.Core.Models;
using SharpMeter.Core.Protocol;

namespace SharpMeter.Client.Services;

/// <summary>
///     Executes PSEM procedures by writing to the procedure initiation table (ST7)
///     and reading results from the procedure response table (ST8).
/// </summary>
internal sealed partial class ProcedureService(TableService tables, ILogger logger)
{
	#region Public Methods

	/// <summary>
	///     Executes a procedure by writing to ST7 and reading the response from ST8.
	/// </summary>
	/// <param name="procedureId">The procedure ID (0-2047).</param>
	/// <param name="isManufacturer">Whether this is a manufacturer procedure (adds 2048 offset).</param>
	/// <param name="parameters">The procedure parameter bytes.</param>
	/// <param name="cancellationToken">Cancellation token.</param>
	/// <returns>The procedure result code.</returns>
	public async ValueTask<Result<ProcedureResult>> ExecuteAsync(
		ushort procedureId,
		bool isManufacturer,
		ReadOnlyMemory<byte> parameters = default,
		CancellationToken cancellationToken = default)
	{
		// Procedure IDs are 12-bit (0-2047)
		if (procedureId >= PsemConstants.ManufacturingTableOffset)
			return PsemError.Framing($"Procedure ID {procedureId} exceeds 12-bit maximum (0-2047)");

		var actualId = isManufacturer
			? (ushort)(procedureId + PsemConstants.ManufacturingTableOffset)
			: procedureId;

		var prefix = isManufacturer ? "MP" : "SP";
		Log.ExecutingProcedure(logger, prefix, procedureId, parameters.Length);

		// Build procedure data: 2-byte procedure ID (12-bit ID + flags) + parameters
		var procData = new byte[2 + parameters.Length];
		procData[0] = (byte)((actualId >> 8) & 0x0F); // Upper 4 bits of 12-bit ID
		procData[1] = (byte)(actualId & 0xFF); // Lower 8 bits

		if (parameters.Length > 0)
			parameters.Span.CopyTo(procData.AsSpan(2));

		// Write to ST7 (procedure initiation table)
		Result<bool> writeResult =
			await tables.WriteFullAsync(PsemConstants.ProcedureInitiationTable, procData, cancellationToken);
		if (writeResult.IsFailure)
			return writeResult.Error;

		// Read from ST8 (procedure response table)
		Result<TableData> readResult =
			await tables.ReadFullAsync(PsemConstants.ProcedureResponseTable, cancellationToken);
		if (readResult.IsFailure)
			return readResult.Error;

		ReadOnlySpan<byte> responseData = readResult.Value.Data.Span;
		if (responseData.Length < 4)
			return PsemError.Framing($"Procedure response too short: {responseData.Length} bytes");

		// Result code is at byte index 3
		var resultCode = (ProcedureResult)responseData[3];
		Log.ProcedureResult(logger, prefix, procedureId, resultCode);

		return resultCode;
	}

	#endregion

	#region Log Messages

	private static partial class Log
	{
		[LoggerMessage(Level = LogLevel.Debug, Message = "Executing {Prefix} {Id} with {ParamLen} parameter bytes")]
		public static partial void ExecutingProcedure(ILogger logger, string prefix, ushort id, int paramLen);

		[LoggerMessage(Level = LogLevel.Debug, Message = "{Prefix} {Id} result: {Result}")]
		public static partial void ProcedureResult(ILogger logger, string prefix, ushort id, ProcedureResult result);
	}

	#endregion
}
