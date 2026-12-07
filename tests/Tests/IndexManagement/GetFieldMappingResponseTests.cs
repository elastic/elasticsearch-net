// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using Elastic.Clients.Elasticsearch.IndexManagement;
using Elastic.Clients.Elasticsearch.Mapping;
using FluentAssertions;
using Xunit;

namespace Tests.IndexManagement;

public sealed class GetFieldMappingResponseTests
{
	[Fact]
	public void GetProperty_WhenResponseHoldsIndex_ReturnsFieldProperty()
	{
		var property = new KeywordProperty();
		var response = ResponseWith("my-index", "name", property);

		response.GetProperty("my-index", "name").Should().BeSameAs(property);
	}

	[Fact]
	public void GetProperty_WhenResponseLacksIndex_ReturnsNull()
	{
		var response = ResponseWith("my-index", "name", new KeywordProperty());

		response.GetProperty("other-index", "name").Should().BeNull();
	}

	private static GetFieldMappingResponse ResponseWith(string index, string field, IProperty property) => new()
	{
		FieldMappings = new Dictionary<string, TypeFieldMappings>
		{
			[index] = new(new Dictionary<string, FieldMapping>
			{
				[field] = new(field, new KeyValuePair<string, IProperty>(field, property))
			})
		}
	};
}
