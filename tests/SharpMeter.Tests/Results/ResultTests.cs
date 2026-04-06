using System.Globalization;
using SharpMeter.Core;
using SharpMeter.Core.Protocol;
using Xunit;

namespace SharpMeter.Tests.Results;

/// <summary>
///     Tests for the Result discriminated union type.
/// </summary>
public sealed class ResultTests
{
	#region Success Tests

	[Fact]
	public void Success_IsSuccess_ReturnsTrue()
	{
		var result = Result<int>.Success(42);
		Assert.True(result.IsSuccess);
		Assert.False(result.IsFailure);
		Assert.Equal(42, result.Value);
	}

	[Fact]
	public void Success_ImplicitConversion_Works()
	{
		Result<string> result = "hello";
		Assert.True(result.IsSuccess);
		Assert.Equal("hello", result.Value);
	}

	[Fact]
	public void Success_AccessError_Throws()
	{
		var result = Result<int>.Success(42);
		Assert.Throws<InvalidOperationException>(() => result.Error);
	}

	#endregion

	#region Failure Tests

	[Fact]
	public void Failure_IsFailure_ReturnsTrue()
	{
		var error = PsemError.Timeout("test");
		var result = Result<int>.Failure(error);
		Assert.True(result.IsFailure);
		Assert.False(result.IsSuccess);
		Assert.Equal(error, result.Error);
	}

	[Fact]
	public void Failure_ImplicitConversion_Works()
	{
		var error = PsemError.Transport("connection lost");
		Result<int> result = error;
		Assert.True(result.IsFailure);
		Assert.Equal(PsemErrorCode.TransportError, result.Error.Code);
	}

	[Fact]
	public void Failure_AccessValue_Throws()
	{
		var result = Result<int>.Failure(PsemError.Timeout("test"));
		Assert.Throws<InvalidOperationException>(() => result.Value);
	}

	#endregion

	#region Match Tests

	[Fact]
	public void Match_OnSuccess_InvokesSuccessFunc()
	{
		var result = Result<int>.Success(42);
		var output = result.Match(
			v => $"value={v}",
			e => $"error={e.Code}");
		Assert.Equal("value=42", output);
	}

	[Fact]
	public void Match_OnFailure_InvokesFailureFunc()
	{
		var result = Result<int>.Failure(PsemError.Timeout("test"));
		var output = result.Match(
			v => $"value={v}",
			e => $"error={e.Code}");
		Assert.Equal("error=Timeout", output);
	}

	#endregion

	#region Map/Bind Tests

	[Fact]
	public void Map_OnSuccess_TransformsValue()
	{
		var result = Result<int>.Success(42);
		Result<string> mapped = result.Map(v => v.ToString(CultureInfo.InvariantCulture));
		Assert.True(mapped.IsSuccess);
		Assert.Equal("42", mapped.Value);
	}

	[Fact]
	public void Map_OnFailure_PropagatesError()
	{
		var error = PsemError.Timeout("test");
		var result = Result<int>.Failure(error);
		Result<string> mapped = result.Map(v => v.ToString(CultureInfo.InvariantCulture));
		Assert.True(mapped.IsFailure);
		Assert.Equal(error, mapped.Error);
	}

	[Fact]
	public void Bind_OnSuccess_ChainsResults()
	{
		var result = Result<int>.Success(42);
		Result<string> bound = result.Bind(v => Result<string>.Success($"val={v}"));
		Assert.True(bound.IsSuccess);
		Assert.Equal("val=42", bound.Value);
	}

	[Fact]
	public void Bind_OnFailure_PropagatesError()
	{
		var error = PsemError.Timeout("test");
		var result = Result<int>.Failure(error);
		Result<string> bound = result.Bind(v => Result<string>.Success($"val={v}"));
		Assert.True(bound.IsFailure);
	}

	#endregion

	#region Error Factory Tests

	[Fact]
	public void PsemError_CrcMismatch_ContainsExpectedValues()
	{
		var error = PsemError.CrcMismatch(0x1234, 0x5678);
		Assert.Equal(PsemErrorCode.CrcMismatch, error.Code);
		Assert.Contains("0x1234", error.Message);
		Assert.Contains("0x5678", error.Message);
	}

	[Fact]
	public void PsemError_Protocol_IncludesResponseCode()
	{
		var error = PsemError.Protocol(ResponseCode.InsufficientSecurityClearance);
		Assert.Equal(PsemErrorCode.ProtocolError, error.Code);
		Assert.Equal(ResponseCode.InsufficientSecurityClearance, error.ResponseCode);
	}

	#endregion
}
