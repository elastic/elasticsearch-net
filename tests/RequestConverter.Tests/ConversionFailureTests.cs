// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.IO;
using System.Text.Json;

using Xunit;

namespace RequestConverter.Tests;

public sealed class ConversionFailureTests
{
	private static ConversionResult Convert(
		string api,
		string? body,
		IReadOnlyDictionary<string, string>? queryParameters = null,
		IReadOnlyDictionary<string, string>? pathParameters = null) =>
		global::RequestConverter.RequestConverter.Convert(
			global::RequestConverter.RequestConverter.DefaultSerializer, api, pathParameters, queryParameters, body, new FormattingOptions());

	[Fact]
	public void Unknown_endpoint_throws_unsupported_endpoint()
	{
		var e = Assert.Throws<ConversionException>(() => Convert("no_such_namespace.no_such_api", "{}"));

		Assert.Equal(ErrorCode.UnsupportedEndpoint, e.Code);
		Assert.Contains("no_such_namespace.no_such_api", e.Message);
	}

	[Fact]
	public void Invalid_body_for_a_known_endpoint_throws_invalid_body_with_its_location()
	{
		var e = Assert.Throws<InvalidBodyException>(() => Convert("search", """{"size":"not a number"}"""));

		// The reader stands behind the offending string: 8 bytes for {"size": and 14 bytes for the value.
		Assert.Equal(22, e.BytePositionInLine);
	}

	// The Duration converter rejects the value with an ArgumentException, the type a bad parameter value gives too.
	[Fact]
	public void Body_value_that_a_client_converter_rejects_throws_invalid_body() =>
		Assert.Throws<InvalidBodyException>(() => Convert("indices.put_settings", """{"index":{"refresh_interval":"abc"}}"""));

	[Fact]
	public void Inline_union_value_that_matches_no_arm_throws_invalid_body_with_its_location()
	{
		var e = Assert.Throws<InvalidBodyException>(() =>
			Convert("search", """{"query":{"function_score":{"functions":[{"random_score":{"seed":true}}]}}}"""));

		// The reader stands behind the offending literal: 65 bytes up to and including "seed": and 4 bytes for the value.
		Assert.Equal(69, e.BytePositionInLine);
	}

	[Theory]
	[InlineData("""{"query":{"function_score":{"functions":[{"random_score":{"seed":42}}]}}}""", "42")]
	[InlineData("""{"query":{"function_score":{"functions":[{"random_score":{"seed":"abc"}}]}}}""", "\"abc\"")]
	public void Inline_union_value_of_either_arm_converts(string body, string seed)
	{
		var serializer = global::RequestConverter.RequestConverter.DefaultSerializer;
		var (request, _) = global::RequestConverter.RequestConverter.ConvertCore(serializer, "search", null, null, body);

		using var stream = new MemoryStream();
		serializer.Serialize(request, request.GetType(), stream);
		using var json = JsonDocument.Parse(stream.ToArray());

		var value = json.RootElement.GetProperty("query").GetProperty("function_score").GetProperty("functions")[0]
			.GetProperty("random_score").GetProperty("seed");
		Assert.Equal(seed, value.GetRawText());
	}

	[Fact]
	public void Null_body_for_a_known_endpoint_throws_invalid_body() =>
		Assert.Throws<InvalidBodyException>(() => Convert("search", "null"));

	[Fact]
	public void Missing_required_body_throws_invalid_body() =>
		Assert.Throws<InvalidBodyException>(() => Convert("eql.search", null));

	[Fact]
	public void Missing_body_of_bulk_throws_invalid_body() =>
		Assert.Throws<InvalidBodyException>(() => Convert("bulk", null));

	// Each body property of update is optional, so the body flag of the endpoint alone requires the body.
	[Fact]
	public void Missing_body_with_optional_properties_alone_throws_invalid_body()
	{
		var pathParameters = new Dictionary<string, string> { ["id"] = "1", ["index"] = "my-index" };

		Assert.Throws<InvalidBodyException>(() => Convert("update", null, pathParameters: pathParameters));
	}

	[Fact]
	public void Unparsable_query_parameter_throws_invalid_parameter_that_names_it()
	{
		var queryParameters = new Dictionary<string, string> { ["typed_keys"] = "not a boolean" };

		var e = Assert.Throws<InvalidParameterException>(() => Convert("search", "{}", queryParameters));

		Assert.Equal("typed_keys", e.Name);
	}

	[Fact]
	public void Unknown_path_parameter_throws_invalid_parameter_that_names_it()
	{
		var pathParameters = new Dictionary<string, string> { ["no_such_parameter"] = "x" };

		var e = Assert.Throws<InvalidParameterException>(() => Convert("search", "{}", pathParameters: pathParameters));

		Assert.Equal("no_such_parameter", e.Name);
	}

	// The body helper has to reject the null body before the factory applies a parameter to the missing request.
	[Fact]
	public void Null_body_with_a_path_parameter_throws_invalid_body()
	{
		var pathParameters = new Dictionary<string, string> { ["index"] = "my-index" };

		Assert.Throws<InvalidBodyException>(() => Convert("search", "null", pathParameters: pathParameters));
	}

	[Fact]
	public void Named_union_value_that_matches_no_arm_throws_invalid_body_with_its_location()
	{
		var e = Assert.Throws<InvalidBodyException>(() => Convert("search", """{"track_total_hits":"all"}"""));

		// The reader stands behind the offending string: 20 bytes for {"track_total_hits": and 5 bytes for the value.
		Assert.Equal(25, e.BytePositionInLine);
	}
}
