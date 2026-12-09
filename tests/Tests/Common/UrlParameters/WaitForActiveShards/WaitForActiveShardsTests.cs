// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.Common.UrlParameters.WaitForActiveShards;

public sealed class WaitForActiveShardsTests
{
	[Fact]
	public void WaitForActiveShards_WhenSetToNull_ReturnsNull()
	{
		var request = new DeleteRequest("my-index", "1") { WaitForActiveShards = 2 };

		request.WaitForActiveShards = null;

		request.WaitForActiveShards.Should().BeNull();
	}

	[Fact]
	public void WaitForActiveShards_WhenSet_WritesQueryValue()
	{
		var invoker = new InMemoryRequestInvoker("{}"u8.ToArray(),
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });
		var client = new ElasticsearchClient(new ElasticsearchClientSettings(invoker));

		var response = client.Delete(new DeleteRequest("my-index", "1") { WaitForActiveShards = 2 });

		response.ApiCallDetails.Uri!.Query.Should().Be("?wait_for_active_shards=2");
	}
}
