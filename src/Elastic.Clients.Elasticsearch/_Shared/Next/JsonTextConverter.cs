// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace Elastic.Clients.Elasticsearch.Serialization;

internal sealed class JsonTextMarker;

internal sealed class JsonTextMarkerConverter :
	JsonConverter<JsonTextMarker>,
	IMarkerTypeConverter
{
	public JsonConverter WrappedConverter { get; }

	public JsonTextMarkerConverter()
	{
		WrappedConverter = new JsonTextConverter();
	}

	public override JsonTextMarker Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		throw new InvalidOperationException();
	}

	public override void Write(Utf8JsonWriter writer, JsonTextMarker value, JsonSerializerOptions options)
	{
		throw new InvalidOperationException();
	}
}

/// <summary>
/// Reads a value that Elasticsearch accepts as text or as a JSON object, and that the client exposes as text. Text is
/// read as it is, and an object as its compact JSON text, which is how Elasticsearch stores it. A script source is such
/// a value: a search template can give its source as an object.
/// </summary>
internal sealed class JsonTextConverter :
	JsonConverter<string>
{
	// Elasticsearch keeps `<`, `>`, `&`, `'` and most characters outside ASCII unescaped in the text that it stores,
	// and the relaxed encoder keeps them too. Both escape a character outside the Basic Multilingual Plane. The relaxed
	// encoder also escapes characters that Elasticsearch keeps unescaped, for example U+007F, U+00A0, U+2028, U+E000
	// and U+FEFF. An escaped character reads back as the same JSON string value. The client reads to a depth of 512,
	// and serializer options without MaxDepth write to a depth of 64, so without the setting a source object nested
	// deeper than 64 would be read and then fail in ToJsonString.
	private static readonly JsonSerializerOptions SerializerOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping, MaxDepth = 1000 };

	public override string Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is not JsonTokenType.StartObject)
		{
			return reader.GetString()!;
		}

		return JsonNode.Parse(ref reader)!.ToJsonString(SerializerOptions);
	}

	public override void Write(Utf8JsonWriter writer, string value, JsonSerializerOptions options)
	{
		writer.WriteStringValue(value);
	}
}
