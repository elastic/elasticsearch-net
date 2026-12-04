// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Text.Json;

namespace RequestConverter;

/// <summary>
/// The request body does not fit the endpoint. The location properties point at the offending JSON when the
/// deserializer reported one.
/// </summary>
public sealed class InvalidBodyException : ConversionException
{
	public InvalidBodyException(string message, Exception? innerException = null)
		: base(ErrorCode.InvalidBody, message, innerException)
	{
	}

	public InvalidBodyException(JsonException exception)
		: base(ErrorCode.InvalidBody, exception.Message, exception)
	{
		Path = exception.Path;
		LineNumber = exception.LineNumber;
		BytePositionInLine = exception.BytePositionInLine;
	}

	/// <summary>The JSON path of the offending value.</summary>
	public string? Path { get; }

	/// <summary>The zero-based line of the offending value.</summary>
	public long? LineNumber { get; }

	/// <summary>The zero-based byte position of the offending value in its line.</summary>
	public long? BytePositionInLine { get; }
}
