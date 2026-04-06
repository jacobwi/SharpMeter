namespace SharpMeter.Client.Security;

/// <summary>
///     Implements the proprietary softswitch encryption algorithm used for meter feature licensing.
/// </summary>
internal static class SoftswitchCrypto
{
	#region Public Methods

	/// <summary>
	///     Computes the softswitch encryption key for the given serial number and encryption key.
	/// </summary>
	/// <param name="serialNumber">The meter serial number (16 bytes, null-padded).</param>
	/// <param name="encryptionKey">The 16-byte encryption key.</param>
	/// <returns>The 4-byte softswitch result.</returns>
	public static byte[] Compute(ReadOnlySpan<byte> serialNumber, ReadOnlySpan<byte> encryptionKey)
	{
		if (serialNumber.Length < 16)
			throw new ArgumentException("Serial number must be at least 16 bytes", nameof(serialNumber));
		if (encryptionKey.Length < 16)
			throw new ArgumentException("Encryption key must be at least 16 bytes", nameof(encryptionKey));

		var result = new byte[ResultLength];

		// XOR key with serial number at specific indices
		for (var iteration = 0; iteration < Iterations; iteration++)
		for (var i = 0; i < KeyIndices.Length; i++)
		{
			var idx = KeyIndices[i];
			if (idx < ResultLength)
			{
				var xorValue = (byte)(encryptionKey[i % 16] ^ serialNumber[i % 16]);
				var combined = (byte)((xorValue + MagicConstant) & 0xFF);

				// Rotate left 4 bits and right 4 bits, then combine
				var rotLeft = (byte)((combined << 4) | (combined >> 4));
				result[idx] ^= rotLeft;
			}
		}

		// Return last 4 bytes
		return result[^4..];
	}

	#endregion

	#region Constants

	private static ReadOnlySpan<int> KeyIndices => [0, 1, 2, 3, 9, 10, 13, 15, 16, 17, 18, 25, 27, 28, 29, 30];
	private const int Iterations = 330;
	private const int ResultLength = 33;
	private const byte MagicConstant = 77;

	#endregion
}
