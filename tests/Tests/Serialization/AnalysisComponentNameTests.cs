// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Analysis;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.Serialization;

public sealed class AnalysisComponentNameTests
{
	[Fact]
	public void GetJobs_WhenTheCategorizationAnalyzerHoldsNames_ReadsTheNames()
	{
		// Elasticsearch gives a job with a categorization field and no analyzer of its own an analyzer with this
		// tokenizer and this char filter.
		var client = Client("""
			{"count":1,"jobs":[{"job_id":"categorize","allow_lazy_open":false,"model_snapshot_retention_days":10,
			 "results_index_name":"shared","data_description":{"time_field":"time"},
			 "analysis_config":{"categorization_field_name":"message",
			  "categorization_analyzer":{"char_filter":["first_line_with_letters"],"tokenizer":"ml_standard"},
			  "detectors":[{"function":"count","by_field_name":"mlcategory"}]}}]}
			"""u8.ToArray());

		var analyzer = client.MachineLearning.GetJobs().Jobs.Single().AnalysisConfig.CategorizationAnalyzer!.Value2!;

		analyzer.Tokenizer.Should().BeOfType<NamedTokenizer>().Which.Name.Should().Be("ml_standard");
		analyzer.CharFilter.Should().ContainSingle()
			.Which.Should().BeOfType<NamedCharFilter>().Which.Name.Should().Be("first_line_with_letters");
	}

	[Fact]
	public void Analyze_WhenTheTokenizerAndAFilterAreNames_WritesTheNamesAsStrings()
	{
		var client = Client("{}"u8.ToArray());
		var request = new AnalyzeIndexRequest
		{
			Tokenizer = new NamedTokenizer("whitespace"),
			Filter = [new NamedTokenFilter("lowercase"), new StopTokenFilter()]
		};

		var response = client.Indices.Analyze(request);

		var body = JsonNode.Parse(response.ApiCallDetails.RequestBodyInBytes)!;
		JsonNode.DeepEquals(body, JsonNode.Parse("""{"filter":["lowercase",{"type":"stop"}],"tokenizer":"whitespace"}"""))
			.Should().BeTrue(body.ToJsonString());
	}

	[Fact]
	public void Analyze_WhenTheTokenizerNameIsSetToNull_LeavesTheTokenizerOut()
	{
		var client = Client("{}"u8.ToArray());

		// The cast selects the text setter. A bare null binds to Tokenizer(ITokenizer).
		var response = client.Indices.Analyze(d => d.Tokenizer("standard").Tokenizer((string)null));

		Encoding.UTF8.GetString(response.ApiCallDetails.RequestBodyInBytes).Should().Be("{}");
	}

	[Fact]
	public void Analyze_WhenTheFilterNamesAreSetToNull_LeavesTheFilterOut()
	{
		var client = Client("{}"u8.ToArray());

		// The cast selects the text setter. A bare null binds to a setter that takes token filters.
		var response = client.Indices.Analyze(d => d.Filter("lowercase").Filter((string[])null));

		Encoding.UTF8.GetString(response.ApiCallDetails.RequestBodyInBytes).Should().Be("{}");
	}

	private static ElasticsearchClient Client(byte[] responseBody)
	{
		var invoker = new InMemoryRequestInvoker(responseBody,
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });

		return new ElasticsearchClient(new ElasticsearchClientSettings(invoker).DisableDirectStreaming());
	}
}
