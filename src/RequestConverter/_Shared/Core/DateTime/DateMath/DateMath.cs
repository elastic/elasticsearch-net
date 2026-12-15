// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Text;

namespace Elastic.Clients.Elasticsearch;

public abstract partial class DateMath : RequestConverter.ICodeFormattable, RequestConverter.IFormattedType
{
	public void FormatCode(RequestConverter.CodeWriter writer)
	{
		writer.WriteString(ToString());
	}

	public System.Type GetFormattedType(RequestConverter.CodeWriter writer) => typeof(string);
}
