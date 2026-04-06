using SharpMeter.Core.Enums;

namespace SharpMeter.Core.Models;

/// <summary>
///     Aggregated meter identification and configuration information.
/// </summary>
public sealed class MeterInfo
{
	#region Identity

	/// <summary>Gets or sets the manufacturer serial number.</summary>
	public string SerialNumber { get; set; } = string.Empty;

	/// <summary>Gets or sets the manufacturer name.</summary>
	public string Manufacturer { get; set; } = string.Empty;

	/// <summary>Gets or sets the meter model string from ST1.</summary>
	public string ModelString { get; set; } = string.Empty;

	/// <summary>Gets or sets the firmware version numbers [major, minor, build, patch].</summary>
	public IReadOnlyList<int> FirmwareVersion { get; set; } = [0, 0, 0, 0];

	/// <summary>Gets or sets the hardware version number.</summary>
	public byte HardwareVersion { get; set; }

	/// <summary>Gets or sets the hardware revision number.</summary>
	public byte HardwareRevision { get; set; }

	#endregion

	#region Classification

	/// <summary>Gets or sets the meter model type.</summary>
	public MeterModel Model { get; set; } = MeterModel.Generic;

	/// <summary>Gets or sets the meter operating mode.</summary>
	public MeterMode Mode { get; set; } = MeterMode.DemandOnly;

	/// <summary>Gets or sets the target utility type.</summary>
	public MeterTarget Target { get; set; } = MeterTarget.Electric;

	/// <summary>Gets or sets the AMI device type.</summary>
	public AmiDevice AmiDevice { get; set; } = AmiDevice.None;

	/// <summary>Gets or sets the current access level.</summary>
	public AccessLevel AccessLevel { get; set; } = AccessLevel.NoAccess;

	#endregion

	#region Status

	/// <summary>Gets or sets the active softswitch upgrades.</summary>
	public SoftswitchUpgrade Upgrades { get; set; } = SoftswitchUpgrade.None;

	/// <summary>Gets or sets whether the meter has a disconnect relay.</summary>
	public bool HasRelay { get; set; }

	/// <summary>Gets or sets whether the meter is in calibration mode.</summary>
	public bool IsCalibration { get; set; }

	/// <summary>Gets or sets whether the meter is magnetically immune.</summary>
	public bool IsMagImmune { get; set; }

	#endregion

	#region Tables

	/// <summary>Gets the list of available standard table IDs.</summary>
	public IList<ushort> AvailableStandardTables { get; } = [];

	/// <summary>Gets the list of available manufacturing table IDs.</summary>
	public IList<ushort> AvailableManufacturingTables { get; } = [];

	#endregion
}
