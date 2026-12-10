// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Buffers.Text;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Elastic.Clients.Elasticsearch.Serialization;

#region DateTime

internal sealed class DateTimeMarker;

internal sealed class DateTimeMarkerConverter() :
	MarkerTypeConverter<DateTimeMarker>(new DateTimeConverter());

internal sealed class DateTimeConverter :
	JsonConverter<DateTimeOffset>
{
	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is JsonTokenType.String)
		{
			// Leniency for stringified numbers. Sequence-safe: GetValueBytes copies the token value
			// to a contiguous span when it spans reader segments. Sized for the longest value this
			// converter sees (ISO 8601 strings, ~40 bytes) with headroom.
			Span<byte> tmp = stackalloc byte[64];
			var value = tmp[..reader.GetValueBytes(tmp)];
			if (Utf8Parser.TryParse(value, out long timestamp, out var consumed) && consumed == value.Length)
				return DateTimeHelper.FromEpochMilliseconds(timestamp);
		}

		return reader.TokenType switch
		{
			JsonTokenType.String => ParseValue(ref reader),
			JsonTokenType.Number => DateTimeHelper.FromEpochMilliseconds(reader.GetInt64()),
			_ => throw new JsonException($"Expected JSON '{JsonTokenType.String}' or '{JsonTokenType.Number}' token, but got '{reader.TokenType}'.")
		};
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
		writer.WriteNumberValue(DateTimeHelper.ToEpochMilliseconds(value));
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	private static DateTimeOffset ParseValue(ref Utf8JsonReader reader)
	{
		return DateTimeOffset.TryParse(reader.GetString()!, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result)
			? result
			: throw new JsonException($"Unable to convert JSON string value '{reader.GetString()!}' to '{nameof(DateTimeOffset)}'.");

		// TODO: https://github.com/dotnet/runtime/issues/28942#issuecomment-724161375

		//return Utf8Parser.TryParse(reader.ValueSpan, out DateTimeOffset result, out var consumed, 'O') && (consumed == reader.ValueSpan.Length)
		//	? result
		//	: throw new JsonException($"Unable to convert JSON string value '{reader.GetString()!}' to '{nameof(DateTimeOffset)}'.");
	}
}

#endregion DateTime

#region DateTimeSeconds

internal sealed class DateTimeSecondsMarker;

internal sealed class DateTimeSecondsMarkerConverter() :
	MarkerTypeConverter<DateTimeSecondsMarker>(new DateTimeSecondsConverter());

internal sealed class DateTimeSecondsConverter :
	JsonConverter<DateTimeOffset>
{
	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is JsonTokenType.String)
		{
			// Leniency for stringified numbers (sequence-safe). Int64 max is 19 digits + sign = 20; 32 with headroom.
			Span<byte> tmp = stackalloc byte[32];
			var value = tmp[..reader.GetValueBytes(tmp)];
			if (Utf8Parser.TryParse(value, out long timestamp, out var consumed) && consumed == value.Length)
				return DateTimeHelper.FromEpochSeconds(timestamp);
		}

		reader.ValidateToken(JsonTokenType.Number);

		return DateTimeHelper.FromEpochSeconds(reader.GetInt64());
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
		writer.WriteNumberValue(DateTimeHelper.ToEpochSeconds(value));
	}
}

#endregion DateTimeSeconds

#region DateTimeMillis

internal sealed class DateTimeMillisMarker;

internal sealed class DateTimeMillisMarkerConverter() :
	MarkerTypeConverter<DateTimeMillisMarker>(new DateTimeMillisConverter());

internal sealed class DateTimeMillisConverter :
	JsonConverter<DateTimeOffset>
{
	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is JsonTokenType.String)
		{
			// Leniency for stringified numbers (sequence-safe). Int64 max is 19 digits + sign = 20; 32 with headroom.
			Span<byte> tmp = stackalloc byte[32];
			var value = tmp[..reader.GetValueBytes(tmp)];
			if (Utf8Parser.TryParse(value, out long timestamp, out var consumed) && consumed == value.Length)
				return DateTimeHelper.FromEpochMilliseconds(timestamp);
		}

		reader.ValidateToken(JsonTokenType.Number);

		return DateTimeHelper.FromEpochMilliseconds(reader.GetInt64());
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
		writer.WriteNumberValue(DateTimeHelper.ToEpochMilliseconds(value));
	}
}

