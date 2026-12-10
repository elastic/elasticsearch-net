// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Text;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.IndexManagement;

public sealed class OptionalValueBodyTests
{
	[Fact]
	public void CreateFrom_WhenBodyValueIsUnset_SendsNoBody()
	{
		var response = Client().Indices.CreateFrom(new CreateFromRequest("source-index", "dest-index"));

		response.ApiCallDetails.RequestBodyInBytes.Should().BeNull();
	}

	[Fact]
	public void CreateFrom_WhenBodyValueIsSet_SendsTheValue()
	{
		var request = new CreateFromRequest("source-index", "dest-index") { CreateFrom = new CreateFrom() };

		var response = Client().Indices.CreateFrom(request);

		Encoding.UTF8.GetString(response.ApiCallDetails.RequestBodyInBytes!).Should().Be("{}");
	}

	private static ElasticsearchClient Client()
	{
		var invoker = new InMemoryRequestInvoker("{}"u8.ToArray(),
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });

		return new ElasticsearchClient(new ElasticsearchClientSettings(invoker).DisableDirectStreaming());
	}
}
