// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

#nullable enable

using System.Linq;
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
	public void Equals_WhenTheArgumentIsAnEqualWrapper_IsTrue()
	{
		ValueOrNull<string>? x = "0-1";
		object other = (ValueOrNull<string>)"0-1";

		x.Equals(other).Should().BeTrue();
	}

	[Fact]
	public void Equals_WhenTheArgumentIsTheValue_IsSymmetric()
	{
		ValueOrNull<string>? x = "0-1";
		object value = "0-1";

		x.Equals(value).Should().Be(value.Equals(x));
	}

	[Fact]
	public void OrderBy_WhenTheItemsHoldEachState_SortsNotSetBeforeNullBeforeAValue()
	{
		ValueOrNull<string>?[] items = ["0-1", ValueOrNull.Null, default(ValueOrNull<string>)];

		items.OrderBy(x => x).Should().Equal(default(ValueOrNull<string>), ValueOrNull.Null, "0-1");
	}

	[Fact]
	public void OrderBy_WhenTheItemsHoldTwoValues_SortsByTheValue()
	{
		ValueOrNull<string>?[] items = ["0-2", "0-1"];

		items.OrderBy(x => x).Should().Equal("0-1", "0-2");
	}

	[Fact]
	public void ToString_WhenAValueIsSet_GivesTheTextOfTheValue()
	{
		ValueOrNull<string>? x = "0-1";

		$"{x}".Should().Be("0-1");
	}
}
