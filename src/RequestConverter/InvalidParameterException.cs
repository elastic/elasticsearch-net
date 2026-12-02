// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;

namespace RequestConverter;

/// <summary>
/// A path or query parameter does not fit the endpoint: its value does not parse, or the endpoint has no path
/// parameter of that name.
/// </summary>
public sealed class InvalidParameterException : ConversionException
{
	public InvalidParameterException(string name, string message, Exception? innerException = null)
		: base(ErrorCode.InvalidParameter, message, innerException) =>
		Name = name;

	/// <summary>The name of the parameter.</summary>
	public string Name { get; }
}
