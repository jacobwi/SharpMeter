using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Dlms.Enums;

/// <summary>
///     DLMS APDU (Application Protocol Data Unit) tag identifiers.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
[SuppressMessage("Design", "CA1008:Enums should have zero value",
	Justification = "Protocol enum where 0 is not a valid APDU tag.")]
public enum DlmsApduTag : byte
{
	/// <summary>Application Association Request (AARQ).</summary>
	Aarq = 0x60,

	/// <summary>Application Association Response (AARE).</summary>
	Aare = 0x61,

	/// <summary>Release Request (RLRQ).</summary>
	Rlrq = 0x62,

	/// <summary>Release Response (RLRE).</summary>
	Rlre = 0x63,

	/// <summary>GET request.</summary>
	GetRequest = 0xC0,

	/// <summary>SET request.</summary>
	SetRequest = 0xC1,

	/// <summary>EVENT NOTIFICATION request.</summary>
	EventNotificationRequest = 0xC2,

	/// <summary>ACTION request.</summary>
	ActionRequest = 0xC3,

	/// <summary>GET response.</summary>
	GetResponse = 0xC4,

	/// <summary>SET response.</summary>
	SetResponse = 0xC5,

	/// <summary>ACTION response.</summary>
	ActionResponse = 0xC7,

	/// <summary>GLO GET request (ciphered).</summary>
	GloGetRequest = 0xC8,

	/// <summary>GLO SET request (ciphered).</summary>
	GloSetRequest = 0xC9,

	/// <summary>GLO ACTION request (ciphered).</summary>
	GloActionRequest = 0xCB,

	/// <summary>GLO GET response (ciphered).</summary>
	GloGetResponse = 0xCC,

	/// <summary>GLO SET response (ciphered).</summary>
	GloSetResponse = 0xCD,

	/// <summary>GLO ACTION response (ciphered).</summary>
	GloActionResponse = 0xCF,

	/// <summary>Exception response.</summary>
	ExceptionResponse = 0xD8
}

/// <summary>
///     DLMS GET request sub-types.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
[SuppressMessage("Design", "CA1008:Enums should have zero value",
	Justification = "Protocol enum where 0 is not a valid request type.")]
public enum GetRequestType : byte
{
	/// <summary>Normal GET request — single attribute read.</summary>
	Normal = 1,

	/// <summary>GET with next block — block transfer continuation.</summary>
	Next = 2,

	/// <summary>GET with list — multiple attribute read.</summary>
	WithList = 3
}

/// <summary>
///     DLMS SET request sub-types.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
[SuppressMessage("Design", "CA1008:Enums should have zero value",
	Justification = "Protocol enum where 0 is not a valid request type.")]
public enum SetRequestType : byte
{
	/// <summary>Normal SET request — single attribute write.</summary>
	Normal = 1,

	/// <summary>SET with first data block.</summary>
	WithFirstDataBlock = 2,

	/// <summary>SET with data block — block transfer continuation.</summary>
	WithDataBlock = 3,

	/// <summary>SET with list — multiple attribute write.</summary>
	WithList = 4
}

/// <summary>
///     DLMS ACTION request sub-types.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
[SuppressMessage("Design", "CA1008:Enums should have zero value",
	Justification = "Protocol enum where 0 is not a valid request type.")]
public enum ActionRequestType : byte
{
	/// <summary>Normal ACTION request.</summary>
	Normal = 1,

	/// <summary>ACTION with next block.</summary>
	NextBlock = 2,

	/// <summary>ACTION with list.</summary>
	WithList = 3,

	/// <summary>ACTION with first block.</summary>
	WithFirstBlock = 4,

	/// <summary>ACTION with list and first block.</summary>
	WithListAndFirstBlock = 5,

	/// <summary>ACTION with block.</summary>
	WithBlock = 6
}

/// <summary>
///     DLMS data access result codes.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
public enum DataAccessResult : byte
{
	/// <summary>Operation succeeded.</summary>
	Success = 0,

	/// <summary>Hardware fault.</summary>
	HardwareFault = 1,

	/// <summary>Temporary failure.</summary>
	TemporaryFailure = 2,

	/// <summary>Read/write denied.</summary>
	ReadWriteDenied = 3,

	/// <summary>Object undefined.</summary>
	ObjectUndefined = 4,

	/// <summary>Object class inconsistent.</summary>
	ObjectClassInconsistent = 9,

	/// <summary>Object unavailable.</summary>
	ObjectUnavailable = 11,

	/// <summary>Type unmatched.</summary>
	TypeUnmatched = 12,

	/// <summary>Scope of access violated.</summary>
	ScopeOfAccessViolated = 13,

	/// <summary>Data block unavailable.</summary>
	DataBlockUnavailable = 14,

	/// <summary>Long GET/SET aborted.</summary>
	LongGetSetAborted = 15,

	/// <summary>No long GET/SET in progress.</summary>
	NoLongGetSetInProgress = 16,

	/// <summary>Block number not found.</summary>
	BlockNumberNotFound = 17,

	/// <summary>Other reason.</summary>
	OtherReason = 250
}

/// <summary>
///     DLMS/COSEM authentication mechanism identifiers.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte-sized values.")]
public enum AuthenticationMechanism : byte
{
	/// <summary>No authentication (Lowest Level Security).</summary>
	None = 0,

	/// <summary>Low Level Security — password-based.</summary>
	LowLevelSecurity = 1,

	/// <summary>High Level Security — challenge-response.</summary>
	HighLevelSecurity = 2,

	/// <summary>High Level Security with MD5.</summary>
	HighLevelSecurityMd5 = 3,

	/// <summary>High Level Security with SHA-1.</summary>
	HighLevelSecuritySha1 = 4,

	/// <summary>High Level Security with GMAC.</summary>
	HighLevelSecurityGmac = 5,

	/// <summary>High Level Security with SHA-256.</summary>
	HighLevelSecuritySha256 = 6,

	/// <summary>High Level Security with ECDSA.</summary>
	HighLevelSecurityEcdsa = 7
}
