// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.IO;
using System.Text.Json.Nodes;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Analysis;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.MachineLearning;
using Elastic.Transport.Extensions;
using FluentAssertions;
using Xunit;

namespace Tests.Serialization;

public sealed class AnalysisComponentNameTests
{
	[Fact]
	public void CategorizationAnalyzer_WithComponentNames_ReadsTheNames()
	{
		// Elasticsearch gives a job with a categorization field and no analyzer of its own an analyzer with this
		// tokenizer and this char filter.
		var client = new ElasticsearchClient();
		using var input = new MemoryStream("""
			{"categorization_analyzer":{"char_filter":["first_line_with_letters"],"tokenizer":"ml_standard",
			 "filter":[{"type":"stop","stopwords":["Monday"]}]}}
			"""u8.ToArray());

		var config = client.RequestResponseSerializer.Deserialize<AnalysisConfig>(input);

		var analyzer = config.CategorizationAnalyzer!.Value2!;
		analyzer.Tokenizer!.Value1.Should().Be("ml_standard");
		analyzer.CharFilter.Should().ContainSingle().Which.Value1.Should().Be("first_line_with_letters");
		analyzer.Filter.Should().ContainSingle().Which.Value2.Should().BeOfType<StopTokenFilter>();
	}

	[Fact]
	public void AnalyzeRequest_WithNamesAndDefinitions_WritesEachArm()
	{
		var client = new ElasticsearchClient();
		TokenFilter stop = new StopTokenFilter { Stopwords = new[] { "a" } };
		var request = new AnalyzeIndexRequest
		{
			Tokenizer = "whitespace",
			Filter = ["lowercase", stop],
			CharFilter = [new HtmlStripCharFilter()]
		};

		var body = JsonNode.Parse(client.RequestResponseSerializer.SerializeToString(request));

		JsonNode.DeepEquals(body, JsonNode.Parse("""
			{"char_filter":[{"type":"html_strip"}],"filter":["lowercase",{"type":"stop","stopwords":["a"]}],
			 "tokenizer":"whitespace"}
			""")).Should().BeTrue(body!.ToJsonString());
	}

	[Fact]
	public void AnalyzeRequestDescriptor_WithNameAndDefinitionFactories_WritesEachArm()
	{
		var client = new ElasticsearchClient();
		AnalyzeIndexRequest request = new AnalyzeIndexRequestDescriptor()
			.Tokenizer(t => t.Name("whitespace"))
			.Filter(
				f => f.Name("lowercase"),
				f => f.Definition(d => d.StopTokenFilter(s => s.Stopwords(new[] { "a" }))))
			.CharFilter(c => c.Definition(d => d.HtmlStripCharFilter()));

		var body = JsonNode.Parse(client.RequestResponseSerializer.SerializeToString(request));

		JsonNode.DeepEquals(body, JsonNode.Parse("""
			{"char_filter":[{"type":"html_strip"}],"filter":["lowercase",{"type":"stop","stopwords":["a"]}],
			 "tokenizer":"whitespace"}
			""")).Should().BeTrue(body!.ToJsonString());
	}
}
