// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Elastic.Clients.Elasticsearch;

/// <summary>Holds <see cref="Null"/>, the <c>null</c> of a <see cref="ValueOrNull{T}"/>.</summary>
public readonly struct ValueOrNull
{
	/// <summary>
	/// The <c>null</c> that a property of the type <see cref="ValueOrNull{T}"/> sends. It converts to each
	/// <see cref="ValueOrNull{T}"/>.
	/// </summary>
	public static ValueOrNull Null => default;
}

/// <summary>
/// The value of a property whose <c>null</c> has a meaning of its own. It holds a value or
/// <see cref="ValueOrNull.Null"/>, or it is not set. A value sends the value, <see cref="ValueOrNull.Null"/> sends
/// <c>null</c>, and a property that is not set is left out of the request.
/// </summary>
/// <remarks>
/// <para>
/// The default of the type is "not set". A <typeparamref name="T"/> that is <c>null</c> never converts to
/// <see cref="ValueOrNull.Null"/>: it leaves a nullable property <c>null</c> and gives "not set" at a property that
/// is not nullable.
/// </para>
/// <para>
/// The conversion to <typeparamref name="T"/> is lossy. It returns <c>null</c> (the default of a value type) for
/// <see cref="ValueOrNull.Null"/> and for "not set" alike. Compare with <see cref="ValueOrNull.Null"/>, or read
/// <see cref="IsNull"/>, before you convert.
/// </para>
/// <para>
/// <see cref="Equals(object)"/> is <c>true</c> for an equal <see cref="ValueOrNull{T}"/> alone. Compare with a value
/// or with <see cref="ValueOrNull.Null"/> through <c>==</c>, as in <c>settings.AutoExpandReplicas == "0-1"</c>.
/// </para>
/// </remarks>
public readonly struct ValueOrNull<T> : IEquatable<ValueOrNull<T>>, IComparable<ValueOrNull<T>>
{
	private readonly T? _value;
	private readonly State _state;

	private ValueOrNull(T value)
	{
		_value = value;
		_state = State.Value;
	}

	private ValueOrNull(State state)
	{
		_value = default;
		_state = state;
	}

	/// <summary>Whether this is <see cref="ValueOrNull.Null"/>.</summary>
	public bool IsNull => _state is State.Null;

	/// <summary>
	/// The value, or the default of <typeparamref name="T"/> for <see cref="ValueOrNull.Null"/> and for "not set".
	/// </summary>
	public T? Value => _value;

	internal bool IsSet => _state is not State.NotSet;

	/// <summary>Wraps a value. A <c>null</c> gives <c>null</c>, which leaves the field out of the request.</summary>
	[return: NotNullIfNotNull(nameof(value))]
	public static implicit operator ValueOrNull<T>?(T? value) => value is null ? null : new ValueOrNull<T>(value);

	/// <summary>Wraps a value. A <c>null</c> gives "not set", which leaves the field out of the request.</summary>
	public static implicit operator ValueOrNull<T>(T? value) => value is null ? default : new ValueOrNull<T>(value);

	public static implicit operator ValueOrNull<T>(ValueOrNull value) => new(State.Null);

	/// <summary>
	/// Returns the value, or <c>null</c> (the default of a value type) for <see cref="ValueOrNull.Null"/> and for
	/// "not set". The conversion is lossy: test for <see cref="ValueOrNull.Null"/> first where the <c>null</c>
	/// matters.
	/// </summary>
	public static implicit operator T?(ValueOrNull<T> value) => value._value;

	public static bool operator ==(ValueOrNull<T> left, ValueOrNull<T> right) =>
		left._state == right._state && EqualityComparer<T?>.Default.Equals(left._value, right._value);

	public static bool operator !=(ValueOrNull<T> left, ValueOrNull<T> right) => !(left == right);

	public bool Equals(ValueOrNull<T> other) => this == other;

	// Equal to a wrapper alone: the Equals of a T or of the sentinel decides the reverse comparison and returns false, so
	// accepting them here would make the equality one-sided. The == operator compares with them through the conversions.
	public override bool Equals(object? obj) => obj is ValueOrNull<T> other && this == other;

	/// <summary>
	/// Orders a struct that is not set before <see cref="ValueOrNull.Null"/>, and <see cref="ValueOrNull.Null"/> before
	/// a value. Two values compare through <see cref="Comparer{T}.Default"/>, which throws for a
	/// <typeparamref name="T"/> without an order.
	/// </summary>
	public int CompareTo(ValueOrNull<T> other) =>
		_state != other._state
			? ((byte)_state).CompareTo((byte)other._state)
			: _state is State.Value
				? Comparer<T?>.Default.Compare(_value, other._value)
				: 0;

	public override int GetHashCode() =>
		_state is State.Value ? EqualityComparer<T?>.Default.GetHashCode(_value!) : (int)_state;

	public override string ToString() => _state is State.Value ? _value!.ToString() ?? string.Empty : string.Empty;

	// The first member is the state of default(ValueOrNull<T>), which has to be "not set". The order of the members is the
	// order of CompareTo.
	private enum State : byte
	{
		NotSet,
		Null,
		Value
	}
}
