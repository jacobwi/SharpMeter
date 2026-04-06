namespace SharpMeter.Transport;

/// <summary>
///     Configuration options for transport connections.
/// </summary>
public sealed class TransportOptions
{
	#region Serial Options

	/// <summary>Gets or sets the serial port name (e.g., "COM3").</summary>
	public string PortName { get; set; } = "COM1";

	/// <summary>Gets or sets the baud rate for serial communication.</summary>
	public int BaudRate { get; set; } = 9600;

	/// <summary>Gets or sets the data bits for serial communication.</summary>
	public int DataBits { get; set; } = 8;

	#endregion

	#region TCP Options

	/// <summary>Gets or sets the TCP host address.</summary>
	public string Host { get; set; } = "127.0.0.1";

	/// <summary>Gets or sets the TCP port number.</summary>
	public int Port { get; set; } = 1153;

	#endregion

	#region Common Options

	/// <summary>Gets or sets the read timeout in milliseconds.</summary>
	public int ReadTimeoutMs { get; set; } = 5000;

	/// <summary>Gets or sets the write timeout in milliseconds.</summary>
	public int WriteTimeoutMs { get; set; } = 5000;

	/// <summary>Gets or sets the receive buffer size in bytes.</summary>
	public int ReceiveBufferSize { get; set; } = 4096;

	#endregion
}
