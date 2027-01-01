// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.IO;
using System.Text;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.AsyncSearch;
using Elastic.Clients.Elasticsearch.Core.MSearch;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.Search;

public sealed class MissingHitsTests
{
	private const string NoHits = """{"took":1,"timed_out":false,"_shards":{"total":1,"successful":1,"skipped":0,"failed":0}}""";

	[Fact]
	public void ScrollResponse_WhenScrollFails_HasNoHitsOrDocuments()
	{
		var invoker = new InMemoryRequestInvoker(
			"""{"error":{"type":"search_phase_execution_exception","reason":"all shards failed"},"status":404}"""u8.ToArray(),
			404,
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });
		var client = new ElasticsearchClient(new ElasticsearchClientSettings(invoker));

		var response = client.Scroll<object>(new ScrollRequest { ScrollId = "expired" });

		response.IsValidResponse.Should().BeFalse();
		response.Hits.Should().BeEmpty();
		response.Documents.Should().BeEmpty();
	}

	[Fact]
	public void MultiSearchItem_WhenHitsAreMissing_HasNoHitsOrDocuments()
	{
		var item = Deserialize<MultiSearchItem<object>>(NoHits);

		item.Hits.Should().BeEmpty();
		item.Documents.Should().BeEmpty();
	}

	[Fact]
	public void AsyncSearch_WhenHitsAreMissing_HasNoHitsOrDocuments()
	{
		var search = Deserialize<AsyncSearch<object>>(NoHits);

		search.Hits.Should().BeEmpty();
		search.Documents.Should().BeEmpty();
	}

	private static T Deserialize<T>(string json)
	{
		var client = new ElasticsearchClient();
		using var stream = new MemoryStream(Encoding.UTF8.GetBytes(json));

		return client.RequestResponseSerializer.Deserialize<T>(stream);
	}
}
