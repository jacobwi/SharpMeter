using Microsoft.Extensions.Logging;
using SharpMeter.Client.Framing;
using SharpMeter.Core;
using SharpMeter.Core.Protocol;
using SharpMeter.Transport;

namespace SharpMeter.Client.Services;

/// <summary>
///     Handles PSEM session lifecycle: identify, negotiate, logon, security, logoff, terminate.
/// </summary>
internal sealed partial class SessionService(ITransport transport, FrameCodec codec, ILogger logger)
{
	#region Private Methods

	private async ValueTask<Result<bool>> SendAndExpectAckAsync(ServiceRequest request,
		CancellationToken cancellationToken)
	{
		List<byte[]> frames = codec.Encode(request);

		foreach (var frame in frames)
		{
			Result<bool> sendResult = await transport.SendAsync(frame, cancellationToken);
			if (sendResult.IsFailure)
				return sendResult.Error;
		}

		Result<byte[]> responseResult = await codec.ReadResponseAsync(transport, cancellationToken);
		if (responseResult.IsFailure)
			return responseResult.Error;

		var responseData = responseResult.Value;
		if (responseData.Length >= 1)
		{
			Result<ServiceResponse> response = ServiceResponse.Decode(responseData);
			if (response.IsFailure)
				return response.Error;

			if (!response.Value.IsOk)
				return PsemError.Protocol(response.Value.Code);
		}

		return true;
	}

	#endregion

	#region Log Messages

	private static partial class Log
	{
		[LoggerMessage(Level = LogLevel.Debug, Message = "Sending {RequestName} request")]
		public static partial void SendingRequest(ILogger logger, string requestName);

		[LoggerMessage(Level = LogLevel.Debug,
			Message = "Sending Negotiate request (maxPacket={MaxPacket}, maxPackets={MaxPackets}, baudRates={Count})")]
		public static partial void SendingNegotiate(ILogger logger, ushort maxPacket, int maxPackets, int count);

		[LoggerMessage(Level = LogLevel.Debug,
			Message = "Sending Logon request (userId={UserId}, userName={UserName})")]
		public static partial void SendingLogon(ILogger logger, ushort userId, string userName);
	}

	#endregion

	#region Public Methods

	/// <summary>Sends an Identify request and waits for ACK.</summary>
	public async ValueTask<Result<bool>> IdentifyAsync(CancellationToken cancellationToken = default)
	{
		Log.SendingRequest(logger, "Identify");
		return await SendAndExpectAckAsync(ServiceRequest.Identify(), cancellationToken);
	}

	/// <summary>Sends a Negotiate request with baud rate and packet size parameters.</summary>
	public async ValueTask<Result<bool>> NegotiateAsync(
		ushort maxPacketSize, int maxPackets, BaudRate[] baudRates, CancellationToken cancellationToken = default)
	{
		Log.SendingNegotiate(logger, maxPacketSize, maxPackets, baudRates.Length);
		var request = ServiceRequest.Negotiate(maxPacketSize, (byte)maxPackets, baudRates);
		return await SendAndExpectAckAsync(request, cancellationToken);
	}

	/// <summary>Sends a Logon request.</summary>
	public async ValueTask<Result<bool>> LogonAsync(ushort userId, string userName,
		CancellationToken cancellationToken = default)
	{
		Log.SendingLogon(logger, userId, userName);
		return await SendAndExpectAckAsync(ServiceRequest.Logon(userId, userName), cancellationToken);
	}

	/// <summary>Sends a Security (password) request.</summary>
	public async ValueTask<Result<bool>> SecurityAsync(ReadOnlyMemory<byte> password,
		CancellationToken cancellationToken = default)
	{
		Log.SendingRequest(logger, "Security");
		return await SendAndExpectAckAsync(ServiceRequest.Security(password.Span), cancellationToken);
	}

	/// <summary>Sends a Logoff request.</summary>
	public async ValueTask<Result<bool>> LogoffAsync(CancellationToken cancellationToken = default)
	{
		Log.SendingRequest(logger, "Logoff");
		return await SendAndExpectAckAsync(ServiceRequest.Logoff(), cancellationToken);
	}

	/// <summary>Sends a Terminate request.</summary>
	public async ValueTask<Result<bool>> TerminateAsync(CancellationToken cancellationToken = default)
	{
		Log.SendingRequest(logger, "Terminate");
		return await SendAndExpectAckAsync(ServiceRequest.Terminate(), cancellationToken);
	}

	/// <summary>Sends a Wait (keep-alive) request.</summary>
	public async ValueTask<Result<bool>> WaitAsync(CancellationToken cancellationToken = default)
	{
		Log.SendingRequest(logger, "Wait");
		return await SendAndExpectAckAsync(ServiceRequest.Wait(), cancellationToken);
	}

	#endregion
}
