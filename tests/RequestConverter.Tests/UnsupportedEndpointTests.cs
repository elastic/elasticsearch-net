// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;

using Xunit;

namespace RequestConverter.Tests;

public sealed class UnsupportedEndpointTests
{
	private static ConversionResult Convert(string api, string body) =>
		global::RequestConverter.RequestConverter.Convert(
			global::RequestConverter.RequestConverter.DefaultSerializer, api, null, null, body, new FormattingOptions());

	[Fact]
	public void Unknown_endpoint_throws_unsupported_endpoint_with_its_api()
	{
		var e = Assert.Throws<UnsupportedEndpointException>(() => Convert("no_such_namespace.no_such_api", "{}"));

		Assert.Equal("no_such_namespace.no_such_api", e.Api);
		// Still a NotSupportedException, so existing callers keep working.
		Assert.IsAssignableFrom<NotSupportedException>(e);
	}

	[Fact]
	public void Invalid_body_for_a_known_endpoint_is_not_unsupported_endpoint()
	{
		var e = Record.Exception(() => Convert("search", """{"size":"not a number"}"""));

		Assert.NotNull(e);
		Assert.IsNotType<UnsupportedEndpointException>(e);
	}
}
