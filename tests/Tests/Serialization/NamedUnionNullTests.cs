// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using System.Collections.Generic;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Aggregations;
using Elastic.Clients.Elasticsearch.Analysis;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Elastic.Transport;
using Elastic.Transport.Extensions;
using FluentAssertions;
using Xunit;

namespace Tests.Serialization;

public sealed class NamedUnionNullTests
{
	[Fact]
	public void MultiMatchQuery_WhenFuzzinessGetsANullString_WritesNoFuzziness()
	{
		var client = new ElasticsearchClient();
		string? fuzziness = null;
		var query = new MultiMatchQuery { Query = "quick", Fuzziness = fuzziness };

		var json = client.RequestResponseSerializer.SerializeToString(query);

		json.Should().Be("""{"query":"quick"}""");
	}

	[Fact]
	public void MultiMatchQuery_WhenFuzzinessGetsAString_WritesTheString()
	{
		var client = new ElasticsearchClient();
		Fuzziness fuzziness = "auto";
		var query = new MultiMatchQuery { Query = "quick", Fuzziness = fuzziness };

		var json = client.RequestResponseSerializer.SerializeToString(query);

		json.Should().Be("""{"fuzziness":"auto","query":"quick"}""");
	}

	[Fact]
	public void GeoLocation_WhenANullStringConverts_GivesNull()
	{
		string? text = null;

		GeoLocation? location = text;

		location.Should().BeNull();
	}

	[Fact]
	public void GeoLocation_WhenAStringConverts_HoldsTheText()
	{
		GeoLocation location = "drm3btev3e86";

		location.TryGetText(out var text).Should().BeTrue();
		text.Should().Be("drm3btev3e86");
	}

	[Fact]
	public void GetRequest_WhenSourceGetsANullFields_SendsNoSourceParameter()
	{
		var invoker = new InMemoryRequestInvoker("""{"_index":"my-index","_id":"1","found":false}"""u8.ToArray(),
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });
		var client = new ElasticsearchClient(new ElasticsearchClientSettings(invoker));
		Fields? fields = null;

		var response = client.Get<object>(new GetRequest("my-index", "1") { Source = fields });

		response.ApiCallDetails.Uri!.Query.Should().BeEmpty();
	}

	[Fact]
	public void Translog_WhenTheFlushThresholdSizeIsAConstructedNull_WritesNull()
	{
		var client = new ElasticsearchClient();
		var translog = new Translog { FlushThresholdSize = new ByteSize((string)null!) };

		var json = client.RequestResponseSerializer.SerializeToString(translog);

		json.Should().Be("""{"flush_threshold_size":null}""");
	}

	[Fact]
	public void CustomCategorizeTextAnalyzer_WhenTheTokenizerGetsANullVariant_WritesNoTokenizer()
	{
		var client = new ElasticsearchClient();
		StandardTokenizer? standard = null;
		var analyzer = new CustomCategorizeTextAnalyzer { Tokenizer = standard };

		var json = client.RequestResponseSerializer.SerializeToString(analyzer);

		json.Should().Be("{}");
	}

	[Fact]
	public void Tokenizer_WhenAVariantConverts_HoldsTheDefinition()
	{
		var standard = new StandardTokenizer();

		Tokenizer tokenizer = standard;

		tokenizer.Value2.Should().BeSameAs(standard);
	}
}
