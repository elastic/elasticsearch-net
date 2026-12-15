// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

namespace RequestConverter;

/// <summary>
/// Implemented by a hand-written type whose sample is an expression of another type, such as <c>DateMath</c>, which
/// writes a string. A union that holds the type in an arm writes the sample without the union constructor where the
/// union converts from the reported type.
/// </summary>
public interface IFormattedType
{
	/// <summary>The type of the expression that <see cref="ICodeFormattable.FormatCode"/> writes to <paramref name="writer"/>.</summary>
	System.Type GetFormattedType(CodeWriter writer);
}
