// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Elastic.Clients.Elasticsearch;
using Elastic.Transport;
using FluentAssertions;
using Xunit;

namespace Tests.IndexManagement;

public sealed class AnalyzeIndexRequestTests
{
	// The typed descriptor takes the index from the document type, and a converted sample of a request without an
	// index relies on this call to send the request without one.
	[Fact]
	public void Analyze_WhenIndexIsSetToNull_SendsNoIndex()
	{
		var invoker = new InMemoryRequestInvoker("{}"u8.ToArray(),
			headers: new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });
		var client = new ElasticsearchClient(new ElasticsearchClientSettings(invoker).DefaultIndex("default-index"));

		var response = client.Indices.Analyze<Document>(d => d.Index(null));

		response.ApiCallDetails.Uri!.AbsolutePath.Should().Be("/_analyze");
	}

	private sealed class Document
	{
	}
}
