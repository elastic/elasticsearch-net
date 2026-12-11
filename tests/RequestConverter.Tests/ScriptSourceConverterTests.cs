// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Text;
using System.Text.Json;

using Elastic.Clients.Elasticsearch.Serialization;
using Elastic.Transport.Extensions;

using Xunit;

namespace RequestConverter.Tests;

public sealed class ScriptSourceConverterTests
{
	private static string? Read(string json)
	{
		Assert.True(global::RequestConverter.RequestConverter.DefaultSerializer.TryGetJsonSerializerOptions(out var options));

		var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));
		reader.Read();

		return reader.ReadValueEx<string>(options, typeof(ScriptSourceMarker));
	}

	[Fact]
	public void Object_source_is_read_as_compact_json_text()
	{
		var source = Read("""{ "query": { "match": { "message": "{{query_string}}" } }, "note": "a < b & 'c'" }""");

		Assert.Equal("""{"query":{"match":{"message":"{{query_string}}"}},"note":"a < b & 'c'"}""", source);
	}

	[Fact]
	public void Text_source_is_read_unchanged()
	{
		var source = Read(
			"""
			"{ \"from\": {{from}} }"
			""");

		Assert.Equal("""{ "from": {{from}} }""", source);
	}
}
