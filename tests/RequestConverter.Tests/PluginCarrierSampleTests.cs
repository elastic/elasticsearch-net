// Licensed to Elasticsearch B.V under one or more agreements.
// Elasticsearch B.V licenses this file to you under the Apache 2.0 License.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Loader;
using System.Text.Json.Nodes;

using Elastic.Clients.Elasticsearch.Snapshot;

using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

using Xunit;

namespace RequestConverter.Tests;

public sealed class PluginCarrierSampleTests
{
	// The client has no repository type for the HDFS repository plugin, so the body reads into UnknownRepository.
	private const string HdfsRepository =
		"""{"type": "hdfs", "settings": {"uri": "hdfs://namenode:8020/", "path": "elasticsearch/repositories/my_hdfs"}}""";

	[Fact]
	public void Plugin_carrier_sample_compiles_and_writes_the_plugin_body()
	{
		var serializer = global::RequestConverter.RequestConverter.DefaultSerializer;
		var result = global::RequestConverter.RequestConverter.Convert(
			serializer, "snapshot.create_repository", new Dictionary<string, string> { ["repository"] = "my_hdfs" }, null,
			HdfsRepository);

		var request = Build(result);

		// The writer of UnknownRepository takes "type" from Type and skips that member of Content, so only this
		// comparison sees a content that lost it.
		var carrier = Assert.IsType<UnknownRepository>(request.Repository);
		Assert.True(JsonNode.DeepEquals(JsonNode.Parse(HdfsRepository), JsonNode.Parse(carrier.Content.GetRawText())),
			$"Content: {carrier.Content.GetRawText()}\nSample:\n{result.Code}");

		using var stream = new MemoryStream();
		serializer.Serialize(request, stream, global::Elastic.Transport.SerializationFormatting.None);
		var body = JsonNode.Parse(stream.ToArray());
		Assert.True(JsonNode.DeepEquals(JsonNode.Parse(HdfsRepository), body), $"Body: {body}\nSample:\n{result.Code}");
	}

	private static CreateRepositoryRequest Build(ConversionResult result)
	{
		var usings = string.Concat(result.Namespaces.Select(ns => $"using {ns};\n"));

		// The sample sits one level deep in the class below, so each continuation line gets that indent too, which keeps
		// the raw string literal of the content valid.
		var code = result.Code.Replace("\n", "\n\t");

		var source =
			$$"""
			{{usings}}namespace Generated;

			public static class PluginCarrierSample
			{
				public static global::Elastic.Clients.Elasticsearch.Snapshot.CreateRepositoryRequest Build() => {{code}};
			}
			""";

		var compilation = CSharpCompilation.Create(
			"RequestConverter.Generated.PluginCarrierSample",
			[CSharpSyntaxTree.ParseText(source)],
			CompilationHarness.ReferenceAssemblies(),
			new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
				.WithNullableContextOptions(NullableContextOptions.Annotations));

		using var peStream = new MemoryStream();
		var emit = compilation.Emit(peStream);
		var errors = emit.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.ToString());
		Assert.True(emit.Success, $"The sample does not compile:\n{string.Join("\n", errors)}\n{source}");

		peStream.Position = 0;
		var assembly = AssemblyLoadContext.Default.LoadFromStream(peStream);
		return (CreateRepositoryRequest)assembly.GetType("Generated.PluginCarrierSample")!.GetMethod("Build")!.Invoke(null, null)!;
	}
}
