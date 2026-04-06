namespace SharpMeter.Core.Protocol;

/// <summary>
///     Represents an error that occurred during PSEM communication.
/// </summary>
/// <param name="Code">The error code from the protocol or transport layer.</param>
/// <param name="Message">A human-readable error description.</param>
/// <param name="ResponseCode">The optional L7 response code from the meter.</param>
public readonly record struct PsemError(PsemErrorCode Code, string Message, ResponseCode? ResponseCode = null)
{
	#region Overrides

	/// <inheritdoc />
	public override string ToString() => ResponseCode.HasValue
		? $"[{Code}] {Message} (Response: {ResponseCode.Value})"
		: $"[{Code}] {Message}";

	#endregion

	#region Factory Methods

	/// <summary>Creates a transport-level error.</summary>
	public static PsemError Transport(string message) => new(PsemErrorCode.TransportError, message);

	/// <summary>Creates a CRC mismatch error.</summary>
	public static PsemError CrcMismatch(ushort expected, ushort actual) =>
		new(PsemErrorCode.CrcMismatch, $"CRC mismatch: expected 0x{expected:X4}, got 0x{actual:X4}");

	/// <summary>Creates a timeout error.</summary>
	public static PsemError Timeout(string operation) => new(PsemErrorCode.Timeout, $"Timeout during {operation}");

	/// <summary>Creates a protocol-level error from a meter response.</summary>
	public static PsemError Protocol(ResponseCode code) =>
		new(PsemErrorCode.ProtocolError, $"Meter returned {code}", code);

	/// <summary>Creates a framing error.</summary>
	public static PsemError Framing(string message) => new(PsemErrorCode.FramingError, message);

	/// <summary>Creates an invalid state error.</summary>
	public static PsemError InvalidState(string message) => new(PsemErrorCode.InvalidState, message);

	/// <summary>Creates a security/authentication error.</summary>
	public static PsemError SecurityFailure(string message) =>
		new(PsemErrorCode.SecurityFailure, message, Core.Protocol.ResponseCode.InsufficientSecurityClearance);

	#endregion
}
