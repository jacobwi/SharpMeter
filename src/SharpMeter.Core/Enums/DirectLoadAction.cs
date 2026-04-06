using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Direct load control actions (SP 21).
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum DirectLoadAction : byte
{
	/// <summary>Remote disconnect.</summary>
	RemoteDisconnect = 0,

	/// <summary>Enhanced consumer portal.</summary>
	Ecp = 1,

	/// <summary>Direct load profile.</summary>
	Dlp = 2,

	/// <summary>Pre-payment metering.</summary>
	Ppm = 3,

	/// <summary>Lockout mode.</summary>
	Lockout = 4,

	/// <summary>Lockout with remote disconnect.</summary>
	LockoutRemoteDisconnect = 5,

	/// <summary>Manual remote disconnect.</summary>
	RemoteDisconnectManual = 6
}
