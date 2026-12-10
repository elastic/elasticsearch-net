// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

namespace RequestConverter;

/// <summary>
/// The strongly-typed client method that executes a converted request.
/// </summary>
/// <param name="SubClient">The sub-client accessor on <c>ElasticsearchClient</c> (e.g. <c>Esql</c>), or an empty
/// string for a method on the root client.</param>
/// <param name="Method">The synchronous method name (e.g. <c>Query</c>); the asynchronous flavor appends
/// <c>Async</c>.</param>
/// <param name="ResponseGenericArity">The number of generic type parameters on the client method that are not
/// inferrable from the request argument and must be spelled explicitly (e.g. <c>1</c> for
/// <c>SearchAsync&lt;TDocument&gt;(SearchRequest)</c>).</param>
/// <param name="DescriptorGenericArity">The full generic-parameter count of the descriptor-action overload whose
/// value parameters match the request's chain-head constructor - the count an inline descriptor call must spell
/// explicitly, since a lambda argument lets the compiler infer nothing on its own (e.g. <c>2</c> for
/// <c>UpdateAsync&lt;TDocument, TPartialDocument&gt;(IndexName, Id, Action&lt;…&gt;)</c>). <c>0</c> means a
/// non-generic overload, so nothing is spelled.</param>
/// <param name="TypedDescriptorGenericArity">The full generic-parameter count of the matching descriptor-action
/// overload whose descriptor has more type parameters than the descriptor of the overload that
/// <paramref name="DescriptorGenericArity"/> counts, which is the descriptor with a document type parameter beside a
/// plain one (e.g. <c>1</c> for <c>DeleteByQueryAsync&lt;TDocument&gt;(Indices, Action&lt;…&gt;)</c>). <c>0</c> means no
/// such overload exists. An overload that only renames a response type parameter on the same descriptor does not
/// count, so <c>SearchAsync&lt;TDocument, TDocumentResponse&gt;</c> leaves <c>search</c> at <c>0</c>. A chain in
/// strongly-typed-document mode writes each field as a bare <c>x =&gt; x.Path</c> lambda, which only the descriptor with
/// the document type parameter accepts.</param>
/// <param name="DescriptorHasDocumentType">Whether the descriptor of the overload that
/// <paramref name="DescriptorGenericArity"/> counts has a document type parameter, as for
/// <c>MultiGetAsync&lt;TDocument&gt;(Action&lt;MultiGetRequestDescriptor&lt;TDocument&gt;&gt;)</c>, which has no overload on a
/// plain descriptor. The parameterless constructor of such a descriptor can take the index from the document type, so
/// the inline call passes this on to the chain through <see cref="CodeWriter.ChainDescriptorHasDocumentType"/>.</param>
public readonly record struct ClientCallInfo(string SubClient, string Method, int ResponseGenericArity, int DescriptorGenericArity, int TypedDescriptorGenericArity, bool DescriptorHasDocumentType);
