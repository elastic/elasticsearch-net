// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using Elastic.Clients.Elasticsearch;
using FluentAssertions;
using Xunit;

namespace Tests.Common;

public sealed class ValueOrNullTests
{
	[Fact]
	public void Equality_WhenTheValueIsNull_IsEqualToValueOrNullNull()
	{
		ValueOrNull<string>? x = ValueOrNull.Null;

		(x == ValueOrNull.Null).Should().BeTrue();
	}

	[Fact]
	public void Equality_WhenTheStructIsNotSet_IsNotEqualToValueOrNullNull()
	{
		ValueOrNull<string> x = default;

		(x == ValueOrNull.Null).Should().BeFalse();
	}

	[Fact]
	public void Equality_WhenTheValuesDiffer_IsFalse()
	{
		ValueOrNull<string>? x = "0-2";

		(x == "0-1").Should().BeFalse();
	}

	[Fact]
	public void Conversion_WhenANullGoesToThePlainStruct_GivesNotSet()
	{
		string? s = null;

		ValueOrNull<string> x = s;

		(x == default(ValueOrNull<string>)).Should().BeTrue();
	}

	[Fact]
	public void Conversion_WhenTheValueIsNull_GivesNull()
	{
		ValueOrNull<string>? x = ValueOrNull.Null;

		string? s = x;

		s.Should().BeNull();
	}

	[Fact]
	public void Equals_WhenTheArgumentIsTheValue_IsTrue()
	{
		ValueOrNull<string>? x = "0-1";

		x.Equals("0-1").Should().BeTrue();
	}

	[Fact]
	public void Equals_WhenTheArgumentIsValueOrNullNull_AgreesWithTheOperator()
	{
		ValueOrNull<string>? x = ValueOrNull.Null;

		x.Equals(ValueOrNull.Null).Should().BeTrue();
	}

	[Fact]
	public void ToString_WhenAValueIsSet_GivesTheTextOfTheValue()
	{
		ValueOrNull<string>? x = "0-1";

		$"{x}".Should().Be("0-1");
	}
}
