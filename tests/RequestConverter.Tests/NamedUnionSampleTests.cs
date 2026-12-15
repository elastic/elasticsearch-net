// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;

using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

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

	[Fact]
	public void Analysis_union_constructs_each_value_of_no_variant_class()
	{
		// The explicit style names the carrier in its constructor, also where the carrier writes no arguments.
		var options = new FormattingOptions { ConstructorStyle = ConstructorStyle.Explicit, TypeNameStyle = TypeNameStyle.Fqn };
		var code = Convert("indices.analyze", """{"filter":["lowercase",{"type":"stop"},{"type":"my_plugin_filter"}],"text":"t"}""",
			options: options);

		var sample = SyntaxFactory.ParseExpression(code);
		Assert.Empty(sample.GetDiagnostics());
		var filter = sample.DescendantNodes().OfType<AssignmentExpressionSyntax>()
			.Single(x => x.Left.ToString() == "Filter");
		var elements = Assert.IsType<CollectionExpressionSyntax>(filter.Right).Elements
			.Select(x => Assert.IsType<ExpressionElementSyntax>(x).Expression)
			.ToArray();

		Assert.Equal(3, elements.Length);
		Assert.Equal("lowercase", Assert.IsType<LiteralExpressionSyntax>(elements[0]).Token.ValueText);
		Assert.Equal("Elastic.Clients.Elasticsearch.Analysis.StopTokenFilter",
			Assert.IsType<ObjectCreationExpressionSyntax>(elements[1]).Type.ToString());
		var union = Assert.IsType<ObjectCreationExpressionSyntax>(elements[2]);
		Assert.Equal("Elastic.Clients.Elasticsearch.Analysis.TokenFilter", union.Type.ToString());
		var carrier = Assert.IsType<ObjectCreationExpressionSyntax>(Assert.Single(union.ArgumentList!.Arguments).Expression);
		Assert.Equal("Elastic.Clients.Elasticsearch.Analysis.UnknownTokenFilterDefinition", carrier.Type.ToString());
	}

	[Fact]
	public void Analysis_union_constructs_a_registered_variant_class()
	{
		var settings = new global::Elastic.Clients.Elasticsearch.ElasticsearchClientSettings();
		settings.Variants.Register<global::Elastic.Clients.Elasticsearch.Analysis.ITokenFilterDefinition, PluginTokenFilter>(
			"my_plugin_filter");
		var options = new FormattingOptions { TypeNameStyle = TypeNameStyle.Fqn };

		var serializer = new global::Elastic.Clients.Elasticsearch.ElasticsearchClient(settings).RequestResponseSerializer;

		var code = global::RequestConverter.RequestConverter.Convert(serializer, "indices.analyze", null, null,
			"""{"filter":[{"type":"my_plugin_filter"}]}""", options).Code;

		Assert.Contains("Filter = [new Elastic.Clients.Elasticsearch.Analysis.TokenFilter(new PluginTokenFilter())]", code,
			StringComparison.Ordinal);
	}

	private sealed class PluginTokenFilter : global::Elastic.Clients.Elasticsearch.Analysis.ITokenFilterDefinition, ICodeFormattable
	{
		public string Type => "my_plugin_filter";

		public void FormatCode(CodeWriter writer) => writer.Write("new PluginTokenFilter()");
	}
}
