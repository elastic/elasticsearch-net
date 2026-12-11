// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using Elastic.Clients.Elasticsearch;
using Elastic.Clients.Elasticsearch.Core.Search;
using FluentAssertions;
using Xunit;

namespace Tests.ClientConcepts.Fluent;

public sealed class ValueOverloadPriorityTests
{
	[Fact]
	public void Setter_WhenTheArgumentIsABareNull_BindsToTheValueOverload()
	{
		SearchRequest request = new SearchRequestDescriptor()
			.Query(q => q.MatchAll())
			.Query(null);

		request.Query.Should().BeNull();
	}

	[Fact]
	public void CollectionSetter_WhenTheArgumentIsABareNull_SetsThePropertyToNull()
	{
		var item = new Rescore();

		SearchRequest request = new SearchRequestDescriptor()
			.Rescore(item)
			.Rescore(null);

		request.Rescore.Should().BeNull();
	}

	[Fact]
	public void CollectionSetter_WhenTheArgumentIsAnArray_StoresACopy()
	{
		var item = new Rescore();
		var items = new[] { item };

		SearchRequest request = new SearchRequestDescriptor()
			.Rescore(items);

		request.Rescore.Should().Equal(items).And.NotBeSameAs(items);
	}
}
