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

		// TODO: remove the two catch blocks and the null check when the generated factories on this branch call
		// DeserializeBody and InvalidParameter, which classify a failure where it happens.
		Request? request;
		try
		{
			request = factory(serializer, pathParameters, queryParameters, body, unsupportedParameters);
		}
		catch (JsonException e)
		{
			throw new InvalidBodyException(e);
		}
		catch (Exception e) when (IsValueParseFailure(e))
		{
			// The parsers throw these types for a parameter value, and a client converter can throw them for a body
			// value. The body is the cause when it fails without the parameters too.
			if (!BodyMaterializes())
			{
				throw new InvalidBodyException($"Could not read the body of the '{id}' request: {e.Message}", e);
			}

			throw new ConversionException(
				ErrorCode.InvalidParameter, $"Could not parse a path or query parameter for the '{id}' request: {e.Message}", e);
		}

		// A factory returns the deserialized body, which is null for the JSON literal `null`.
		return request ?? throw new InvalidBodyException($"The body of the '{id}' request must be a JSON object.");

		bool BodyMaterializes()
		{
			try
			{
				_ = factory(serializer, null, null, body, []);
				return true;
			}
			catch (Exception e) when (IsValueParseFailure(e))
			{
				return false;
			}
		}
	}

	// The members below are called by the generated factories (_Generated/RequestFactory.*.g.cs). The factories report
	// a failure through them, so each failure gets its class at the point where it happens.

	private static T DeserializeBody<T>(Serializer serializer, string body, string id)
		where T : Request
	{
		T? request;
		try
		{
			request = serializer.Deserialize<T>(body);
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

	private static T DeserializeRequiredBody<T>(Serializer serializer, string body, string id)
		where T : Request =>
		string.IsNullOrEmpty(body)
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
