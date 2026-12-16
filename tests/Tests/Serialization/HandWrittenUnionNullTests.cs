// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using System.Collections.Generic;
using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Aggregations;
using Elastic.Clients.Elasticsearch.QueryDsl;
using Elastic.Transport.Extensions;
using FluentAssertions;
using Xunit;

namespace Tests.Serialization;

public sealed class HandWrittenUnionNullTests
{
	[Fact]
	public void MultiMatchQuery_WhenMinimumShouldMatchGetsANullString_WritesNoMinimumShouldMatch()
	{
		var client = new ElasticsearchClient();
		string? minimum = null;
		var query = new MultiMatchQuery { Query = "quick", MinimumShouldMatch = minimum };

		var json = client.RequestResponseSerializer.SerializeToString(query);

		json.Should().Be("""{"query":"quick"}""");
	}

	[Fact]
	public void BucketsPath_WhenANullStringConverts_GivesNull()
	{
		string? single = null;

		BucketsPath? path = single;

		path.Should().BeNull();
	}

	[Fact]
	public void BucketsPath_WhenANullArrayConverts_GivesNull()
	{
		string[]? array = null;

		BucketsPath? path = array;

		path.Should().BeNull();
	}

	[Fact]
	public void BucketsPath_WhenANullDictionaryConverts_GivesNull()
	{
		Dictionary<string, string>? dictionary = null;

		BucketsPath? path = dictionary;

		path.Should().BeNull();
	}

	[Fact]
	public void BucketsPath_WhenAnArrayConverts_HoldsTheArray()
	{
		BucketsPath path = new[] { "a", "b" };

		path.TryGetArray(out var array).Should().BeTrue();
		array.Should().Equal("a", "b");
	}
}
