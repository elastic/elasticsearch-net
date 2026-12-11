// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using System.Collections.Generic;
using System.Text;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Mapping;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.IndexManagement;

public sealed class PutMappingRuntimeNullTests
{
	[Fact]
	public void PutMapping_WhenARuntimeFieldIsNull_SendsTheNullBesideTheOtherField()
	{
		var response = Client().Indices.PutMapping("my-index", d => d
			.Runtime(r => r
				.Add("day_of_week", null)
				.Add("hour", new RuntimeField { Type = RuntimeFieldType.Keyword })));

		Encoding.UTF8.GetString(response.ApiCallDetails.RequestBodyInBytes!)
			.Should().Be("""{"runtime":{"day_of_week":null,"hour":{"type":"keyword"}}}""");
	}

	private static ElasticsearchClient Client()
	{
		var invoker = new InMemoryRequestInvoker("{}"u8.ToArray(),
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });

		return new ElasticsearchClient(new ElasticsearchClientSettings(invoker).DisableDirectStreaming());
	}
}
