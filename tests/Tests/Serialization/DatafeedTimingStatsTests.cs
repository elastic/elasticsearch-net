// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.MachineLearning;
using FluentAssertions;
using Xunit;

namespace Tests.Serialization;

public sealed class DatafeedTimingStatsTests
{
	[Fact]
	public void DatafeedTimingStats_WhenSearchTimeHasAFraction_ReadsTheFraction()
	{
		var client = new ElasticsearchClient();
		using var json = new MemoryStream("""
			{"job_id":"j","search_count":1,"bucket_count":1,"total_search_time_ms":2.25,
			 "exponential_average_search_time_per_hour_ms":0.0}
			"""u8.ToArray());

		var stats = client.RequestResponseSerializer.Deserialize<DatafeedTimingStats>(json);

		stats.TotalSearchTimeMs.Should().Be(TimeSpan.FromTicks(22_500));
	}
}
