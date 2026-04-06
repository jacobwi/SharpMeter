using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Protocol;

/// <summary>
///     ANSI C12.18 baud rate identifiers for serial communication negotiation.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
[SuppressMessage("Design", "CA1008:Enums should have zero value",
	Justification = "Protocol-defined values; 0x00 is not a valid baud rate identifier.")]
public enum BaudRate : byte
{
	/// <summary>300 baud.</summary>
	Baud300 = 0x01,

	/// <summary>600 baud.</summary>
	Baud600 = 0x02,

	/// <summary>1200 baud.</summary>
	Baud1200 = 0x03,

	/// <summary>2400 baud.</summary>
	Baud2400 = 0x04,

	/// <summary>4800 baud.</summary>
	Baud4800 = 0x05,

	/// <summary>9600 baud (default).</summary>
	Baud9600 = 0x06,

	/// <summary>14400 baud.</summary>
	Baud14400 = 0x07,

	/// <summary>19200 baud.</summary>
	Baud19200 = 0x08,

	/// <summary>28800 baud.</summary>
	Baud28800 = 0x09,

	/// <summary>38400 baud.</summary>
	Baud38400 = 0x0A
}

/// <summary>
///     Extension methods for <see cref="BaudRate" />.
/// </summary>
public static class BaudRateExtensions
{
	/// <summary>Converts a <see cref="BaudRate" /> to its integer baud rate value.</summary>
	public static int ToRate(this BaudRate baudRate) => baudRate switch
	{
		BaudRate.Baud300 => 300,
		BaudRate.Baud600 => 600,
		BaudRate.Baud1200 => 1200,
		BaudRate.Baud2400 => 2400,
		BaudRate.Baud4800 => 4800,
		BaudRate.Baud9600 => 9600,
		BaudRate.Baud14400 => 14400,
		BaudRate.Baud19200 => 19200,
		BaudRate.Baud28800 => 28800,
		BaudRate.Baud38400 => 38400,
		_ => throw new ArgumentOutOfRangeException(nameof(baudRate))
	};
}