#endregion DateTimeMillis

#region DateTimeNanos

internal sealed class DateTimeNanosMarker;

internal sealed class DateTimeNanosMarkerConverter() :
	MarkerTypeConverter<DateTimeNanosMarker>(new DateTimeNanosConverter());

internal sealed class DateTimeNanosConverter :
	JsonConverter<DateTimeOffset>
{
	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is JsonTokenType.String)
		{
			// Leniency for stringified numbers (sequence-safe). Int64 max is 19 digits + sign = 20; 32 with headroom.
			Span<byte> tmp = stackalloc byte[32];
			var value = tmp[..reader.GetValueBytes(tmp)];
			if (Utf8Parser.TryParse(value, out long timestamp, out var consumed) && consumed == value.Length)
				return DateTimeHelper.FromEpochNanoseconds(timestamp);
		}

		reader.ValidateToken(JsonTokenType.Number);

		return DateTimeHelper.FromEpochNanoseconds(reader.GetInt64());
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
		writer.WriteNumberValue(DateTimeHelper.ToEpochNanoseconds(value));
	}
}

#endregion DateTimeNanos

#region DateTimeSecondsFloat

internal sealed class DateTimeSecondsFloatMarker;

internal sealed class DateTimeSecondsFloatMarkerConverter() :
	MarkerTypeConverter<DateTimeSecondsFloatMarker>(new DateTimeSecondsFloatConverter());

internal sealed class DateTimeSecondsFloatConverter :
	JsonConverter<DateTimeOffset>
{
	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is JsonTokenType.String)
		{
			// Leniency for stringified numbers (sequence-safe). Double round-trip is ~25 bytes; 64 with headroom.
			Span<byte> tmp = stackalloc byte[64];
			var value = tmp[..reader.GetValueBytes(tmp)];
			if (Utf8Parser.TryParse(value, out double timestamp, out var consumed) && consumed == value.Length)
				return DateTimeHelper.FromEpochSeconds((long)timestamp);
		}

		reader.ValidateToken(JsonTokenType.Number);

		return DateTimeHelper.FromEpochSeconds((long)reader.GetDouble());
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
		writer.WriteNumberValue((double)DateTimeHelper.ToEpochSeconds(value));
	}
}

#endregion DateTimeSecondsFloat

#region DateTimeMillisFloat

internal sealed class DateTimeMillisFloatMarker;

internal sealed class DateTimeMillisFloatMarkerConverter() :
	MarkerTypeConverter<DateTimeMillisFloatMarker>(new DateTimeMillisFloatConverter());

internal sealed class DateTimeMillisFloatConverter :
	JsonConverter<DateTimeOffset>
{
	public override DateTimeOffset Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
	{
		if (reader.TokenType is JsonTokenType.String)
		{
			// Leniency for stringified numbers (sequence-safe). Double round-trip is ~25 bytes; 64 with headroom.
			Span<byte> tmp = stackalloc byte[64];
			var value = tmp[..reader.GetValueBytes(tmp)];
			if (Utf8Parser.TryParse(value, out double timestamp, out var consumed) && consumed == value.Length)
				return DateTimeHelper.FromEpochMilliseconds((long)timestamp);
		}

		reader.ValidateToken(JsonTokenType.Number);

		return DateTimeHelper.FromEpochMilliseconds((long)reader.GetDouble());
	}

	public override void Write(Utf8JsonWriter writer, DateTimeOffset value, JsonSerializerOptions options)
	{
		writer.WriteNumberValue((double)DateTimeHelper.ToEpochMilliseconds(value));
	}
}

#endregion DateTimeMillisFloat
