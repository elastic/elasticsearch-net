// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Text.Json.Serialization;

namespace RequestConverter;

/// <summary>
/// The class of a conversion failure. A host reads it to tell the classes apart without matching the message. The
/// JSON names are the <c>code</c> values of the WASM error response.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<ErrorCode>))]
public enum ErrorCode
{
	/// <summary>
	/// The body does not fit the endpoint: malformed JSON, a value of the wrong type, no JSON object, or no body where the
	/// endpoint requires one.
	/// </summary>
	[JsonStringEnumMemberName("invalid_body")]
	InvalidBody,

	/// <summary>
	/// A path or query parameter does not fit the endpoint: its value does not parse, or the endpoint has no path
	/// parameter of that name.
	/// </summary>
	[JsonStringEnumMemberName("invalid_parameter")]
	InvalidParameter,

	/// <summary>The client has no request type for the endpoint, so no request for it can be converted.</summary>
	[JsonStringEnumMemberName("unsupported_endpoint")]
	UnsupportedEndpoint
}
