// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;

namespace RequestConverter;

/// <summary>
/// A request could not be converted, and the converter can name the class of the failure. A subclass exists only
/// where a failure class has details beyond the message.
/// </summary>
public class ConversionException : Exception
{
	public ConversionException(ErrorCode code, string message, Exception? innerException = null)
		: base(message, innerException) =>
		Code = code;

	/// <summary>The class of the failure.</summary>
	public ErrorCode Code { get; }
}
