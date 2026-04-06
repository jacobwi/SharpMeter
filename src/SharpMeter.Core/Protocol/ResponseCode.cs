using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Protocol;

/// <summary>
///     ANSI C12.18 Layer 7 response codes returned by the meter.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum ResponseCode : byte
{
	/// <summary>No error — operation succeeded.</summary>
	Ok = 0x00,

	/// <summary>Unspecified error.</summary>
	Error = 0x01,

	/// <summary>Service not supported by this meter.</summary>
	ServiceNotSupported = 0x02,

	/// <summary>Insufficient security clearance for the requested operation.</summary>
	InsufficientSecurityClearance = 0x03,

	/// <summary>Operation not possible in the current state.</summary>
	OperationNotPossible = 0x04,

	/// <summary>Inappropriate action requested.</summary>
	InappropriateAction = 0x05,

	/// <summary>Device is busy — retry later.</summary>
	DeviceBusy = 0x06,

	/// <summary>Data not ready yet.</summary>
	DataNotReady = 0x07,

	/// <summary>Data is locked — cannot access.</summary>
	DataLocked = 0x08,

	/// <summary>Renegotiate the session parameters.</summary>
	Renegotiate = 0x09,

	/// <summary>Invalid service sequence state.</summary>
	InvalidServiceSequenceState = 0x0A
}
