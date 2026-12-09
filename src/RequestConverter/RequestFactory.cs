// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text.Json;
using Elastic.Clients.Elasticsearch.Requests;
using Elastic.Transport;
using Elastic.Transport.Extensions;

namespace RequestConverter;

internal static partial class RequestFactory
{
	/// <summary>
	/// Creates the request for endpoint <paramref name="id"/> from the body and the parameters.
	/// </summary>
	/// <exception cref="ConversionException">
	/// The client has no request type for the endpoint, or the body or a parameter value does not fit the endpoint.
	/// </exception>
	public static Request Materialize(
		Serializer serializer,
		string id,
		IReadOnlyDictionary<string, string>? queryParameters,
		IReadOnlyDictionary<string, string>? pathParameters,
		string? body,
		ICollection<string> unsupportedParameters)
	{
		ArgumentNullException.ThrowIfNull(serializer);
		ArgumentException.ThrowIfNullOrEmpty(id);
		ArgumentNullException.ThrowIfNull(unsupportedParameters);

		if (!Lookup.TryGetValue(id, out var factory))
		{
			throw new ConversionException(ErrorCode.UnsupportedEndpoint, $"Endpoint '{id}' is not supported.");
		}

		return factory(serializer, pathParameters, queryParameters, body, unsupportedParameters);
	}

	// The members below are called by the generated factories (_Generated/RequestFactory.*.g.cs). The factories report
	// a failure through them, so each failure gets its class at the point where it happens.

	private static T DeserializeBody<T>(Serializer serializer, string? body, string id)
		where T : Request
	{
		T? request;
		try
		{
			// A host passes null for a request that has no body, and the factory still needs a request to apply the
			// parameters to.
			request = serializer.Deserialize<T>(body ?? "{}");
		}
		catch (JsonException e)
		{
			throw new InvalidBodyException(e);
		}
		catch (Exception e) when (IsValueParseFailure(e))
		{
			throw new InvalidBodyException($"Could not read the body of the '{id}' request: {e.Message}", e);
		}

		// The JSON literal `null` deserializes to no request.
		return request ?? throw new InvalidBodyException($"The body of the '{id}' request must be a JSON object.");
	}

	// An empty text alone is rejected here. A null body is a request that has no body, and DeserializeBody reads it
	// as an empty object for these requests too.
	private static T DeserializeRequiredBody<T>(Serializer serializer, string? body, string id)
		where T : Request =>
		body is { Length: 0 }
			? throw new InvalidBodyException($"The '{id}' request requires a body.")
			: DeserializeBody<T>(serializer, body, id);

	private static InvalidParameterException InvalidParameter(string id, string name, Exception e) =>
		new(name, $"Could not parse the parameter '{name}' of the '{id}' request: {e.Message}", e);

	private static InvalidParameterException UnknownPathParameter(string id, string name) =>
		new(name, $"Unknown path parameter '{name}' for endpoint '{id}'.");

	// The value parsers and the client converters throw these types for a value that they reject.
	private static bool IsValueParseFailure(Exception e) =>
		e is ArgumentException or FormatException or OverflowException;
}
