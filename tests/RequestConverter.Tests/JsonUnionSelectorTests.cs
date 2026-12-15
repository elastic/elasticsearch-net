// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Text;
using System.Text.Json;

using Elastic.Clients.Elasticsearch.Serialization;

using Xunit;

namespace RequestConverter.Tests;

public sealed class JsonUnionSelectorTests
{
	// The value 3 shows a call at a token that is no first element, such as 'StartArray' or 'EndArray'.
	private static int ByElementToken(ref Utf8JsonReader reader, JsonSerializerOptions options) =>
		reader.TokenType is JsonTokenType.String ? 1 : 3;

	[Theory]
	[InlineData("""["a"]""", 1)]
	[InlineData("[]", 0)]
	[InlineData("\"a\"", 0)]
	public void First_array_element_selects_the_variant_and_the_reader_stays_in_place(string json, int expected)
	{
		var reader = new Utf8JsonReader(Encoding.UTF8.GetBytes(json));
		reader.Read();

		var variant = JsonUnionSelector.MatchArrayElement(ref reader, JsonSerializerOptions.Default, ByElementToken);

		Assert.Equal(expected, variant);
		Assert.Equal(0L, reader.TokenStartIndex);
	}
}
