// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

using Xunit;

namespace RequestConverter.Tests;

// A sample that constructs a named union and one that writes the bare value of its arm compile alike and build the same
// request, so the round trip cannot tell which of the two forms a sample takes.
public sealed class NamedUnionSampleTests
{
	private static readonly global::Elastic.Transport.Serializer Serializer =
		global::RequestConverter.RequestConverter.DefaultSerializer;

	private static string Convert(string api, string? body, IReadOnlyDictionary<string, string>? pathParameters = null,
		IReadOnlyDictionary<string, string>? queryParameters = null, FormattingOptions? options = null) =>
		global::RequestConverter.RequestConverter.Convert(Serializer, api, pathParameters, queryParameters, body, options).Code;

	[Fact]
	public void Named_union_writes_a_builtin_and_a_class_arm_bare()
	{
		var code = Convert("search", """{"_source":{"includes":["a"]},"track_total_hits":false}""");

		Assert.Contains("TrackTotalHits = false", code, StringComparison.Ordinal);
		Assert.Contains("Source = new SourceFilter()", code, StringComparison.Ordinal);
	}

	[Fact]
	public void Named_union_writes_an_enum_arm_bare()
	{
		var code = Convert("reindex", """{"source":{"index":"a"},"dest":{"index":"b"}}""",
			queryParameters: new Dictionary<string, string> { ["slices"] = "auto" });

		Assert.Contains("Slices = SlicesCalculation.Auto", code, StringComparison.Ordinal);
	}

	[Fact]
	public void Named_union_writes_a_collection_arm_as_an_explicit_array()
	{
		var code = Convert("search", """{"query":{"terms":{"user":["banon","kimchy"]}}}""");

		Assert.Contains("""Terms = new FieldValue[] { "banon", "kimchy" }""", code, StringComparison.Ordinal);
	}

	[Fact]
	public void Named_union_writes_a_date_math_string_bare()
	{
		var code = Convert("search", """{"aggs":{"r":{"date_range":{"field":"date","ranges":[{"to":"now/d"}]}}}}""");

		Assert.Contains("To = \"now/d\"", code, StringComparison.Ordinal);
	}

	[Fact]
	public void Named_union_writes_a_typed_field_list_bare_and_an_array_with_the_constructor()
	{
		// Fully qualified names keep the expected text free of the global:: form that a simplified name takes where another
		// namespace of the sample declares the same name.
		var options = new FormattingOptions { UseStronglyTypedDocument = true, TypeNameStyle = TypeNameStyle.Fqn };
		var path = new Dictionary<string, string> { ["index"] = "i", ["id"] = "1" };

		var lambda = Convert("get", null, path, new Dictionary<string, string> { ["_source"] = "title" }, options);
		var array = Convert("get", null, path, new Dictionary<string, string> { ["_source"] = "*.id" }, options);

		Assert.Contains("Source = Elastic.Clients.Elasticsearch.Infer.Fields<MyDocument>(x => x.Title)", lambda, StringComparison.Ordinal);
		Assert.Contains("""Source = new Elastic.Clients.Elasticsearch.Core.Search.SourceConfigParam(new[] { "*.id" })""", array,
			StringComparison.Ordinal);
	}

	[Fact]
	public void Complex_union_writes_the_bare_value_at_a_direct_target()
	{
		var code = Convert("search", """{"query":{"geo_distance":{"distance":"200km","pin.location":"drm3btev3e86"}}}""");

		Assert.Contains("Location = \"drm3btev3e86\"", code, StringComparison.Ordinal);
	}
}
