// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using Elastic.Clients.Elasticsearch;
using Elastic.Elasticsearch.Xunit.XunitPlumbing;
using Elastic.Transport;
using FluentAssertions;

namespace Tests.Document.Multiple.BulkAll;

public class BulkAllDisposeTests
{
	private const int DocumentCount = 10_000;

	[U]
	public void Dispose_StopsReadingTheDocumentSource()
	{
		var response = @"{""took"":1,""errors"":false,""items"":[{""index"":{""_index"":""thing"",""_id"":""1"",""status"":201}}]}";

		var connection = new InMemoryRequestInvoker(Encoding.UTF8.GetBytes(response), 200, null, "application/json",
			new Dictionary<string, IEnumerable<string>> { ["x-elastic-product"] = ["Elasticsearch"] });
		var connectionPool = new SingleNodePool(new Uri("http://localhost:9200"));
		var settings = new ElasticsearchClientSettings(connectionPool, connection).DefaultIndex("thing");
		var client = new ElasticsearchClient(settings);

		var documentsRead = 0;

		IEnumerable<Thing> Documents()
		{
			for (var i = 0; i < DocumentCount; i++)
			{
				documentsRead++;
				yield return new Thing { Id = i };
			}
		}

		var bulkAll = client.BulkAll(Documents(), b => b
			.Size(10)
			.MaxDegreeOfParallelism(1));

		var finished = new ManualResetEventSlim();
		bulkAll.Subscribe(new BulkAllObserver(
			onNext: _ => bulkAll.Dispose(),
			onError: _ => finished.Set(),
			onCompleted: () => finished.Set()));

		finished.Wait(TimeSpan.FromMinutes(1));

		documentsRead.Should().BeLessThan(DocumentCount);
	}

	private class Thing
	{
		public int Id { get; set; }
	}
}
