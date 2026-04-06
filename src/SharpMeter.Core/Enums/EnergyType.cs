using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Energy measurement types for test pulse configuration.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum EnergyType : byte
{
	/// <summary>Active energy (kWh).</summary>
	Energy = 0,

	/// <summary>Reactive energy (kVArh).</summary>
	Quadergy = 1,

	/// <summary>Apparent energy VA·h.</summary>
	ApparentVah = 2,

	/// <summary>Phasor apparent VA·h.</summary>
	PhasorApparentVah = 3,

	/// <summary>Arithmetic apparent VA·h.</summary>
	ArithmeticApparentVah = 4
}
