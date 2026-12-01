// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;

namespace RequestConverter;

/// <summary>
/// The client has no request type for the endpoint, so it cannot be converted. Callers can tell this apart from a
/// request that does not fit a known endpoint, for example to treat the endpoint as not applicable.
/// </summary>
public sealed class UnsupportedEndpointException : NotSupportedException
{
	public UnsupportedEndpointException(string api) : base($"Endpoint '{api}' is not supported.") => Api = api;

	/// <summary>The API name, for example <c>cat.indices</c>.</summary>
	public string Api { get; }
}
