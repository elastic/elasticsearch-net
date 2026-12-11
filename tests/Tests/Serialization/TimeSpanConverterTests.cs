// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Text.Json;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.MachineLearning;
using Elastic.Transport.Extensions;
using FluentAssertions;
using Xunit;

namespace Tests.Serialization;

public sealed class TimeSpanConverterTests
{
	[Fact]
	public void RolloverConditions_WhenMaxAgeIsNinetySeconds_WritesNinetyThousandMilliseconds()
	{
		var client = new ElasticsearchClient();
		var conditions = new RolloverConditions { MaxAgeMillis = TimeSpan.FromSeconds(90) };

		var json = client.RequestResponseSerializer.SerializeToString(conditions);

		json.Should().Be("""{"max_age_millis":90000}""");
	}

	[Fact]
	public void BucketSummary_WhenBucketSpanIsNinetySeconds_WritesNinety()
	{
		var client = new ElasticsearchClient();
		using var input = new MemoryStream("""{"bucket_span":90}"""u8.ToArray());
		var summary = client.RequestResponseSerializer.Deserialize<BucketSummary>(input);

		using var written = JsonDocument.Parse(client.RequestResponseSerializer.SerializeToString(summary));

		written.RootElement.GetProperty("bucket_span").GetInt64().Should().Be(90);
	}

	// 9,999,999,999,999,999 ticks are one tick less than 10^12 milliseconds, and the nearest double is 10^16.
	[Fact]
	public void RolloverConditions_WhenMaxAgeIsLongAndOneTickBelowAWholeMillisecond_DoesNotRoundUp()
	{
		var client = new ElasticsearchClient();
		var conditions = new RolloverConditions { MaxAgeMillis = TimeSpan.FromTicks(9_999_999_999_999_999) };

		var json = client.RequestResponseSerializer.SerializeToString(conditions);

		json.Should().Be("""{"max_age_millis":999999999999}""");
	}

	[Fact]
	public void BucketSummary_WhenBucketSpanIsLongAndOneTickBelowAWholeSecond_DoesNotRoundUp()
	{
		var client = new ElasticsearchClient();
		using var input = new MemoryStream("""{"bucket_span":90}"""u8.ToArray());
		var summary = client.RequestResponseSerializer.Deserialize<BucketSummary>(input);
		summary.BucketSpan = TimeSpan.FromTicks(9_999_999_999_999_999);

		using var written = JsonDocument.Parse(client.RequestResponseSerializer.SerializeToString(summary));

		written.RootElement.GetProperty("bucket_span").GetInt64().Should().Be(999_999_999);
	}
}
