using System.Diagnostics.CodeAnalysis;

namespace SharpMeter.Core.Enums;

/// <summary>
///     Supported meter models.
/// </summary>
[SuppressMessage("Design", "CA1028:Enum storage should be Int32",
	Justification = "Wire protocol requires byte for binary serialization.")]
public enum MeterModel : byte
{
	/// <summary>Generic/unknown meter.</summary>
	Generic = 0,

	/// <summary>GE I-210 meter.</summary>
	I210 = 1,

	/// <summary>GE I-210+ meter.</summary>
	I210Plus = 2,

	/// <summary>GE I-210+C meter.</summary>
	I210PlusC = 5,

	/// <summary>GE kV meter.</summary>
	Kv = 10,

	/// <summary>GE kV2c EPS meter.</summary>
	Kv2cEps = 11,

	/// <summary>GE kV2c Gen5 meter.</summary>
	Kv2cGen5 = 12,

	/// <summary>SM-111 meter.</summary>
	Sm111 = 20,

	/// <summary>SM-112 meter.</summary>
	Sm112 = 21,

	/// <summary>SM-301 meter.</summary>
	Sm301 = 22
}
