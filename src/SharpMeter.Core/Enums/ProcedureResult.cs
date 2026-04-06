using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Result codes for PSEM procedure execution (read from ST8).
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum ProcedureResult : byte
{
	/// <summary>Procedure completed successfully.</summary>
	Completed = 0x00,

	/// <summary>Procedure accepted for asynchronous execution.</summary>
	Accepted = 0x01,

	/// <summary>Invalid procedure or parameters.</summary>
	InvalidParameter = 0x02,

	/// <summary>Conflicting state prevents execution.</summary>
	Conflict = 0x03,

	/// <summary>Procedure timed out.</summary>
	TimedOut = 0x04,

	/// <summary>Unauthorized — insufficient security clearance.</summary>
	Unauthorized = 0x05,

	/// <summary>Unknown response code.</summary>
	Unknown = 0x06
}
