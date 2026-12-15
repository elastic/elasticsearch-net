// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using Xunit;

namespace RequestConverter.Tests;

public class CodeWriterEscapingTests
{
	[Theory]
	// C# line terminators: a raw occurrence inside a "..." literal is a compile error.
	[InlineData("a\u2028b", "\"a\\u2028b\"")]
	[InlineData("a\u2029b", "\"a\\u2029b\"")]
	[InlineData("a\u0085b", "\"a\\u0085b\"")]
	// Control characters: legal in a literal but unreadable; escape for robustness.
	[InlineData("a\u0001b", "\"a\\u0001b\"")]
	[InlineData("a\u007Fb", "\"a\\u007Fb\"")]
	// Private-use area: contains the writer's type-ref placeholder sentinels.
	[InlineData("a\uE000b", "\"a\\uE000b\"")]
	[InlineData("a\uE001b", "\"a\\uE001b\"")]
	// Existing short escapes must be unchanged.
	[InlineData("a\"b\\c\nd\re\tf", "\"a\\\"b\\\\c\\nd\\re\\tf\"")]
	// Plain text must pass through untouched, including non-ASCII letters.
	[InlineData("héllo wörld", "\"héllo wörld\"")]
	public void WriteString_escapes_invalid_literal_characters(string input, string expected)
	{
		// With raw multi-line strings off, a value with line breaks takes the escaped literal too.
		var writer = new global::RequestConverter.CodeWriter(new global::RequestConverter.FormattingOptions { UseRawMultiLineStrings = false });
		writer.WriteString(input);
		Assert.Equal(expected, writer.ToString());
	}

	[Theory]
	// A Console """ string loses its blank edge lines, its shared indent and its last line of spaces. Its lines and the
	// closing fence sit one level deeper than the opening fence.
	[InlineData("\n    FROM library\n    | LIMIT 5\n  ", "\"\"\"\n    FROM library\n    | LIMIT 5\n    \"\"\"")]
	// A single line left after trimming still takes the raw literal.
	[InlineData("\n    process where name == \"cmd.exe\"\n  ", "\"\"\"\n    process where name == \"cmd.exe\"\n    \"\"\"")]
	// The fence is longer than any run of quotes. Backslashes need no escape.
	[InlineData("a \"\"\"b\"\"\"\nc\\d", "\"\"\"\"\n    a \"\"\"b\"\"\"\n    c\\d\n    \"\"\"\"")]
	// Tabs become spaces before the shared indent is taken, so tab and space indents mix. An inner blank line stays.
	[InlineData("\t\ta \n\n\t  b\t", "\"\"\"\n      a\n\n    b\n    \"\"\"")]
	// A tab inside a line fills up to the next tab stop.
	[InlineData("a\tb\nab\tc", "\"\"\"\n    a   b\n    ab  c\n    \"\"\"")]
	// CRLF and a lone CR break lines like LF.
	[InlineData("a\r\nb\rc", "\"\"\"\n    a\n    b\n    c\n    \"\"\"")]
	public void WriteString_writes_multi_line_strings_as_raw_string_literals(string input, string expected)
	{
		var writer = new global::RequestConverter.CodeWriter();
		writer.WriteString(input);
		Assert.Equal(expected, writer.ToString());
	}

	[Theory]
	// Trimming would empty a value of whitespace alone, such as a separator.
	[InlineData("\n", "\"\\n\"")]
	// A raw U+2028 would end the line inside the literal.
	[InlineData("a\nb\u2028c", "\"a\\nb\\u2028c\"")]
	public void WriteString_keeps_the_escaped_literal_when_a_raw_literal_cannot_hold_the_value(string input, string expected)
	{
		var writer = new global::RequestConverter.CodeWriter();
		writer.WriteString(input);
		Assert.Equal(expected, writer.ToString());
	}

	[Fact]
	public void WriteString_breaks_raw_string_lines_with_the_configured_line_ending()
	{
		var writer = new global::RequestConverter.CodeWriter(new global::RequestConverter.FormattingOptions { NewLine = "\r\n" });
		writer.WriteString("a\nb");
		Assert.Equal("\"\"\"\r\n    a\r\n    b\r\n    \"\"\"", writer.ToString());
	}

	[Fact]
	public void WriteString_expands_tabs_in_raw_strings_to_the_configured_tab_stops()
	{
		var writer = new global::RequestConverter.CodeWriter(new global::RequestConverter.FormattingOptions { SpacesPerTab = 2 });
		writer.WriteString("\ta\n\t\tb");
		Assert.Equal("\"\"\"\n    a\n      b\n    \"\"\"", writer.ToString());
	}

	[Fact]
	public void Private_use_sentinel_in_user_string_does_not_corrupt_type_ref_resolution()
	{
		var writer = new global::RequestConverter.CodeWriter(
			new global::RequestConverter.FormattingOptions { TypeNameStyle = global::RequestConverter.TypeNameStyle.GlobalFqn });
		writer.WriteTypeRef("System.Text.Json.JsonElement");
		writer.Write(" x = ");
		// Before the fix this raw U+E000/U+E001 pair makes ToString() misparse the placeholder stream and throw.
		writer.WriteString("\uE000 42 \uE001");

		var code = writer.ToString();

		Assert.Equal("global::System.Text.Json.JsonElement x = \"\\uE000 42 \\uE001\"", code);
	}
}
